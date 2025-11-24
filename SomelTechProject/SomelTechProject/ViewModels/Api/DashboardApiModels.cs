using System;
using System.Collections.Generic;

namespace SomelTechProject.ViewModels.Api
{
    public class ClienteDashboardResponse
    {
        public long ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefone { get; set; }

        public List<AssinaturaResumo> Assinaturas { get; set; } = new();
        public List<FaturaResumo> FaturasRecentes { get; set; } = new();
    }

    public class AssinaturaResumo
    {
        public long AssinaturaId { get; set; }
        public string PlanoNome { get; set; } = string.Empty;
        public string TipoPlano { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int DiaVencimento { get; set; }
    }

    public class FaturaResumo
    {
        public long FaturaId { get; set; }
        public string Competencia { get; set; } = string.Empty; // AAAA-MM
        public DateTime Vencimento { get; set; }
        public decimal Valor { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
