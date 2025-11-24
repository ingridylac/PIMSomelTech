namespace SomelTechDesktop.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        // ADMIN, TECNICO, SUPORTE
        public string Cargo { get; set; } = "SUPORTE";
        public bool Ativo { get; set; } = true;
    }
}
