namespace EducationalManagementSystem.Infrastructure.Settings
{
    public class TwilioSettings
    {
        public const string SectionName = "TwilioSettings";
        public string AccountSID { get; set; } = string.Empty;
        public string AuthToken { get; set; } = string.Empty;
        public string FromPhoneNumber { get; set; } = string.Empty;
    }
}
