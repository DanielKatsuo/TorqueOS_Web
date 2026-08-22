using System;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.DTOs.Pecas
{
    public class HistoricoMovimentacaoDTO
    {
        public int ID_Movimentacao { get; set; }
        public int ID_Peca { get; set; }
        public string PecaNome { get; set; } = string.Empty;
        public string CodigoSKU { get; set; } = string.Empty;
        public TipoMovimentacao Tipo { get; set; }
        public decimal Quantidade { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoPosterior { get; set; }
        public int? ID_Servico { get; set; }
        public string? Observacao { get; set; }
        public string? UsuarioNome { get; set; }
        public DateTime DataMovimentacao { get; set; }
    }
}
