using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Text.Json;

namespace HospitalAutomation.Services
{
    public class GeminiAIService : IAIService
    {
        private readonly string _apiKey;
        private static readonly HttpClient _httpClient = new HttpClient();

        public GeminiAIService()
        {
            _apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
        }

        public async Task<string> AnalyzeAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
                return "Gemini API anahtarı bulunamadı.";

            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                string json = JsonSerializer.Serialize(requestBody);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url =
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

                HttpResponseMessage response =
                    await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                    return "AI servisinden cevap alınamadı.";

                string responseJson = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(responseJson))
                {
                    var textResult =
                        doc.RootElement
                           .GetProperty("candidates")[0]
                           .GetProperty("content")
                           .GetProperty("parts")[0]
                           .GetProperty("text")
                           .GetString();

                    return textResult;
                }

            }
            catch
            {
                return "AI servisinde bir hata oluştu.";
            }
        }
    }
}
