using AvtomaticElevatorScada.Web.Data;
using AvtomaticElevatorScada.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AvtomaticElevatorScada.Web.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]

    public class JournalController : Controller
    {
        private readonly ApplicationDbContext _db;

        public JournalController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<LoginEvent> events = _db.LoginEvents
                .OrderByDescending(e => e.Id)
                .Take(100)
                .ToList();

            return View(events);
        }
    }
}
