using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("IASessoes")]
    public class IASessao
    {
        [Key]
        public long SessaoId { get; set; }

        public long? ClienteId { get; set; }   // ✔️ PODE SER NULL

        [Required, StringLength(20)]
        public string Origem { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public Cliente? Cliente { get; set; }

        public ICollection<IAMensagem> Mensagens { get; set; } = new List<IAMensagem>();
    }
}
