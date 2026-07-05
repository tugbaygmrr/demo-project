using System.Globalization;
using ClosedXML.Excel;
using ProductManagementPanel.Models;
using ProductManagementPanel.ViewModels;

namespace ProductManagementPanel.Helpers;

/// <summary>
/// Excel (.xlsx) export/import for products using ClosedXML. Columns are, in
/// order: Name, Description, Price, StockQuantity, Category. Import parses by
/// column position (row 1 is treated as the header) so it works whatever
/// language the headers are in.
/// </summary>
public static class ExcelHelper
{
    public static byte[] ExportProducts(IEnumerable<Product> products)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Products");

        string[] headers = { "Ad", "Açıklama", "Fiyat", "Stok", "Kategori" };
        for (var i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];
        ws.Row(1).Style.Font.Bold = true;

        var row = 2;
        foreach (var p in products)
        {
            ws.Cell(row, 1).Value = p.Name;
            ws.Cell(row, 2).Value = p.Description ?? string.Empty;
            ws.Cell(row, 3).Value = p.Price;
            ws.Cell(row, 4).Value = p.StockQuantity;
            ws.Cell(row, 5).Value = p.Category;
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    /// <summary>Empty template (header row only) for users to fill in.</summary>
    public static byte[] BuildTemplate() => ExportProducts(Enumerable.Empty<Product>());

    /// <summary>
    /// Parses an uploaded workbook into product form models. Invalid rows are
    /// collected in <paramref name="errors"/> (with their row number) and skipped.
    /// </summary>
    public static List<ProductFormViewModel> ParseProducts(Stream stream, out List<string> errors)
    {
        errors = new List<string>();
        var result = new List<ProductFormViewModel>();

        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheet(1);
        var used = ws.RangeUsed();
        if (used is null) return result;

        foreach (var xlRow in used.RowsUsed().Skip(1)) // skip header
        {
            var rowNumber = xlRow.RowNumber();
            var name = xlRow.Cell(1).GetString().Trim();
            var description = xlRow.Cell(2).GetString().Trim();
            var priceText = xlRow.Cell(3).GetString().Trim();
            var stockText = xlRow.Cell(4).GetString().Trim();
            var category = xlRow.Cell(5).GetString().Trim();

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(category) &&
                string.IsNullOrWhiteSpace(priceText))
                continue; // blank row

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add($"{rowNumber}: ad boş.");
                continue;
            }
            if (string.IsNullOrWhiteSpace(category))
            {
                errors.Add($"{rowNumber}: kategori boş.");
                continue;
            }
            if (!TryParseDecimal(priceText, out var price) || price <= 0)
            {
                errors.Add($"{rowNumber}: geçersiz fiyat ('{priceText}').");
                continue;
            }
            if (!int.TryParse(stockText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var stock) &&
                !int.TryParse(stockText, out stock))
            {
                stock = 0;
            }

            result.Add(new ProductFormViewModel
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(description) ? null : description,
                Price = price,
                StockQuantity = stock < 0 ? 0 : stock,
                Category = category
            });
        }

        return result;
    }

    private static bool TryParseDecimal(string text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value) ||
        decimal.TryParse(text, NumberStyles.Any, CultureInfo.GetCultureInfo("tr-TR"), out value);
}
