using AutoMapper;
using Moq;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class ClientesServiceTests
{
    private readonly Mock<IClientesRepository> _repoMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly ClientesService _service;

    public ClientesServiceTests()
    {
        _service = new ClientesService(_repoMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task AdicionarClientes_QuandoValido_DeveNormalizarNomeETelefoneESalvar()
    {
        var dto = new CadastrarClientesDTO
        {
            NomeCliente = "  João Silva  ",
            Telefone = "(11) 98765-4321"
        };

        var entidadeMapeada = new Clientes
        {
            ID_Cliente = 42,
            Nome = "João Silva",
            Contato = "11987654321"
        };

        _repoMock.Setup(r => r.ClienteExiste("João Silva", "11987654321")).ReturnsAsync(false);
        _mapperMock.Setup(m => m.Map<Clientes>(dto)).Returns(entidadeMapeada);
        _repoMock.Setup(r => r.Add(entidadeMapeada)).Returns(Task.CompletedTask);

        var id = await _service.AdicionarClientes(dto);

        Assert.Equal(42, id);
        Assert.Equal("João Silva", dto.NomeCliente);
        Assert.Equal("11987654321", dto.Telefone);
        Assert.NotEqual(default, entidadeMapeada.DT_Cadastro);
        _repoMock.Verify(r => r.Add(entidadeMapeada), Times.Once);
    }

    [Fact]
    public async Task AdicionarClientes_QuandoClienteJaExiste_DeveLancarExcecao()
    {
        var dto = new CadastrarClientesDTO
        {
            NomeCliente = "Maria",
            Telefone = "11999990000"
        };

        _repoMock.Setup(r => r.ClienteExiste("Maria", "11999990000")).ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<Exception>(() => _service.AdicionarClientes(dto));

        Assert.Contains("Já existe um cliente cadastrado", ex.Message);
        _repoMock.Verify(r => r.Add(It.IsAny<Clientes>()), Times.Never);
    }

    [Fact]
    public async Task ObterClientesParaGrid_DeveRetornarListaMapeada()
    {
        var entidades = new List<Clientes> { new() { ID_Cliente = 1, Nome = "Carlos", Contato = "11999991111" } };
        var dtos = new List<VisualizarClientesDTO> { new() { IdCliente = 1, NomeCliente = "Carlos" } };

        _repoMock.Setup(r => r.GetClientesForGrid(1, 10, "Car")).ReturnsAsync(entidades);
        _mapperMock.Setup(m => m.Map<IEnumerable<VisualizarClientesDTO>>(entidades)).Returns(dtos);

        var resultado = await _service.ObterClientesParaGrid(1, 10, "Car");

        Assert.Single(resultado);
        Assert.Equal("Carlos", resultado.First().NomeCliente);
    }

    [Fact]
    public async Task GetTotalClientes_DeveRepassarValorDoRepositorio()
    {
        _repoMock.Setup(r => r.GetTotalClientes("Silva")).ReturnsAsync(7);

        var total = await _service.GetTotalClientes("Silva");

        Assert.Equal(7, total);
    }

    [Fact]
    public async Task ObterClienteUnico_DeveRetornarDtoMapeado()
    {
        var entidade = new Clientes { ID_Cliente = 5, Nome = "Ana", Contato = "11988887777" };
        var dto = new VisualizarClientesDTO { IdCliente = 5, NomeCliente = "Ana" };

        _repoMock.Setup(r => r.GetById(5)).ReturnsAsync(entidade);
        _mapperMock.Setup(m => m.Map<VisualizarClientesDTO>(entidade)).Returns(dto);

        var resultado = await _service.ObterClienteUnico(5);

        Assert.Equal(5, resultado.IdCliente);
        Assert.Equal("Ana", resultado.NomeCliente);
    }

    [Fact]
    public async Task AtualizarCliente_DeveNormalizarCamposEChamarRepositorio()
    {
        var dto = new CadastrarClientesDTO
        {
            id = 10,
            NomeCliente = "  Pedro  ",
            Telefone = "(21) 99999-1111"
        };
        var entidade = new Clientes { ID_Cliente = 10, Nome = "Pedro", Contato = "21999991111" };

        _mapperMock.Setup(m => m.Map<Clientes>(dto)).Returns(entidade);
        _repoMock.Setup(r => r.UpdateCliente(entidade)).ReturnsAsync(true);

        var atualizado = await _service.AtualizarCliente(dto);

        Assert.True(atualizado);
        Assert.Equal("Pedro", dto.NomeCliente);
        Assert.Equal("21999991111", dto.Telefone);
        _repoMock.Verify(r => r.UpdateCliente(entidade), Times.Once);
    }

    [Fact]
    public async Task ObterContagemParaExclusao_DeveRetornarTuplaDoRepositorio()
    {
        _repoMock.Setup(r => r.ObterContagemParaExclusao(3)).ReturnsAsync((2, 5));

        var (veiculos, servicos) = await _service.ObterContagemParaExclusao(3);

        Assert.Equal(2, veiculos);
        Assert.Equal(5, servicos);
    }

    [Fact]
    public async Task ExcluirCliente_DeveChamarRepositorio()
    {
        _repoMock.Setup(r => r.ExcluirCliente(9)).Returns(Task.CompletedTask);

        await _service.ExcluirCliente(9);

        _repoMock.Verify(r => r.ExcluirCliente(9), Times.Once);
    }
}
