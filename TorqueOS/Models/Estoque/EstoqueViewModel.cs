using System.Collections.Generic;
using TorqueOS_Domain.DTOs.Pecas;

namespace TorqueOS.Models.Estoque
{
    public class EstoqueDashboardViewModel
    {
        public int TotalItensCadastrados { get; set; }
        public int TotalItensEmAlerta { get; set; }
        public decimal ValorTotalCustoEstoque { get; set; }
        public decimal ValorTotalVendaEstoque { get; set; }
        public List<string> CategoriasDisponiveis { get; set; } = new();
        public string? TermoPesquisa { get; set; }
        public string? CategoriaSelecionada { get; set; }
        public bool ApenasAbaixoDoMinimo { get; set; }
    }

    public class PecaTabelaViewModel
    {
        public int ID_Peca { get; set; }
        public string CodigoSKU { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string UnidadeMedida { get; set; } = "UN";
        public decimal QuantidadeAtual { get; set; }
        public decimal QuantidadeMinima { get; set; }
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public bool EstaAbaixoDoMinimo => QuantidadeAtual <= QuantidadeMinima;
        public bool EstaZerado => QuantidadeAtual <= 0;
        public decimal MargemLucroReais => PrecoVenda - PrecoCusto;
    }
}
