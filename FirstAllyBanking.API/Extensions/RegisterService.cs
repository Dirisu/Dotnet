using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Helpers;
using FirstAllyBanking.Core.Repositories.Implementation;
using FirstAllyBanking.Core.Repositories.Interface;
using FirstAllyBanking.Infrastructure.Services.Implementation;
using FirstAllyBanking.Infrastructure.Services.Interface;
using StackExchange.Redis;

namespace FirstAllyBanking.API.Extensions
{
    public static class RegisterService
    {
        public static void ConfigureService (this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
            services.AddScoped<IAPIClient, APIClient>();
            services.AddScoped<IAccountRepo, AccountRepo>();
            services.AddScoped<IAccountCreationService, AccountCreationService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IRedisCacheService, RedisCacheService>();
            services.AddScoped<AuditInterceptor>();
            services.AddSingleton<ICryptographyService>(provider =>
                new CryptographyService(configuration.GetSection("AppSettings:SymetricKey").Value, configuration.GetSection("AppSettings:IvKey").Value));
            services.AddHttpContextAccessor();
        }
    }
}
