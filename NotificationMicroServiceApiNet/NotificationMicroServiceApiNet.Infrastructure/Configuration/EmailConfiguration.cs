namespace NotificationMicroServiceApiNet.Infrastructure.Configuration
{
    public class EmailConfiguration
    {
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public string BrevoApiKey { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
    }
}
