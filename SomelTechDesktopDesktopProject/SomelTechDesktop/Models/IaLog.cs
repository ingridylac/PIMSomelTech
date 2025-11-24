using System;

namespace SomelTechDesktop.Models
{
    public class IaLog
    {
        public int IaLogId { get; set; }
        public int? UsuarioId { get; set; }
        public int? ClienteId { get; set; }
        public string? Origem { get; set; }   // DESKTOP, WEB, etc.
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;
        public double? CustoToken { get; set; }
        public DateTime DataLog { get; set; }
    }
}
