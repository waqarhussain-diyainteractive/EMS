using EducationalManagementSystem.Domain.Entities;
using System.Security.Claims;

namespace EducationalManagementSystem.Application.Services
{
    public interface IJwtService
    {
        string GenerateAccessTokenForStaff(User user);
        string GenerateAccessTokenForStudent(StudentUser user, string studentName);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
