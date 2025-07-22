namespace EducationalManagementSystem.Application.Services
{
    public interface ISmsService
    {
        Task SendSmsAsync(string to, string body);
    }
}
