using RestSharp;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    public interface IAPIClient
    {
        Task<RestResponse<T>> GetAsync<T>(string endpoint, object queryParams = null, Dictionary<string, string> headers = null);
        Task<RestResponse<T>> PostAsync<T>(string endpoint, object body = null, Dictionary<string, string> headers = null);
    }
}
