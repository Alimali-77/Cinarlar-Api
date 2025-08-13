using Bilicisoft.Ozerka.OfferApp.Application.Behavior;
using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Bilicisoft.Ozerka.OfferApp.Application
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            // MediatR 12.x registration syntax - NEW SYNTAX
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);
            services.AddAutoMapper(typeof(ServiceRegistration));
        }
    }
}