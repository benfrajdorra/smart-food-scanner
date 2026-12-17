namespace SmartFoodScanner;

/// <summary>Résultat final d'une analyse de compatibilité.</summary>
public enum CompatibilityStatus
{
    Compatible,
    Incompatible,
    NeedsVerification   // conclusion fiable impossible (données manquantes, traces...)
}

/// <summary>Régimes alimentaires gérés par le moteur d'analyse.</summary>
public enum DietType
{
    Vegetarian,
    Vegan,
    GlutenFree,
    LowSugar,
    Balanced
}

/// <summary>État d'une certification.</summary>
public enum CertificationStatus
{
    Verified,
    Pending,
    Expired,
    Rejected
}

/// <summary>Les trois situations à distinguer pour une certification (ex. Halal).</summary>
public enum CertificationOutcome
{
    VerifiedCertification,  // preuve officielle valide
    FlaggedIngredient,      // un ingrédient problématique est signalé
    NeedsVerification       // pas de preuve : l'analyse des ingrédients ne suffit pas
}

/// <summary>Valeurs possibles pour Ingredient.OriginStatus.</summary>
public static class OriginStatuses
{
    public const string Animal = "Animal";
    public const string NonAnimal = "NonAnimal";
    public const string Unknown = "Unknown";   // origine non déterminée -> à vérifier
}
