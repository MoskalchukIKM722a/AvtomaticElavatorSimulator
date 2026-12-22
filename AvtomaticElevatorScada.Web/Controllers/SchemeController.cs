using AvtomaticElevatorScada.Web.Data;
using AvtomaticElevatorScada.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AvtomaticElevatorScada.Web.Controllers;

[Authorize]
public class SchemeController : Controller
{
    private readonly LiveValuesCache _cache;
    private readonly ActuatorStateCache _actuatorCache;
    private readonly SchemeConfigService _scheme;
    private readonly ApplicationDbContext _db;
    private readonly MqttListener _mqtt;
    public SchemeController(LiveValuesCache cache, ActuatorStateCache actuatorCache, SchemeConfigService
    scheme, ApplicationDbContext db, MqttListener mqtt)
    {
        _cache = cache;
        _scheme = scheme;
        _db = db;
        _mqtt = mqtt;
        _actuatorCache = actuatorCache;
    }
    public IActionResult Index()
    {
        ViewBag.Actuators = _scheme.GetActuators();
        return View(_scheme.GetSensors());
    }
    [HttpGet]
    public IActionResult Current()
    {
        return Json(_cache.GetAll());
    }

    [HttpPost]
    [Authorize(Policy = "CanReadSavings")]
    public async Task<IActionResult> Save()
    {
        string userName = User.Identity?.Name ?? "unknown";
        foreach (var sensor in _cache.GetAll())
        {
            _db.SensorSamples.Add(new SensorSample
            {
                Topic = sensor.Topic,
                Value = sensor.Value,
                Unit = sensor.Unit,
                MeasuredAtUtc = sensor.MeasuredAtUtc,
                SavedBy = userName
            });
        }

        await _db.SaveChangesAsync();

        return RedirectToAction("History");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanReadSavings")]
    public async Task<IActionResult> SetMode(string topic, string mode)
    {
        bool known = _scheme.GetActuators().Any(a => a.Topic == topic);

        if (!known || (mode != "auto" && mode != "on" && mode != "off"))
        {
            return BadRequest();
        }

        if (mode == "auto")
        {
            _actuatorCache.SetAuto(topic);
        }
        else
        {
            _actuatorCache.SetManual(topic, mode == "on");
        }

        await _mqtt.SendCommandAsync(topic, mode);

        return Ok();
    }

    [HttpGet]
    public IActionResult Actuators()
    {
        return Json(_actuatorCache.GetAll());
    }


    public async Task<IActionResult> History()
    {
        var samples = await _db.SensorSamples.OrderByDescending(s => s.Id)
                                             .Take(50)
                                             .ToListAsync();

        return View(samples);
    }
}