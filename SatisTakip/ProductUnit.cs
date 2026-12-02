using System.Globalization;

namespace SatisTakip;

public enum ProductUnit
{
    Adet,
    Koli,
    Kg,
    Gr
}

public static class ProductQuantity
{
    public static decimal InitialQuantity(ProductUnit unit) => unit switch
    {
        ProductUnit.Gr => 100m,
        _ => 1m
    };

    public static decimal Step(ProductUnit unit) => unit switch
    {
        ProductUnit.Kg => 0.1m,
        ProductUnit.Gr => 100m,
        _ => 1m
    };

    public static string Format(decimal quantity, ProductUnit unit) =>
        $"{quantity.ToString("0.###", CultureInfo.CurrentCulture)} {unit}";

    public static string FormatTotals(IEnumerable<KeyValuePair<ProductUnit, decimal>> quantities)
    {
        var totals = quantities
            .Where(item => item.Value != 0)
            .OrderBy(item => item.Key)
            .Select(item => Format(item.Value, item.Key));
        var result = string.Join(" · ", totals);
        return result.Length == 0 ? "0" : result;
    }

    public static bool TryParse(string text, ProductUnit productUnit, out decimal quantity)
    {
        quantity = 0;
        var value = text.Trim();
        if (value.Length == 0) return false;

        var suffixStart = value.Length;
        while (suffixStart > 0 && char.IsLetter(value[suffixStart - 1])) suffixStart--;
        var suffix = value[suffixStart..].ToLowerInvariant();
        var amountText = value[..suffixStart].Trim();
        var inputUnit = suffix switch
        {
            "" => productUnit,
            "ad" or "adet" => ProductUnit.Adet,
            "koli" => ProductUnit.Koli,
            "kg" => ProductUnit.Kg,
            "g" or "gr" or "gram" => ProductUnit.Gr,
            _ => (ProductUnit?)null
        };
        if (inputUnit is null || !TryParseAmount(amountText, out var amount) || amount <= 0) return false;

        if (inputUnit != productUnit)
        {
            if (productUnit == ProductUnit.Kg && inputUnit == ProductUnit.Gr)
            {
                amount /= 1000m;
            }
            else if (productUnit == ProductUnit.Gr && inputUnit == ProductUnit.Kg)
            {
                amount *= 1000m;
            }
            else
            {
                return false;
            }
        }

        if (productUnit is (ProductUnit.Adet or ProductUnit.Koli) && amount != decimal.Truncate(amount)) return false;
        quantity = amount;
        return true;
    }

    public static ProductUnit Parse(string? value) =>
        Enum.TryParse<ProductUnit>(value, true, out var unit) ? unit : ProductUnit.Adet;

    private static bool TryParseAmount(string text, out decimal amount)
    {
        amount = 0;
        if (text.Contains(',') && text.Contains('.')) return false;
        var normalized = text.Replace(',', '.');
        return decimal.TryParse(
            normalized,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out amount);
    }
}
