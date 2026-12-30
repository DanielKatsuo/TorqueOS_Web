using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class PasswordHasherServiceTests
{
    private readonly PasswordHasherService _service = new();

    [Fact]
    public void HashPassword_DeveGerarFormatoComTresPartesEValidarSenhaCorreta()
    {
        var hash = _service.HashPassword("SenhaForte@123");

        var partes = hash.Split('.');
        Assert.Equal(3, partes.Length);
        Assert.Equal("600000", partes[0]);
        Assert.True(_service.VerifyPassword(hash, "SenhaForte@123"));
        Assert.False(_service.VerifyPassword(hash, "SenhaErrada@123"));
    }

    [Fact]
    public void HashPassword_MesmaSenhaDuasVezes_DeveGerarHashesDiferentesPorSaltAleatorio()
    {
        var hash1 = _service.HashPassword("SenhaForte@123");
        var hash2 = _service.HashPassword("SenhaForte@123");

        Assert.NotEqual(hash1, hash2);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void HashPassword_ComSenhaVaziaOuNula_DeveLancarArgumentException(string? senha)
    {
        Assert.Throws<ArgumentException>(() => _service.HashPassword(senha!));
    }

    [Theory]
    [InlineData("", "senha")]
    [InlineData("hash", "")]
    [InlineData("formato-invalido", "senha")]
    [InlineData("abc.salt.hash", "senha")]
    [InlineData("1000.!!!invalid-base64!!!.hash", "senha")]
    public void VerifyPassword_ComEntradasInvalidasOuCorrompidas_DeveRetornarFalse(string hash, string senha)
    {
        Assert.False(_service.VerifyPassword(hash, senha));
    }
}
