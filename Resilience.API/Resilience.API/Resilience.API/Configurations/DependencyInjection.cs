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
            }).AddStandardResilienceHandler(options => {
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);

                options.Retry.MaxRetryAttempts = 3;

                options.Retry.Delay = TimeSpan.FromSeconds(2);

                options.Retry.OnRetry = args =>
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine($"""
                [RETRY]
                Tentativa: {args.AttemptNumber + 1}
                Delay: {args.RetryDelay}
                Erro: {args.Outcome.Exception?.Message}
                """);

                    Console.ResetColor();

                    return default;
                };

                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);

            });

                return services;
        }
    }
}
