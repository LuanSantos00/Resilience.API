using Resilience.API.Clients.Interfaces;

namespace Resilience.API.Clients
{
    public class FakeApiClient : IFakeApiClient
    {
        private readonly HttpClient _httpClient;

        public FakeApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetFailByRetryAsync()
        {
            var response = await _httpClient.GetAsync("/fail");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetFailByTimeoutAsync()
        {
            var response = await _httpClient.GetAsync("/slow");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
