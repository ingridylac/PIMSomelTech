// Models/Ticket.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Tickets")]
    public class Ticket
    {
        [Key]
        public long TicketId { get; set; }

        [Required]
        public long ClienteId { get; set; }

        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty; // Mapeia para o campo Assunto ou Titulo

        public string? Descricao { get; set; }

        // Chaves Estrangeiras
        public int StatusId { get; set; }

        public DateTime CriadoEm { get; set; }

        public DateTime? ResolvidoEm { get; set; }

        public long? UsuarioResponsavelId { get; set; }

        public byte? Prioridade { get; set; }

        [MaxLength(30)]
        public string? Origem { get; set; }

        // Propriedades de Navegação
        [ForeignKey("StatusId")]
        public TicketStatus? Status { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }
    }
}