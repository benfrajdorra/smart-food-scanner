namespace SmartFoodScanner;

/// <summary>
/// Produit alimentaire. Objet immuable : toutes les validations sont faites dans le constructeur.
/// Les valeurs nutritionnelles sont "nullable" (double?) : null = information MANQUANTE,
/// ce qui est très différent de 0 (c'est le point clé du sujet).
/// Valeurs exprimées pour 100 g.
/// </summary>
public class Product
{
    private readonly List<Ingredient> _ingredients;
    private readonly List<string> _traces;

    public int Id { get; }
    public string Barcode { get; }
    public string Name { get; }
    public string Brand { get; }
    public string Category { get; }

    // Exposé en lecture seule : on ne peut pas modifier la liste de l'extérieur (encapsulation)
    public IReadOnlyList<Ingredient> Ingredients => _ingredients;

    // Mentions "peut contenir des traces de ..."
    public IReadOnlyList<string> Traces => _traces;

    public double? EnergyKcal { get; }
    public double? Proteins { get; }
    public double? Carbs { get; }
    public double? Sugars { get; }
    public double? Fats { get; }
    public double? Salt { get; }

    /// <summary>
    /// Vrai si les informations indispensables à l'analyse sont présentes :
    /// ingrédients, calories, protéines, sucres, sel.
    /// (Glucides et lipides sont optionnels car absents des données de test imposées.)
    /// </summary>
    public bool IsDataComplete => GetMissingFields().Count == 0;

    public Product(int id, string barcode, string name, string brand, string category,
                   IEnumerable<Ingredient>? ingredients,
                   double? energyKcal = null, double? proteins = null, double? carbs = null,
                   double? sugars = null, double? fats = null, double? salt = null,
                   IEnumerable<string>? traces = null)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), id, "L'identifiant du produit doit être strictement positif.");

        if (string.IsNullOrWhiteSpace(barcode))
            throw new ArgumentException("Le code-barres ne peut pas être vide.", nameof(barcode));
        barcode = barcode.Trim();
        if (barcode.Length < 6 || barcode.Length > 14 || !barcode.All(char.IsDigit))
            throw new ArgumentException($"Code-barres invalide '{barcode}' : il doit contenir 6 à 14 chiffres.", nameof(barcode));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom du produit ne peut pas être vide.", nameof(name));

        Id = id;
        Barcode = barcode;
        Name = name.Trim();
        Brand = string.IsNullOrWhiteSpace(brand) ? "Inconnue" : brand.Trim();
        Category = string.IsNullOrWhiteSpace(category) ? "Non classé" : category.Trim();

        _ingredients = ingredients?.ToList() ?? new List<Ingredient>();
        _traces = traces?.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToList() ?? new List<string>();

        // Validation des valeurs nutritionnelles (pour 100 g)
        EnergyKcal = ValidateNutrient(energyKcal, "calories", 900);
        Proteins   = ValidateNutrient(proteins, "protéines", 100);
        Carbs      = ValidateNutrient(carbs, "glucides", 100);
        Sugars     = ValidateNutrient(sugars, "sucres", 100);
        Fats       = ValidateNutrient(fats, "lipides", 100);
        Salt       = ValidateNutrient(salt, "sel", 100);
    }

    private static double? ValidateNutrient(double? value, string label, double max)
    {
        if (value is null) return null;   // manquant : accepté, mais signalé plus tard
        if (double.IsNaN(value.Value) || value.Value < 0 || value.Value > max)
            throw new ArgumentOutOfRangeException(label, value,
                $"Valeur nutritionnelle invalide pour '{label}' : {value} (attendu entre 0 et {max} pour 100 g).");
        return value;
    }

    /// <summary>Liste lisible des informations indispensables qui manquent.</summary>
    public List<string> GetMissingFields()
    {
        var missing = new List<string>();
        if (_ingredients.Count == 0) missing.Add("Liste d'ingrédients");
        if (EnergyKcal is null) missing.Add("Calories");
        if (Proteins is null) missing.Add("Protéines");
        if (Sugars is null) missing.Add("Sucres");
        if (Salt is null) missing.Add("Sel");
        return missing;
    }

    private static string Fmt(double? v, string unit = "") =>
        v.HasValue ? $"{v.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}{unit}" : "N/D";

    public override string ToString() =>
        $"[{Barcode}] {Name} ({Brand}, {Category}) | {Fmt(EnergyKcal, " kcal")} | prot. {Fmt(Proteins, " g")} | " +
        $"sucres {Fmt(Sugars, " g")} | sel {Fmt(Salt, " g")} | ingrédients : " +
        (_ingredients.Count == 0 ? "(aucun)" : string.Join(", ", _ingredients.Select(i => i.Name))) +
        (_traces.Count > 0 ? $" | traces : {string.Join(", ", _traces)}" : "") +
        (IsDataComplete ? "" : "  ⚠ données incomplètes");
}
