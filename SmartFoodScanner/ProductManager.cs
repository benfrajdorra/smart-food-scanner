namespace SmartFoodScanner;

/// <summary>Gère la collection de produits : ajout, recherche, statistiques (LINQ).</summary>
public class ProductManager
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> Products => _products;
    public int Count => _products.Count;

    /// <summary>Prochain identifiant disponible.</summary>
    public int NextId() => _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;

    // ---------- Ajout ----------

    /// <summary>
    /// Ajoute un produit après avoir vérifié : liste d'ingrédients non vide et code-barres unique.
    /// </summary>
    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.Ingredients.Count == 0)
            throw new ArgumentException(
                $"Impossible d'ajouter « {product.Name} » : la liste d'ingrédients est vide.", nameof(product));

        if (_products.Any(p => p.Barcode == product.Barcode))
            throw new DuplicateProductException(product.Barcode);

        _products.Add(product);
    }

    // ---------- Recherche ----------

    /// <summary>Retourne le produit ou lève ProductNotFoundException.</summary>
    public Product GetByBarcode(string barcode)
    {
        var key = barcode?.Trim() ?? "";
        return _products.FirstOrDefault(p => p.Barcode == key)
               ?? throw new ProductNotFoundException(key);
    }

    /// <summary>Recherche par nom OU marque, sans tenir compte de la casse.</summary>
    public IEnumerable<Product> SearchByNameOrBrand(string term)
    {
        if (string.IsNullOrWhiteSpace(term)) return Enumerable.Empty<Product>();
        var t = term.Trim();
        return _products.Where(p => p.Name.Contains(t, StringComparison.OrdinalIgnoreCase)
                                 || p.Brand.Contains(t, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Produits dont le sucre dépasse un seuil (les produits sans donnée de sucre sont ignorés, pas comptés comme 0).</summary>
    public IEnumerable<Product> GetProductsWithSugarAbove(double threshold) =>
        _products.Where(p => p.Sugars.HasValue && p.Sugars.Value > threshold);

    // ---------- Statistiques LINQ ----------

    public IEnumerable<Product> GetTopSugarProducts(int count = 3) =>
        _products.Where(p => p.Sugars.HasValue)
                 .OrderByDescending(p => p.Sugars!.Value)
                 .Take(count);

    public Product? GetLowestSaltProduct() =>
        _products.Where(p => p.Salt.HasValue)
                 .OrderBy(p => p.Salt!.Value)
                 .FirstOrDefault();

    /// <summary>Moyenne des calories des produits ayant cette donnée (null si aucune).</summary>
    public double? GetAverageCalories()
    {
        var values = _products.Where(p => p.EnergyKcal.HasValue)
                              .Select(p => p.EnergyKcal!.Value)
                              .ToList();
        return values.Count == 0 ? null : values.Average();
    }
}
