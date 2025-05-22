using System.Globalization;

namespace Finanzauto.Plaza.Application.Extensions
{
    public static class StringExtensions
    {
        public static decimal ToDecimal(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            var normalized = input.Replace(".", "").Replace(",", ".");
            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;
            throw new FormatException($"Input inválido: {input}");
        }
    }
}
