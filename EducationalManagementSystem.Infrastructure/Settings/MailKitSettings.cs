namespace EducationalManagementSystem.Infrastructure.Settings
{
    public class MailKitSettings
    {
        public const string SectionName = "MailKitSettings";
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
