namespace NovaHarvest.Web.Models;

public static class Catalog
{
    public static readonly string[] Categories =
    [
        "Fruta",
        "Frutos secos",
        "Hortalizas"
    ];

    public static readonly string[] Villages =
    [
        "Cabezuela del Valle",
        "Jerte",
        "Navaconcejo",
        "Piornal",
        "Tornavacas",
        "Valdastillas"
    ];

    public static List<Surplus> Surpluses { get; } =
    [
        new()
        {
            Id = 1,
            Product = "Cereza Picota",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-2),
            AvailableKg = 343,
            ReservedKg = 120,
            PricePerKg = 3.20m,
            Note = "<b>Recoger antes de las 14:00</b>"
        },

        new()
        {
            Id = 2,
            Product = "Castaña",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Piornal",
            HarvestDate = DateTime.Today.AddDays(-6),
            AvailableKg = 180,
            ReservedKg = 150,
            PricePerKg = 2.80m
        },

        new()
        {
            Id = 3,
            Product = "Higo",
            Category = "Fruta",
            Producer = "Casa Tomasa",
            Village = "Navaconcejo",
            HarvestDate = DateTime.Today.AddDays(-1),
            AvailableKg = 60,
            ReservedKg = 60,
            PricePerKg = 4.50m,
            Note = "Muy maduros: ideales para mermelada"
        },

        new()
        {
            Id = 4,
            Product = "Ciruela Claudia",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-5),
            AvailableKg = 95,
            ReservedKg = 20,
            PricePerKg = 1.90m
        },

        new()
        {
            Id = 5,
            Product = "Pimiento",
            Category = "Hortalizas",
            Producer = "Hermanos Sánchez",
            Village = "Jerte",
            HarvestDate = DateTime.Today.AddDays(-3),
            AvailableKg = 120,
            ReservedKg = 0,
            PricePerKg = 1.40m,
            Note = "Calibre pequeño"
        },

        new()
        {
            Id = 6,
            Product = "Nuez",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Tornavacas",
            HarvestDate = DateTime.Today,
            AvailableKg = 45,
            ReservedKg = 5,
            PricePerKg = 6.00m
        }
    ];

    /// <summary>Busca un excedente del catálogo por su identificador.</summary>
    /// <param name="id">El identificador del excedente.</param>
    /// <returns>El excedente encontrado o <c>null</c> si no existe.</returns>
    public static Surplus? FindById(int id) => Surpluses.FirstOrDefault(s => s.Id == id);

    /// <summary>Calcula el valor total de los excedentes del catálogo.</summary>
    /// <returns>El valor total de los excedentes.</returns>
    public static decimal TotalValue() => Surpluses.Sum(s => s.TotalValue);

    /// <summary>Cuenta los excedentes que tienen un estado determinado.</summary>
    /// <param name="status">El estado que se quiere contar.</param>
    /// <returns>El número de excedentes con ese estado.</returns>
    public static int CountByStatus(string status) => Surpluses.Count(s => s.Status == status);

    /// <summary>Busca excedentes aplicando los filtros indicados.</summary>
    /// <param name="text">El texto que se busca en el producto.</param>
    /// <param name="category">La categoría seleccionada.</param>
    /// <param name="village">El pueblo seleccionado.</param>
    /// <param name="excludeOutOfStock">Indica si se excluyen los excedentes agotados.</param>
    /// <returns>La lista de excedentes que cumplen los filtros.</returns>
    public static List<Surplus> Search(string? text, string? category, string? village, bool excludeOutOfStock) =>
        Surpluses
            .Where(s => string.IsNullOrWhiteSpace(text)
                        || s.Product.Contains(text, StringComparison.CurrentCultureIgnoreCase))
            .Where(s => string.IsNullOrEmpty(category) || s.Category == category)
            .Where(s => string.IsNullOrEmpty(village) || s.Village == village)
            .Where(s => !excludeOutOfStock || s.Status != "Agotado")
            .ToList();

    /// <summary>Busca el excedente más urgente entre los que tienen kilos.</summary>
    /// <returns>El excedente más urgente o <c>null</c> si no hay ninguno con kilos.</returns>
    public static Surplus? FindMostUrgent()
    {
        Surplus? mostUrgent = null;

        foreach (var surplus in Surpluses)
        {
            if (surplus.RemainingKg > 0 && (mostUrgent is null || surplus.DaysToConsume < mostUrgent.DaysToConsume))
            {
                mostUrgent = surplus;
            }
        }

        return mostUrgent;
    }

    /// <summary>Añade un excedente al catálogo.</summary>
    /// <param name="product">Nombre del producto.</param>
    /// <param name="category">Categoría.</param>
    /// <param name="producer">Productor.</param>
    /// <param name="village">Pueblo.</param>
    /// <param name="harvestDate">Fecha de cosecha.</param>
    /// <param name="availableKg">Kilos disponibles.</param>
    /// <param name="pricePerKg">Precio por kilo.</param>
    /// <param name="note">Nota del productor.</param>
    /// <returns>El excedente añadido.</returns>
    public static Surplus Add(string product, string category, string producer, string village, DateTime harvestDate, int availableKg, decimal pricePerKg, string? note)
    {
        int id = Surpluses.Count == 0 ? 1 : Surpluses.Max(s => s.Id) + 1;

        Surplus surplus = new()
        {
            Id = id,
            Product = product,
            Category = category,
            Producer = producer,
            Village = village,
            HarvestDate = harvestDate,
            AvailableKg = availableKg,
            ReservedKg = 0,
            PricePerKg = pricePerKg,
            Note = note
        };

        Surpluses.Add(surplus);

        return surplus;
    }
}