using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace SomelTechDesktop.Services.Api
{
    public class SupportApiClient
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public SupportApiClient(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _http = new HttpClient();
        }

        public async Task<ChatResponse?> EnviarMensagemAsync(long? clienteId, long? sessaoId, string mensagem)
        {
            var req = new ChatRequest
            {
                ClienteId = clienteId,
                SessaoId = sessaoId,
                Mensagem = mensagem
            };

            var json = JsonSerializer.Serialize(req);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // POST em /api/supportapi/chat
            var resp = await _http.PostAsync($"http://localhost:5193/api/supportapi/chat", content);

            var respBody = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                // Você pode logar isso num TextBox ou arquivo de log
                throw new Exception($"Erro na API ({resp.StatusCode}): {respBody}");
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var dto = JsonSerializer.Deserialize<ChatResponse>(respBody, options);
            return dto;
        }
    }
}
