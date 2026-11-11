using System.Globalization;
using System.Text;
using Common.Models;
using Microsoft.VisualBasic.FileIO;

namespace Common.Services;

public static class ReserveInventoryCsv
{
    private const string NameColumn = "Component Name";
    private const string LifeColumn = "Useful Life";
    private const string CostColumn = "Replacement Cost";

    public static byte[] Export(IEnumerable<ReserveComponent> inventory)
    {
        var csv = new StringBuilder();
        csv.Append(NameColumn).Append(',').Append(LifeColumn).Append(',').Append(CostColumn).Append("\r\n");

        foreach (var component in inventory)
        {
            csv.Append('"').Append(component.Name.Replace("\"", "\"\"")).Append("\",")
                .Append(component.UsefulLife.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(component.ReplacementCost.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    public static List<ReserveComponent> Import(string csv)
    {
        using var reader = new StringReader(csv.TrimStart('\uFEFF'));
        using var parser = new TextFieldParser(reader) { HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = false };
        parser.SetDelimiters(",");

        try
        {
            var header = parser.ReadFields() ?? [];
            var columnNames = header.Select(name => name.Trim()).ToArray();
            var nameIndex = FindColumn(columnNames, NameColumn);
            var lifeIndex = FindColumn(columnNames, LifeColumn);
            var costIndex = FindColumn(columnNames, CostColumn);
            var inventory = new List<ReserveComponent>();

            while (!parser.EndOfData)
            {
                var row = parser.LineNumber;
                var fields = parser.ReadFields();
                if (fields is null)
                {
                    break;
                }

                if (fields.Length != header.Length)
                {
                    throw new FormatException($"Line {row} has the wrong number of columns.");
                }

                var name = fields[nameIndex];
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new FormatException($"Line {row} needs a component name.");
                }

                if (!int.TryParse(fields[lifeIndex], NumberStyles.Integer, CultureInfo.InvariantCulture, out int life) || life < 1)
                {
                    throw new FormatException($"Line {row} needs a useful life of at least one whole year.");
                }

                const NumberStyles decimalStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
                if (!decimal.TryParse(fields[costIndex].Trim(), decimalStyle, CultureInfo.InvariantCulture, out decimal cost) || cost < 0)
                {
                    throw new FormatException($"Line {row} needs a nonnegative replacement cost, such as 1250.50.");
                }

                inventory.Add(new ReserveComponent { Name = name, UsefulLife = life, ReplacementCost = cost });
            }

            return inventory;
        }
        catch (MalformedLineException error)
        {
            throw new FormatException($"Line {error.LineNumber} has invalid CSV quoting or delimiters.", error);
        }
    }

    private static int FindColumn(string[] header, string column)
    {
        int index = Array.FindIndex(header, name => string.Equals(name, column, StringComparison.OrdinalIgnoreCase));
        if (index < 0 || Array.FindLastIndex(header, name => string.Equals(name, column, StringComparison.OrdinalIgnoreCase)) != index)
        {
            throw new FormatException($"The CSV needs exactly one {column} column.");
        }

        return index;
    }
}
