using Resilience.API.Clients;
using Resilience.API.Clients.Interfaces;
using Resilience.API.Services;
using Resilience.API.Services.Interfaces;

namespace Resilience.API.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {   
            services.AddScoped<IFakeService, FakeService>();

            services.AddHttpClient<IFakeApiClient, FakeApiClient>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5001");
               // client.BaseAddress = new Uri(
               //configuration["Apis:WeatherApi"]!);
                // client.DefaultRequestHeaders.UserAgent.ParseAdd("Retry.API");
                client.Timeout = TimeSpan.FromSeconds(10);
            }).AddStandardResilienceHandler();

                return services;
        }
    }
}
