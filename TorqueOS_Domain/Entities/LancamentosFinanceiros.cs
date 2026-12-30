using System;

namespace TorqueOS_Domain.Entities
{
    public enum TipoLancamento
    {
        Receita = 1,
        Despesa = 2
    }

    public enum StatusLancamento
    {
        Pendente = 0,
        Pago = 1,
        Atrasado = 2,
        Cancelado = 3
    }

    public enum FormaPagamento
    {
        Dinheiro = 1,
        Pix = 2,
        CartaoCredito = 3,
        CartaoDebito = 4,
        Boleto = 5,
        Transferencia = 6,
        Outro = 7
    }

    public class LancamentosFinanceiros : ITenantEntity
    {
        public int ID_Lancamento { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public TipoLancamento Tipo { get; set; } = TipoLancamento.Receita;
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateOnly DataVencimento { get; set; }
        public DateOnly? DataPagamento { get; set; }
        public StatusLancamento Status { get; set; } = StatusLancamento.Pendente;
        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
        public string Categoria { get; set; } = string.Empty;
        
        // Vínculos Opcionais
        public int? ID_Servico { get; set; }
        public Servicos? Servico { get; set; }

        public int? ID_Cliente { get; set; }
        public Clientes? Cliente { get; set; }

        public int? ID_MovimentacaoEstoque { get; set; }
        public MovimentacoesEstoque? MovimentacaoEstoque { get; set; }

        public string? Observacoes { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
