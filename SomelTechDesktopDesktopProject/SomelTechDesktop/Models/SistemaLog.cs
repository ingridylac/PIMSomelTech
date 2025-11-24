using System;

namespace SomelTechDesktop.Models
{
    public class SistemaLog
    {
        public int LogId { get; set; }
        public int UsuarioId { get; set; }
        public string Acao { get; set; } = string.Empty;
        public string? Detalhes { get; set; }
        public DateTime DataLog { get; set; }
    }
}
