using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Infrastructure.Repositories;
using EducationalManagementSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EducationalManagementSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register Specific Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IFacultyRepository, FacultyRepository>();
            services.AddScoped<IStudentProfileRepository, StudentProfileRepository>();
            services.AddScoped<IStudentUserRepository, StudentUserRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Register Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddTransient<ISmsService, SmsService>();
            services.AddScoped<IFacultyService, FacultyService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IUserService, UserService>();
            
            return services;
        }
    }
}