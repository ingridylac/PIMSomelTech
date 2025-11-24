using System;

namespace SomelTechDesktop.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int ClienteId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int StatusId { get; set; } = 1; // ABERTO
        public DateTime CriadoEm { get; set; }
        public DateTime? ResolvidoEm { get; set; }
        public int? UsuarioResponsavelId { get; set; }
        public byte? Prioridade { get; set; } // 1 Alta, 2 Média, 3 Baixa
        public string? Origem { get; set; }   // DESKTOP, WEB, etc.
    }
}
