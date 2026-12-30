using TorqueOS_Domain.Helpers;

namespace TorqueOS_Tests.Domain;

public class StringHelpersTests
{
    [Theory]
    [InlineData("(11) 99999-8888", "11999998888")]
    [InlineData("12.345.678/0001-99", "12345678000199")]
    [InlineData("ABC123def456", "123456")]
    [InlineData("000", "000")]
    [InlineData("sem-numeros!", "")]
    public void SomenteNumeros_ComTexto_DeveRetornarApenasDigitos(string entrada, string esperado)
    {
        var resultado = entrada.SomenteNumeros();

        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SomenteNumeros_ComNuloOuEspacos_DeveRetornarEntradaOriginal(string? entrada)
    {
        var resultado = entrada!.SomenteNumeros();

        Assert.Equal(entrada, resultado);
    }

    [Fact]
    public void RemoverCaracteres_DeveRemoverTodosCaracteresEspecificados()
    {
        var resultado = "12.345.678/0001-99".RemoverCaracteres('.', '/', '-');

        Assert.Equal("12345678000199", resultado);
    }

    [Fact]
    public void RemoverCaracteres_SemCaracteresInformados_DeveRetornarStringInalterada()
    {
        var resultado = "ABC-123".RemoverCaracteres();

        Assert.Equal("ABC-123", resultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RemoverCaracteres_ComNuloOuEspacos_DeveRetornarEntradaOriginal(string? entrada)
    {
        var resultado = entrada!.RemoverCaracteres('-', ' ');

        Assert.Equal(entrada, resultado);
    }
}
