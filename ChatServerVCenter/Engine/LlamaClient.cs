using ChatServerVCenter.Models;
using System.Text.Json;

namespace ChatServerVCenter.Engine
{
    public class LlamaClient
    {
        private readonly HttpClient _httpClient;

        public LlamaClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IntentResult> ExtractIntent(string intent)
        {
            IntentResult intentResult = new IntentResult();
            try
            {
                string finalPrompt = Prompts.Prompts.PromptTemplate.Replace("__QUERY__", intent);

                var request = new
                {
                    prompt = finalPrompt,
                    n_predict = 60,
                    temperature = 0.0,
                    top_p = 0.9,
                    top_k = 20,
                    stream = false,
                    stop = new[] { "\n" }
                };

                //_httpClient.Timeout = TimeSpan.FromSeconds(30);
                var response = await _httpClient.PostAsJsonAsync("http://127.0.0.1:8080/completion", request);
                response.EnsureSuccessStatusCode();

                var raw = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var llama = JsonSerializer.Deserialize<LlamaResponse>(raw, options);
                var content = llama?.Content ?? "";
                if(content != "")
                    intentResult = JsonSerializer.Deserialize<IntentResult>(content, options);

            }
            catch (Exception ex) 
            {
                return intentResult;
            }
            return intentResult;
        }
    }
}
