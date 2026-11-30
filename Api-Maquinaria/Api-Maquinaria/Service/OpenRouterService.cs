using Api_Maquinaria.DTOs;
using Api_Maquinaria.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Api_Maquinaria.Service
{
    public class OpenRouterService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public OpenRouterService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string> PreguntarAsync(List<MensajeDto> mensajes)
        {
            var key = _config["OPENROUTER_API_KEY"];

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);

            var body = new
            {
                model = "baidu/ernie-5.5-flash-preview:free",
                messages = mensajes
            };
            var response = await _httpClient.PostAsJsonAsync("https://openrouter.ai/api/v1/chat/completions", body);
            var json = await response.Content.ReadAsStringAsync();
            var documento = JsonDocument.Parse(json);

            return documento.RootElement.GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }
    }
}
