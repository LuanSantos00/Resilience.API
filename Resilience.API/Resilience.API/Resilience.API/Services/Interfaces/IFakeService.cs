namespace Resilience.API.Services.Interfaces
{
    public interface IFakeService
    {
        Task<string> GetFailByRetryAsync();
        Task<string> GetFailByTimeoutAsync();
    }
}
