namespace SatisTakip;

public sealed class AppUser
{
    public long Id { get; init; }
    public string Username { get; init; } = "";
    public string Role { get; init; } = "Cashier";
    public bool IsActive { get; init; } = true;
    public bool IsAdmin => Role == "Admin";
    public string RoleText => IsAdmin ? "Yönetici" : "Kasiyer";
}

public static class UserSession
{
    public static AppUser? CurrentUser { get; set; }
}

public sealed class StockMovement
{
    public string ProductName { get; init; } = "";
    public DateTime Date { get; init; }
    public string Type { get; init; } = "";
    public string TypeDisplay => Type;
    public ProductUnit Unit { get; init; } = ProductUnit.Adet;
    public decimal Quantity { get; init; }
    public decimal PreviousStock { get; init; }
    public decimal NewStock { get; init; }
    public string QuantityDisplay => ProductQuantity.Format(Quantity, Unit);
    public string PreviousStockDisplay => ProductQuantity.Format(PreviousStock, Unit);
    public string NewStockDisplay => ProductQuantity.Format(NewStock, Unit);
    public string Note { get; init; } = "";
    public string Username { get; init; } = "";
}

public sealed class ProductExpirationBatch
{
    public long Id { get; init; }
    public long ProductId { get; init; }
    public string ProductName { get; init; } = "";
    public string Barcode { get; init; } = "";
    public ProductUnit Unit { get; init; } = ProductUnit.Adet;
    public DateTime ExpirationDate { get; init; }
    public decimal Quantity { get; init; }
    public string QuantityDisplay => ProductQuantity.Format(Quantity, Unit);
}

public sealed class BestSellingProduct
{
    public string ProductName { get; init; } = "";
    public ProductUnit Unit { get; init; } = ProductUnit.Adet;
    public decimal Quantity { get; init; }
    public decimal ReturnedQuantity { get; init; }
    public decimal Revenue { get; init; }
    public decimal RefundedRevenue { get; init; }
    public decimal Cost { get; init; }
    public string QuantityDisplay => ProductQuantity.Format(Quantity, Unit);
    public string ReturnedQuantityDisplay => ProductQuantity.Format(ReturnedQuantity, Unit);
    public decimal Profit => Revenue - Cost;
}

public sealed class SalesReportData
{
    public decimal Revenue { get; init; }
    public decimal RefundedRevenue { get; init; }
    public decimal Cost { get; init; }
    public decimal Quantity { get; init; }
    public decimal ReturnedQuantity { get; init; }
    public Dictionary<ProductUnit, decimal> QuantitiesByUnit { get; } = [];
    public Dictionary<ProductUnit, decimal> ReturnedQuantitiesByUnit { get; } = [];
    public string QuantityDisplay => ProductQuantity.FormatTotals(QuantitiesByUnit);
    public string ReturnedQuantityDisplay => ProductQuantity.FormatTotals(ReturnedQuantitiesByUnit);
    public decimal Profit => Revenue - Cost;
    public List<BestSellingProduct> BestSellers { get; } = [];
}
