namespace TorqueOS.Models.Utils
{
    public class PaginaçãoTabela<T> where T : class
    {
        public required IEnumerable<T> Itens { get; set; }
        public int PaginaAtual { get; set; }
        public int TotalPaginas { get; set; }
        public bool TemPaginaAnterior => PaginaAtual > 1;
        public bool TemProximaPagina => PaginaAtual < TotalPaginas;
    }
}
