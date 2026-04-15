using ChatServerVCenter.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ChatServerVCenter.Tools
{
    public class GetDataStores
    {
        private HttpClient _httpClient;
        private IOptions<VCenterOptions> _vCenterOptions;

        public GetDataStores(HttpClient httpClient, IOptions<VCenterOptions> vCenterOptions)
        {
            _httpClient = httpClient;
            _vCenterOptions = vCenterOptions;
            _httpClient.BaseAddress = new Uri(_vCenterOptions.Value.BaseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private async Task<string> AutheticateAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/session");
            var byteArray = Encoding.ASCII.GetBytes($"{_vCenterOptions.Value.Username}:{_vCenterOptions.Value.Password}");
            
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            return doc?.RootElement.GetProperty("value").GetString() ?? "";
        }

        public async Task<List<Datastore>> GetDataStroresByCriteria()
        {
            List<Datastore> dataStores = new List<Datastore>();

            string sessionId = await AutheticateAsync();
            if(sessionId != "")
            {
                var request = new HttpRequestMessage(HttpMethod.Get, "/api/vcenter/datastore");
                request.Headers.Add("vmware-api-session-id", sessionId);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);

                if(doc != null) 
                {
                    foreach(var item in doc.RootElement.GetProperty("value").EnumerateArray())
                    {
                        dataStores.Add(new Datastore
                        {
                            Id = item.GetProperty("datastore").GetString(),
                            Name = item.GetProperty("name").GetString(),
                            Type = item.GetProperty("type").GetString(),
                            FreeSpace = item.GetProperty("free_space").GetInt64(),
                            Capacity = item.GetProperty("capacity").GetInt64()
                        });
                    }
                }
            }

            return dataStores;
        }
    }
}
