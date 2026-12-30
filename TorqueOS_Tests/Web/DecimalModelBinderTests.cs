using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;
using TorqueOS.Models.Utils;

namespace TorqueOS_Tests.Web;

public class DecimalModelBinderTests
{
    [Theory]
    [InlineData("1.250,50", 1250.50)]
    [InlineData("1,250.50", 1250.50)]
    [InlineData("R$ 50,00", 50.00)]
    [InlineData("r$\u00A01.999,99", 1999.99)]
    [InlineData("50,5", 50.5)]
    [InlineData("50.75", 50.75)]
    [InlineData("0", 0)]
    public void TryParseFlexibleDecimal_ComFormatosValidos_DeveConverterCorretamente(string entrada, double esperado)
    {
        var ok = DecimalModelBinder.TryParseFlexibleDecimal(entrada, out var resultado);

        Assert.True(ok);
        Assert.Equal((decimal)esperado, resultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("R$   ")]
    [InlineData("abc")]
    public void TryParseFlexibleDecimal_ComEntradasInvalidas_DeveRetornarFalse(string? entrada)
    {
        var ok = DecimalModelBinder.TryParseFlexibleDecimal(entrada, out var resultado);

        Assert.False(ok);
        Assert.Equal(0m, resultado);
    }

    [Fact]
    public async Task BindModelAsync_ComValorPtBrValido_DeveRetornarSucesso()
    {
        var binder = new DecimalModelBinder();
        var context = CriarBindingContext(typeof(decimal), "Valor", "R$ 349,90");

        await binder.BindModelAsync(context);

        Assert.True(context.Result.IsModelSet);
        Assert.Equal(349.90m, context.Result.Model);
        Assert.Equal(0, context.ModelState.ErrorCount);
    }

    [Fact]
    public async Task BindModelAsync_ComVazioParaDecimalNullable_DeveRetornarNull()
    {
        var binder = new DecimalModelBinder();
        var context = CriarBindingContext(typeof(decimal?), "Desconto", "   ");

        await binder.BindModelAsync(context);

        Assert.True(context.Result.IsModelSet);
        Assert.Null(context.Result.Model);
    }

    [Fact]
    public async Task BindModelAsync_ComVazioParaDecimalNaoNullable_DeveRetornarZero()
    {
        var binder = new DecimalModelBinder();
        var context = CriarBindingContext(typeof(decimal), "Valor", "");

        await binder.BindModelAsync(context);

        Assert.True(context.Result.IsModelSet);
        Assert.Equal(0m, context.Result.Model);
    }

    [Fact]
    public async Task BindModelAsync_ComTextoInvalido_DeveAdicionarErroNoModelState()
    {
        var binder = new DecimalModelBinder();
        var context = CriarBindingContext(typeof(decimal), "Valor", "invalido");

        await binder.BindModelAsync(context);

        Assert.False(context.Result.IsModelSet);
        Assert.False(context.ModelState.IsValid);
        Assert.True(context.ModelState.ContainsKey("Valor"));
    }

    private static DefaultModelBindingContext CriarBindingContext(Type modelType, string modelName, string value)
    {
        var metadataProvider = new EmptyModelMetadataProvider();
        return new DefaultModelBindingContext
        {
            ModelName = modelName,
            ModelMetadata = metadataProvider.GetMetadataForType(modelType),
            ModelState = new ModelStateDictionary(),
            ValueProvider = new SimpleValueProvider(modelName, value)
        };
    }

    private sealed class SimpleValueProvider(string key, string value) : IValueProvider
    {
        public bool ContainsPrefix(string prefix) => string.Equals(prefix, key, StringComparison.OrdinalIgnoreCase);

        public ValueProviderResult GetValue(string requestedKey) =>
            string.Equals(requestedKey, key, StringComparison.OrdinalIgnoreCase)
                ? new ValueProviderResult(new StringValues(value))
                : ValueProviderResult.None;
    }
}
