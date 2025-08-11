using FirstAllyBanking.Infrastructure.Services.Interface;
using RestSharp;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class APIClient: IAPIClient
    {
        public async Task<RestResponse<T>> GetAsync <T> (string endpoint, object queryParams = null, Dictionary<string, string> headers = null)
        {
            var client = new RestClient (endpoint);
            var request = new RestRequest(endpoint, Method.Get);

            if(queryParams != null)
            {
                foreach (var param in queryParams.GetType().GetProperties())
                {
                    request.AddQueryParameter(param.Name, param.GetValue(queryParams)?.ToString());
                }
            }

            AddHeadersToRequest (request, headers);
            var response = await client.ExecuteAsync<T> (request);
            return response;
        }

        public async Task<RestResponse<T>> PostAsync<T>(string endpoint, object body = null, Dictionary<string, string> headers = null)
        {
            var client = new RestClient(endpoint);
            var request = new RestRequest(endpoint, Method.Post);

            if (body != null)
            {
                request.AddJsonBody (body);
            }

            AddHeadersToRequest(request, headers);
            var response = await client.ExecuteAsync<T>(request);
            return response;
        }

        private void AddHeadersToRequest(RestRequest request, Dictionary<string, string> headers)
        {
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }
        }
    }
}
