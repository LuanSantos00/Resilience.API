using Resilience.API.Clients.Interfaces;
using Resilience.API.Services.Interfaces;

namespace Resilience.API.Services
{
    public class FakeService : IFakeService
    {
        private readonly IFakeApiClient _fakeApiClient;

        public FakeService(IFakeApiClient fakeApiClient)
        {
            _fakeApiClient = fakeApiClient;
        }

        public async Task<string> GetFailByRetryAsync()
        {
            return await _fakeApiClient.GetFailByRetryAsync();
        }

        public async Task<string> GetFailByTimeoutAsync()
        {
            return await _fakeApiClient.GetFailByTimeoutAsync();
        }
    }
}
