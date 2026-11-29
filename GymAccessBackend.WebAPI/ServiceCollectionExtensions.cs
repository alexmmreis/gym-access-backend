using GymAccessBackend.Core.Interfaces;
using GymAccessBackend.Core.Logic;
using GymAccessBackend.Infrastructure.Repositories.InMemory;
using GymAccessBackend.Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace GymAccessBackend.WebAPI
{
    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection serviceCollection) 
        {
            serviceCollection.AddScoped<IPurchaseLogic, PurchaseLogic>();

            return serviceCollection;
        }

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.Configure<SmtpOptions>(configuration.GetSection("Smtp"));
            serviceCollection.AddSingleton(sp => new EmailSendingState(sp.GetRequiredService<IOptions<SmtpOptions>>().Value.Enabled));
            serviceCollection.AddScoped<IReservationRepository, InMemoryReservationRepository>();
            serviceCollection.AddScoped<IEmailService, SmtpEmailService>();
            serviceCollection.AddScoped<IPaymentService, StubPaymentService>();

            return serviceCollection;
        }
    }
}
