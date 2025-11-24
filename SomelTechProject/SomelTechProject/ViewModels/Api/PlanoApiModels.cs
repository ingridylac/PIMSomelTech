using System;

namespace SomelTechProject.ViewModels.Api
{
    public class PlanoResponse
    {
        public long PlanoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // PlanType.Name
        public decimal PrecoMensal { get; set; }
        public bool Ativo { get; set; }
    }
}
