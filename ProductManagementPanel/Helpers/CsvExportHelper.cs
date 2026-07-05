using System.Globalization;
using System.Text;
using ProductManagementPanel.Models;

namespace ProductManagementPanel.Helpers;

/// <summary>
/// Minimal, dependency-free CSV writer. Handles quoting/escaping so that
/// commas, quotes and newlines inside product data can't corrupt the file.
/// A dedicated helper keeps the controller focused on HTTP concerns.
/// </summary>
public static class CsvExportHelper
{
    private static readonly string[] Headers =
    {
        "Id", "Name", "Description", "Price", "StockQuantity",
        "Category", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy"
    };

    public static byte[] ExportProducts(IEnumerable<Product> products)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", Headers));

        foreach (var p in products)
        {
            var row = new[]
            {
                p.Id.ToString(),
                p.Name,
                p.Description ?? string.Empty,
                p.Price.ToString(CultureInfo.InvariantCulture),
                p.StockQuantity.ToString(),
                p.Category,
                p.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                p.CreatedBy ?? string.Empty,
                p.UpdatedAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty,
                p.UpdatedBy ?? string.Empty
            };

            sb.AppendLine(string.Join(",", row.Select(Escape)));
        }

        // UTF-8 BOM so Excel opens non-ASCII characters correctly.
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string Escape(string field)
    {
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            return $"\"{field.Replace("\"", "\"\"")}\"";
        return field;
    }
}
