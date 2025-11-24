using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SomelTechProject.Models;

namespace SomelTechProject.Services
{
    public class IAService : IIAService
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly string _apiKey;

        public IAService(IConfiguration config, IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
            _apiKey = config["GeminiSettings:ApiKey"]
                ?? throw new Exception("A API KEY do Gemini não foi encontrada. Configure GeminiSettings:ApiKey nos secrets.");
        }

        // =========================================================
        // CHAT - GEMINI 2.5 FLASH
        // =========================================================
        public async Task<string> ObterRespostaIAAsync(long? clienteId, string mensagem, List<IAMensagem> historico)
        {
            if (string.IsNullOrWhiteSpace(mensagem))
                return "Não entendi sua mensagem. Pode tentar explicar de outro jeito?";

            var client = _httpFactory.CreateClient();

            // modelo que você tem na conta
            var modelName = "models/gemini-2.5-flash";
            var url = $"https://generativelanguage.googleapis.com/v1beta/{modelName}:generateContent?key={_apiKey}";

            // ===== system prompt básico =====
            var contents = new List<object>
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new
                        {
                            text = "Você é a SomelTechIA, assistente virtual da SomelTech (provedor de internet). " +
                                   "Responda SEMPRE em português do Brasil, de forma clara, educada e objetiva."
                        }
                    }
                }
            };

            // ===== histórico da conversa =====
            foreach (var msg in historico.OrderBy(m => m.CriadoEm))
            {
                var role = msg.Papel.Equals("USER", StringComparison.OrdinalIgnoreCase)
                    ? "user"
                    : "model";

                contents.Add(new
                {
                    role,
                    parts = new[]
                    {
                        new { text = msg.Conteudo }
                    }
                });
            }

            // ===== última mensagem do usuário =====
            contents.Add(new
            {
                role = "user",
                parts = new[]
                {
                    new { text = mensagem }
                }
            });

            var payload = new { contents };

            var json = JsonSerializer.Serialize(payload);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var resp = await client.PostAsync(url, httpContent);
            var respText = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                Console.WriteLine("[ERRO IA] Status " + resp.StatusCode + " - " + respText);
                return "Não consegui falar com o assistente agora. Tente novamente em instantes.";
            }

            try
            {
                using var doc = JsonDocument.Parse(respText);

                var texto = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return string.IsNullOrWhiteSpace(texto)
                    ? "Não consegui gerar uma resposta agora. Tente novamente em instantes."
                    : texto;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERRO IA PARSE] " + ex);
                return "Tive um problema para entender a resposta da IA.";
            }
        }

        // =========================================================
        // CRIAR NOVO TICKET (por enquanto stub)
        // =========================================================
        public Task<long> CriarNovoTicketAsync(long? clienteId, string assunto, string descricao)
        {
            // aqui depois você integra com o banco (SomelTechContext)
            // por enquanto só retorna 0 para não quebrar
            return Task.FromResult(0L);
        }
    }
}
