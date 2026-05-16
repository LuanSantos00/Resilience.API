namespace Resilience.API.Clients.Interfaces
{
    public interface IFakeApiClient
    {
        Task<string> GetFailByRetryAsync();
    }
}
