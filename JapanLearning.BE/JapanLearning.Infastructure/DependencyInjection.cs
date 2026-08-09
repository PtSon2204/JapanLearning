using JapanLearning.Application.Interfaces;
using JapanLearning.Domain.Interfaces;
using JapanLearning.Domain.Interfaces.Repositories;
using JapanLearning.Infastructure.Caching;
using JapanLearning.Infastructure.ExternalServices.Cloudinary;
using JapanLearning.Infastructure.ExternalServices.Email;
using JapanLearning.Infastructure.ExternalServices.Payment;
using JapanLearning.Infastructure.Identity;
using JapanLearning.Infastructure.Messaging;
using JapanLearning.Infastructure.Persistence;
using JapanLearning.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace JapanLearning.Infastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ── Database (EF Core + PostgreSQL) ────────────────────────────
            //services.AddDbContext<AppDbContext>(options =>
            //    options.UseNpgsql(
            //        configuration.GetConnectionString("DefaultConnection"),
            //        b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
            //    )
            //);

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ── Repositories ────────────────────────────────────────────────
            // services.AddScoped<IFlashcardRepository, FlashcardRepository>();

            // ── Redis Cache ─────────────────────────────────────────────────
            var redisConn = configuration["Redis:ConnectionString"]
                ?? throw new InvalidOperationException("Redis:ConnectionString is not configured.");

            services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(redisConn));

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConn;
                options.InstanceName = configuration["Redis:InstanceName"];
            });

            services.AddScoped<ICacheService, RedisCacheService>();

            // ── Identity / Token ────────────────────────────────────────────
            services.AddScoped<ITokenService, JwtTokenService>();

            // ── External Services ────────────────────────────────────────────
            services.AddScoped<IFileStorageService, CloudinaryStorageService>();
            services.AddScoped<IEmailService, MailKitEmailService>();
            services.AddScoped<IPaymentService, SePayVietQrService>();

            // ── RabbitMQ Messaging ───────────────────────────────────────────
            services.AddSingleton<IMessagePublisher, RabbitMQPublisher>();

            // ── HTTP Client cho AI Service ───────────────────────────────────
            services.AddHttpClient("AiService", client =>
            {
                client.BaseAddress = new Uri(
                    configuration["AiService:BaseUrl"]
                    ?? throw new InvalidOperationException("AiService:BaseUrl is not configured."));
                client.DefaultRequestHeaders.Add(
                    "Authorization",
                    $"Bearer {configuration["AiService:ApiKey"]}");
            });

            return services;
        }
    }
}
