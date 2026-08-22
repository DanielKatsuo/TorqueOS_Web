namespace TorqueOS_Domain.DTOs.Pecas
{
    public class CadastrarPecaDTO
    {
        public string CodigoSKU { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string UnidadeMedida { get; set; } = "UN";
        public decimal QuantidadeAtual { get; set; } = 0;
        public decimal QuantidadeMinima { get; set; } = 1;
        public decimal PrecoCusto { get; set; } = 0;
        public decimal PrecoVenda { get; set; } = 0;
    }
}
