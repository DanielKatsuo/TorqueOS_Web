using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TorqueOS.Models.Utils
{
    public class DecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            ArgumentNullException.ThrowIfNull(bindingContext);

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

            var valueAsString = valueProviderResult.FirstValue;
            if (string.IsNullOrWhiteSpace(valueAsString))
            {
                if (Nullable.GetUnderlyingType(bindingContext.ModelType) != null)
                {
                    bindingContext.Result = ModelBindingResult.Success(null);
                }
                else
                {
                    bindingContext.Result = ModelBindingResult.Success(0m);
                }
                return Task.CompletedTask;
            }

            if (TryParseFlexibleDecimal(valueAsString, out var decimalValue))
            {
                bindingContext.Result = ModelBindingResult.Success(decimalValue);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    $"O valor '{valueAsString}' não é um número decimal válido.");
            }

            return Task.CompletedTask;
        }

        public static bool TryParseFlexibleDecimal(string? value, out decimal result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(value)) return false;

            // Remove símbolos monetários, espaços não-quebráveis e normais
            string clean = value.Trim()
                .Replace("R$", "", StringComparison.OrdinalIgnoreCase)
                .Replace("\u00A0", "")
                .Replace(" ", "")
                .Trim();

            if (string.IsNullOrWhiteSpace(clean)) return false;

            // Se contém '.' e ',' (ex: 1.250,50 ou 1,250.50)
            if (clean.Contains('.') && clean.Contains(','))
            {
                int lastDot = clean.LastIndexOf('.');
                int lastComma = clean.LastIndexOf(',');

                if (lastComma > lastDot)
                {
                    // Padrão pt-BR: 1.250,50 -> remove '.' e troca ',' por '.'
                    clean = clean.Replace(".", "").Replace(",", ".");
                }
                else
                {
                    // Padrão US: 1,250.50 -> remove ','
                    clean = clean.Replace(",", "");
                }
            }
            // Se contém apenas vírgula (ex: 50,00 ou 50,5)
            else if (clean.Contains(','))
            {
                clean = clean.Replace(',', '.');
            }
            // Se contém apenas ponto (ex: 50.00 ou 50.5)
            // Já está no formato com '.' decimal para InvariantCulture

            return decimal.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
        }
    }

    public class DecimalModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.Metadata.ModelType == typeof(decimal) || context.Metadata.ModelType == typeof(decimal?))
            {
                return new DecimalModelBinder();
            }

            return null;
        }
    }
}
