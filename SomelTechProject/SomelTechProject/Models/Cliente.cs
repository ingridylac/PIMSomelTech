using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SomelTechProject.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        public long ClienteId { get; set; }

        [Required, StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public char TipoPessoa { get; set; } = 'F';

        [Required, StringLength(20)]
        public string CpfCnpj { get; set; } = string.Empty;

        [EmailAddress, StringLength(254)]
        public string? Email { get; set; }

        [StringLength(30)]
        public string? Telefone { get; set; }

        public char? Sexo { get; set; }

        public bool Status { get; set; } = true;

        [Required]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegações
        public ICollection<Endereco>? Enderecos { get; set; }

        public ICollection<Assinatura> Assinaturas { get; set; } = new List<Assinatura>();

        // 🔥 IMPORTANTE: ligação 1:N com Usuario
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
