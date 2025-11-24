using System.Collections.Generic;

namespace SomelTechProject.ViewModels.Api
{
    public class ChatRequest
    {
        public long? ClienteId { get; set; }
        public long? SessaoId { get; set; }
        public string Mensagem { get; set; } = string.Empty;
    }

    public class ChatResponse
    {
        public long SessaoId { get; set; }
        public string Resposta { get; set; } = string.Empty;
    }
}
