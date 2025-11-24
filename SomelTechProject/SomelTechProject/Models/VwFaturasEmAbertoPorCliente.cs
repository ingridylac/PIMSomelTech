// Models/VMFaturasEmAbertoPorCliente.cs
// Não precisa de [Table], pois é mapeado como View no Context

namespace SomelTechProject.Models
{
    // O nome da classe deve ser o mesmo do seu arquivo
    public class VMFaturasEmAbertoPorCliente
    {
        // Os nomes das propriedades devem coincidir com os campos da sua View no SQL
        public long ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public long FaturaId { get; set; }
        public string Competencia { get; set; } = string.Empty;

        // Assumindo que a coluna Vencimento é DateTime no seu C# model
        public DateTime Vencimento { get; set; }

        // Usando ColumnType explícito para garantir a precisão
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(12, 2)")]
        public decimal Valor { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(12, 2)")]
        public decimal Descontos { get; set; }
    }
}