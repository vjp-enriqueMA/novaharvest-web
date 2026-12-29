using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public string? Text { get; private set; }
    public string? Category { get; private set; }
    public string? Village { get; private set; }
    public bool ExcludeOutOfStock { get; private set; }

    public List<Surplus> Surpluses { get; private set; } = [];

    public decimal TotalValue { get; private set; }

    public Dictionary<string, int> KgByCategory { get; private set; } = [];

    public void OnGet(string? text, string? category, string? village, bool excludeOutOfStock)
    {
        Text = text;
        Category = category;
        Village = village;
        ExcludeOutOfStock = excludeOutOfStock;

        Surpluses = Catalog.Search(text, category, village, excludeOutOfStock);

        TotalValue = Surpluses.Sum(s => s.TotalValue);

        KgByCategory = Surpluses
            .GroupBy(s => s.Category)
            .ToDictionary(g => g.Key, g => g.Sum(s => s.RemainingKg));
    }
}