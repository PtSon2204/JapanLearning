using DotNetEnv;
using JapanLearning.API.Extensions;
using JapanLearning.API.Middleware;
using JapanLearning.API.Hubs;
using JapanLearning.Application;
using JapanLearning.Infastructure;
using Serilog;

namespace JapanLearning.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Env.Load();

            // ─── Serilog bootstrap logger ────────────────────────────────────────────────
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateBootstrapLogger();

            try
            {
                Log.Information("Starting JapanLearning API...");

                var builder = WebApplication.CreateBuilder(args);

                // ─── Serilog full config ─────────────────────────────────────────────────
                builder.Host.UseSerilog((ctx, lc) => lc
                    .ReadFrom.Configuration(ctx.Configuration)
                    .WriteTo.Console()
                    .WriteTo.File("logs/japanlearning-.log", rollingInterval: RollingInterval.Day));

                // ─── Services ─────────────────────────────────────────────────────────────
                builder.Services.AddControllers();
                builder.Services.AddEndpointsApiExplorer();

                // Application layer (MediatR, FluentValidation, AutoMapper, Behaviors)
                builder.Services.AddApplication();

                // Infrastructure layer (EF Core, Redis, RabbitMQ, Cloudinary, Email, SePay, JWT)
                builder.Services.AddInfrastructure(builder.Configuration);

                // JWT Authentication
                builder.Services.AddJwtAuthentication(builder.Configuration);

                // Swagger với JWT support
                builder.Services.AddSwaggerWithJwt();

                // SignalR (real-time: thông báo, kết quả thi)
                builder.Services.AddSignalR();

                // CORS
                var allowedOrigins = builder.Configuration["Cors:AllowedOrigins"]?.Split(',')
                    ?? ["http://localhost:5173"];

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowFrontend", policy =>
                        policy.WithOrigins(allowedOrigins)
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials()); 
                });

                // Health Checks
                builder.Services.AddHealthChecks();

                // ─── Build App ────────────────────────────────────────────────────────────
                var app = builder.Build();

                // ─── Middleware Pipeline ──────────────────────────────────────────────────
                app.UseMiddleware<ExceptionHandlingMiddleware>();
                app.UseMiddleware<RequestLoggingMiddleware>();
                app.UseMiddleware<RateLimitingMiddleware>();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "JapanLearning API v1");
                        c.RoutePrefix = "swagger";
                    });
                }

                app.UseHttpsRedirection();
                app.UseCors("AllowFrontend");

                app.UseAuthentication();
                app.UseAuthorization();

                // Serilog request logging
                app.UseSerilogRequestLogging();

                // Controllers
                app.MapControllers();

                // SignalR Hubs
                app.MapHub<NotificationHub>("/hubs/notifications");

                // Health check endpoint
                app.MapHealthChecks("/health");

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
