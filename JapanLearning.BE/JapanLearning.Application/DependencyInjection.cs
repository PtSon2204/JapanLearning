using FluentValidation;
using JapanLearning.Application.Common.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace JapanLearning.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // MediatR — CQRS Handler registration
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // FluentValidation — tự scan toàn bộ Validator trong Assembly
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // AutoMapper — tự scan toàn bộ Profile trong Assembly
            services.AddAutoMapper(cfg => {}, Assembly.GetExecutingAssembly());

            // Pipeline Behaviors (thứ tự quan trọng: Logging → Validation → Caching)
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));

            return services;
        }
    }
}
