// Models/TicketStatus.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace SomelTechProject.Models
{
    [Table("TicketStatus")]
    public class TicketStatus
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        [MaxLength(30)]
        public string Nome { get; set; } = string.Empty;

        // Navegação (Opcional, mas útil)
        public ICollection<Ticket>? Tickets { get; set; }
    }
}