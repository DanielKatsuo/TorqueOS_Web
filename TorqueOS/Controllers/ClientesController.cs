using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using TorqueOS.Models.Clientes;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:Clientes")]
    [Controller]
    public class ClientesController(
        IMapper map,
        IClientesService service,
        TorqueOS_Infra.Data.DataContext context,
        ILogger<ClientesController> logger) : Controller
    {
        private readonly IClientesService _service = service;
        private readonly IMapper _map = map;
        private readonly TorqueOS_Infra.Data.DataContext _context = context;
        private readonly ILogger<ClientesController> _logger = logger;

        public IActionResult Index()
        {
            return View("../Clientes/Index");
        }

        [HttpGet]
        public async Task<IActionResult> Visualizar(int id)
        {
            try
            {
                var cliente = await _service.ObterClienteUnico(id);
                if (cliente == null)
                {
                    return NotFound();
                }

                var veiculos = await _context.Veiculo.AsNoTracking()
                    .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == id)
                    .ToListAsync();

                var servicos = await _context.Servico.AsNoTracking()
                    .Where(s => s.ID_Cliente != null && s.ID_Cliente.ID_Cliente == id)
                    .OrderByDescending(s => s.Dt_Entrada)
                    .ToListAsync();

                // LGPD Art. 18, II: acesso integral inclui lançamentos financeiros vinculados ao titular
                var lancamentosFinanceiros = await _context.LancamentoFinanceiro.AsNoTracking()
                    .Where(l => l.ID_Cliente == id)
                    .OrderByDescending(l => l.DataVencimento)
                    .ToListAsync();

                ViewBag.Veiculos = veiculos;
                ViewBag.Servicos = servicos;
                ViewBag.LancamentosFinanceiros = lancamentosFinanceiros;
                return View("../Clientes/Visualizar", cliente);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao visualizar cliente {ClienteId}.", id);
                return BadRequest("Não foi possível carregar os dados do cliente.");
            }
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarCliente(CadastrarEditarClientes dados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var erros = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(string.IsNullOrWhiteSpace(erros) ? "Dados inválidos." : erros);
                }
                var request = _map.Map<CadastrarClientesDTO>(dados);
                var novoId = await _service.AdicionarClientes(request);
                _logger.LogInformation("LGPD Audit: Usuário {User} cadastrou Cliente ID {ClienteId}.", User.FindFirstValue(ClaimTypes.Email), novoId);
                return Ok(new
                {
                    id = novoId,
                    nome = dados.NomeCliente?.Trim(),
                    telefone = dados.Telefone
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar cliente.");
                return BadRequest("Não foi possível cadastrar o cliente no momento.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SalvarAlteracaoCliente(CadastrarEditarClientes dados)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Dados do cliente inválidos.");
                }
                var request = _map.Map<CadastrarClientesDTO>(dados);
                var response = await _service.AtualizarCliente(request);
                if (response is true)
                {
                    _logger.LogInformation("LGPD Audit: Usuário {User} atualizou Cliente ID {ClienteId}.", User.FindFirstValue(ClaimTypes.Email), dados.Id);
                    return Ok();
                }
                else
                {
                    return NotFound("Cliente não alterado");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar cliente {ClienteId}.", dados.Id);
                return BadRequest("Não foi possível atualizar o cliente no momento.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarCliente(int id)
        {
            try
            {
                var cliente = await _service.ObterClienteUnico(id);
                if (cliente == null)
                {
                    return NotFound();
                }
                var retorno = _map.Map<CadastrarEditarClientes>(cliente);
                return View("../Clientes/Editar", retorno);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar edição do cliente {ClienteId}.", id);
                return BadRequest("Não foi possível carregar os dados para edição.");
            }
        }

        public async Task<IActionResult> ObterTabela(int pagina = 1, string? termoPesquisa = null)
        {
            try
            {
                pagina = Math.Max(1, pagina);
                int tamanhoPagina = 10;
                var retorno = await _service.ObterClientesParaGrid(pagina, tamanhoPagina, termoPesquisa);
                var totalClientes = await _service.GetTotalClientes(termoPesquisa);
                var conversao = _map.Map<IEnumerable<VisualizarClientes>>(retorno);
                var viewModel = new PaginacaoTabela<VisualizarClientes>
                {
                    Itens = conversao,
                    PaginaAtual = pagina,
                    TotalPaginas = (int)Math.Ceiling(totalClientes / (double)tamanhoPagina)
                };

                return PartialView("../Clientes/Partials/_PartialTabela", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar tabela de clientes.");
                return StatusCode(500, "Não foi possível carregar a lista de clientes.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> BuscarClientesParaSelect(string q)
        {
            try
            {
                var clientes = await _service.ObterClientesParaGrid(1, 20, q);
                var resultado = clientes.Select(c => new
                {
                    id = c.IdCliente,
                    nome = c.NomeCliente,
                    telefone = c.Telefone
                });
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clientes para seleção.");
                return StatusCode(500, "Não foi possível buscar clientes no momento.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterDadosParaExclusao(int id)
        {
            try
            {
                var (veiculosCount, servicosCount) = await _service.ObterContagemParaExclusao(id);
                return Ok(new { veiculosCount, servicosCount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter contagem para exclusão do cliente {ClienteId}.", id);
                return BadRequest("Não foi possível verificar vínculos do cliente.");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExcluirCliente(int id)
        {
            try
            {
                var (veiculosCount, servicosCount) = await _service.ObterContagemParaExclusao(id);
                if (veiculosCount > 0 || servicosCount > 0)
                {
                    var msg = "Não é permitido excluir este cliente porque existem ";
                    var motivos = new List<string>();
                    if (veiculosCount > 0) motivos.Add($"{veiculosCount} veículo(s)");
                    if (servicosCount > 0) motivos.Add($"{servicosCount} ordem(ns) de serviço");
                    msg += string.Join(" e ", motivos) + " associado(s). Utilize a anonimização LGPD (/Clientes/AnonimizarCliente) para remover os dados pessoais mantendo o histórico fiscal.";
                    return BadRequest(msg);
                }

                await _service.ExcluirCliente(id);
                _logger.LogInformation("LGPD Audit: Admin {User} excluiu Cliente ID {ClienteId}.", User.FindFirstValue(ClaimTypes.Email), id);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir cliente {ClienteId}.", id);
                return BadRequest("Não foi possível excluir o cliente no momento.");
            }
        }

        /// <summary>
        /// LGPD Art. 18, IV e VI: Anonimização irreversível de dados pessoais do cliente preservando histórico fiscal/garantia.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AnonimizarCliente(int id)
        {
            try
            {
                var cliente = await _context.Cliente.FindAsync(id);
                if (cliente == null) return NotFound("Cliente não encontrado.");

                cliente.Nome = $"Cliente Anonimizado #{id}";
                cliente.Contato = "00000000000";
                cliente.Usuario = User.Identity?.Name ?? "Admin";

                await _context.SaveChangesAsync();
                _logger.LogInformation("LGPD Audit: Admin {User} anonimizou dados pessoais do Cliente ID {ClienteId}.", User.FindFirstValue(ClaimTypes.Email), id);
                return Ok(new { success = true, message = "Dados pessoais do cliente anonimizados com sucesso." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao anonimizar cliente {ClienteId}.", id);
                return BadRequest("Não foi possível anonimizar o cliente no momento.");
            }
        }

        /// <summary>
        /// LGPD Art. 18, II e V: Exportação estruturada (JSON) de todos os dados vinculados ao titular.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportarDadosCliente(int id)
        {
            try
            {
                var cliente = await _context.Cliente.AsNoTracking().FirstOrDefaultAsync(c => c.ID_Cliente == id);
                if (cliente == null) return NotFound("Cliente não encontrado.");

                var veiculos = await _context.Veiculo.AsNoTracking()
                    .Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == id)
                    .Select(v => new { v.ID_Veiculo, v.Placa, v.Marca, v.Modelo, v.Ano, v.Quilometragem })
                    .ToListAsync();

                var servicos = await _context.Servico.AsNoTracking()
                    .Where(s => s.ID_Cliente != null && s.ID_Cliente.ID_Cliente == id)
                    .Select(s => new { s.ID_Servico, s.Cod_Pedido, s.Dt_Entrada, s.Dt_Saida, Status = s.Status.ToString(), s.Quilometragem, s.DefeitoReclamado, s.Diagnostico, s.Desconto })
                    .ToListAsync();

                var lancamentos = await _context.LancamentoFinanceiro.AsNoTracking()
                    .Where(l => l.ID_Cliente == id)
                    .Select(l => new { l.ID_Lancamento, Tipo = l.Tipo.ToString(), l.Descricao, l.Valor, l.DataVencimento, l.DataPagamento, Status = l.Status.ToString(), FormaPagamento = l.FormaPagamento.ToString(), l.Categoria })
                    .ToListAsync();

                var pacote = new
                {
                    ExportadoEmUtc = DateTime.UtcNow,
                    BaseLegal = "LGPD — Lei nº 13.709/2018, Art. 18, II e V (Acesso e Portabilidade)",
                    Titular = new { cliente.ID_Cliente, cliente.Nome, cliente.Contato, cliente.DT_Cadastro },
                    Veiculos = veiculos,
                    OrdensDeServico = servicos,
                    LancamentosFinanceiros = lancamentos
                };

                _logger.LogInformation("LGPD Audit: Admin {User} exportou dados (portabilidade) do Cliente ID {ClienteId}.", User.FindFirstValue(ClaimTypes.Email), id);

                var json = JsonSerializer.Serialize(pacote, new JsonSerializerOptions { WriteIndented = true });
                return File(Encoding.UTF8.GetBytes(json), "application/json", $"cliente-{id}-lgpd.json");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao exportar dados LGPD do cliente {ClienteId}.", id);
                return StatusCode(500, "Não foi possível exportar os dados do cliente.");
            }
        }
    }
}
