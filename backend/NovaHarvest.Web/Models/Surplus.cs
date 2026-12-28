namespace NovaHarvest.Web.Models;

public class Surplus
{
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public int Id { get; set; }
    public string Product { get; set; } = "";
    public string Category { get; set; } = "";
    public string Producer { get; set; } = "";
    public string Village { get; set; } = "";
    public DateTime HarvestDate { get; set; }
    public int AvailableKg { get; set; }
    public int ReservedKg { get; set; }
    public decimal PricePerKg { get; set; }
    public string? Note { get; set; }

    public int RemainingKg => AvailableKg - ReservedKg;

    public int FullBoxes => RemainingKg / BoxKg;

    public int LooseKg => RemainingKg % BoxKg;

    public decimal DiscountedPricePerKg => PricePerKg * (1 - SurplusDiscount);

    public decimal TotalValue => RemainingKg * DiscountedPricePerKg;

    public DateTime ConsumeBefore => HarvestDate.AddDays(ShelfLifeDays);

    public int DaysToConsume => (ConsumeBefore - DateTime.Today).Days;

    public string Status => RemainingKg == 0
        ? "Agotado"
        : (RemainingKg < LowStockKg ? "¡Últimos kilos!" : "Disponible");

    public bool IsOutOfStock => RemainingKg == 0;

    public bool IsUrgent => DaysToConsume <= 2 && RemainingKg > 0;
}