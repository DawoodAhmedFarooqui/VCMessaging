using System.Globalization;
using System.Text.RegularExpressions;
using VCMessaging.Application.Exceptions;
using VCMessaging.Domain.Entities;

namespace VCMessaging.Application.Services;

public static partial class TemplateProcessor
{
    private static readonly CultureInfo GermanCulture = CultureInfo.GetCultureInfo("de-DE");

    public static string Process(string templateBody, Customer customer)
    {
        ArgumentNullException.ThrowIfNull(templateBody);
        ArgumentNullException.ThrowIfNull(customer);

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["CreditNumber"] = customer.CreditNumber,
            ["Name"] = customer.Name,
            ["Amount"] = customer.Amount.ToString("N2", GermanCulture) + " €",
            ["DueDate"] = customer.DueDate.ToString("dd.MM.yyyy", GermanCulture)
        };

        return PlaceholderRegex().Replace(templateBody, match =>
        {
            var key = match.Groups["key"].Value.Trim();

            return values.TryGetValue(key, out var value) ? value : 
                throw new TemplateProcessorException($"Unsupported placeholder '{match.Value}' in the template.");
        });
    }

    [GeneratedRegex(@"\{(?<key>[^{}]+)\}")]
    private static partial Regex PlaceholderRegex();
}