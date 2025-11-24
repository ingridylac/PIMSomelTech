using System;

namespace SomelTechDesktop.Models
{
    public class EquipamentoCliente
    {
        public long EquipId { get; set; }
        public long ClienteId { get; set; }
        public string Tipo { get; set; }
        public string Modelo { get; set; }
        public string SerialNumber { get; set; }
        public string LoginPPPoE { get; set; }
        public string SenhaPPPoE { get; set; }
        public string Observacoes { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
