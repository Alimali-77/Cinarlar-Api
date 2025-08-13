using Microsoft.Extensions.DependencyInjection;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Storage;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Token;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Enums;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Storage;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Storage.Azure;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Storage.Local;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Token;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Email;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.ParaBirim;

namespace Bilicisoft.Ozerka.OfferApp.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureService(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IStorageService, StorageService>();
            serviceCollection.AddScoped<ITokenHandler, TokenHandler>();
            serviceCollection.AddScoped<IEmailService, EmailService>();
            serviceCollection.AddScoped<IParaBirimService, ParaBirimService>();
        }

        public static void AddStorage<T>(this IServiceCollection servicesCollection) where T : Storage, IStorage
        {
            servicesCollection.AddScoped<IStorage, T>();
        }
    }
}