namespace AvtomaticElevatorScada.Web.Notification
{
    public class TelegramOptions
    {
        public bool Enabled { get; set; }
        public string BotToken { get; set; } = "";
        public string ChatId { get; set; } = "";
    }
}
