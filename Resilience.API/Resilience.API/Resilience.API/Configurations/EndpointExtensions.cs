using Resilience.API.Endpoints;

namespace Resilience.API.Configurations
{
    public static class EndpointExtensions
    {
        public static WebApplication MapEndpoints(this WebApplication app)
        {
            app.MapFakeEndpoints();

            return app;
        }
    }
}
