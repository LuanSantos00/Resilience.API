using Polly;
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
            }).AddStandardResilienceHandler(options =>
            {

                //Aumenta tempo total para 1 minuto, ou seja, se o serviço demorar mais do que isso, ele cancela a operação
                options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(1);

                //Tempo de cada tentativa
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);

                //Configuração de Retry (tentativas)
                options.Retry.MaxRetryAttempts = 10;

                //Espera 2s antes de tetar novamente
                options.Retry.Delay = TimeSpan.FromSeconds(2);

                //Aumenta o tempo a cada falha (2s, 4s, 8s, etc)
                options.Retry.BackoffType =
                    DelayBackoffType.Exponential;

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

            });

            return services;
        }
    }
}
