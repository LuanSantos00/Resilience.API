using Resilience.API.Services.Interfaces;

namespace Resilience.API.Endpoints
{
    public static class FakeEndpoints
    {
        public static void MapFakeEndpoints(this WebApplication app)
        {
            app.MapGet("/fail", async (IFakeService fakeService, CancellationToken ct) =>
            {
                var fail = await fakeService.GetFailByRetryAsync();
                return Results.Ok(fail);
            }).WithName("GetFailByRetryAsync");

            app.MapGet("/slow", async (IFakeService fakeService, CancellationToken ct) =>
            {
                var fail = await fakeService.GetFailByTimeoutAsync();
                return Results.Ok(fail);
            }).WithName("GetFailByTimeoutAsync"); ;
        }
    }
}
