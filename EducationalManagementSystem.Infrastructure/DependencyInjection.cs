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
            services.AddScoped<ITradeRepository, TradeRepository>();
            services.AddScoped<IExaminationBoardRepository, ExaminationBoardRepository>();
            services.AddScoped<IExaminationBoardTradeRepository, ExaminationBoardTradeRepository>();
            services.AddScoped<ITradeBatchRepository, TradeBatchRepository>();
            services.AddScoped<IFeeTransactionRepository, FeeTransactionRepository>();
            services.AddScoped<IStudentFeedbackRepository, StudentFeedbackRepository>();
            services.AddScoped<IStudentTradeRepository, StudentTradeRepository>();
            services.AddScoped<IConsumableRepository, ConsumableRepository>();
            services.AddScoped<IConsumableUsageRepository, ConsumableUsageRepository>();
            services.AddScoped<IAttendanceRecordRepository, AttendanceRecordRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();

            // Register Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddTransient<ISmsService, SmsService>();
            services.AddScoped<IFacultyService, FacultyService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITradeService, TradeService>();
            services.AddScoped<IExaminationBoardService, ExaminationBoardService>();
            services.AddScoped<ITradeBatchService, TradeBatchService>(); 
            services.AddScoped<IFeeService, FeeService>();
            services.AddScoped<IStudentFeedbackService, StudentFeedbackService>();
            services.AddScoped<IConsumableService, ConsumableService>();
            services.AddScoped<IConsumableUsageService, ConsumableUsageService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IPermissionService, PermissionService>();

            return services;
        }
    }
}