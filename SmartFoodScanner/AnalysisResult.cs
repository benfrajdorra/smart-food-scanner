namespace SmartFoodScanner;

/// <summary>Résultat complet et EXPLICABLE d'une analyse produit/profil.</summary>
public class AnalysisResult
{
    public Product Product { get; }
    public UserProfile User { get; }

    public CompatibilityStatus Status { get; set; } = CompatibilityStatus.Compatible;

    /// <summary>Raisons de la décision (explicabilité).</summary>
    public List<string> Reasons { get; } = new();

    /// <summary>Allergies de l'utilisateur retrouvées dans les ingrédients.</summary>
    public List<string> DetectedAllergens { get; } = new();

    /// <summary>Allergènes présents dans le produit (indicateur IsAllergen), quel que soit l'utilisateur.</summary>
    public List<string> ProductAllergens { get; } = new();

    /// <summary>Mentions de traces correspondant à une allergie de l'utilisateur.</summary>
    public List<string> TraceWarnings { get; } = new();

    /// <summary>Critères du régime non satisfaits.</summary>
    public List<string> UnmetCriteria { get; } = new();

    /// <summary>Informations manquantes empêchant une conclusion fiable.</summary>
    public List<string> MissingInfo { get; } = new();

    public AnalysisResult(Product product, UserProfile user)
    {
        Product = product;
        User = user;
    }
}
