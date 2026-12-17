using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SmartFoodScanner;

/// <summary>
/// Base de connaissances centralisée (mots-clés d'allergènes, de viande, d'origine animale...).
/// Centraliser évite de répéter ces listes dans plusieurs classes (exigence "pas de répétitions").
/// Limite assumée : analyse par mots-clés, sans reconnaissance linguistique avancée.
/// </summary>
public static class FoodKnowledge
{
    // Groupes d'allergènes : clé canonique -> mots-clés (écrits sans accents, en minuscules)
    private static readonly Dictionary<string, string[]> AllergenGroups = new()
    {
        ["lait"]           = new[] { "lait", "lactose", "caseine", "lactoserum", "whey", "fromage", "creme", "yaourt", "beurre" },
        ["oeufs"]          = new[] { "oeuf", "albumine" },
        ["arachides"]      = new[] { "arachide", "cacahuete" },
        ["gluten"]         = new[] { "ble", "gluten", "orge", "seigle", "avoine", "epeautre", "froment", "semoule" },
        ["celeri"]         = new[] { "celeri" },
        ["soja"]           = new[] { "soja" },
        ["fruits a coque"] = new[] { "noix", "amande", "noisette", "pistache", "cajou" },
        ["poisson"]        = new[] { "poisson", "thon", "saumon", "morue", "anchois" },
        ["crustaces"]      = new[] { "crevette", "crabe", "homard" },
        ["sesame"]         = new[] { "sesame" },
        ["moutarde"]       = new[] { "moutarde" },
    };

    public static readonly string[] MeatKeywords =
    {
        "viande", "boeuf", "veau", "porc", "jambon", "poulet", "dinde", "agneau", "canard",
        "lard", "saindoux", "gelatine", "saucisse", "poisson", "thon", "saumon", "crevette", "anchois"
    };

    // Tout ce qui est d'origine animale : viande + lait + oeufs + autres
    public static readonly string[] AnimalKeywords =
        MeatKeywords
            .Concat(AllergenGroups["lait"])
            .Concat(AllergenGroups["oeufs"])
            .Concat(new[] { "miel", "carmin" })
            .Distinct()
            .ToArray();

    public static readonly string[] GlutenKeywords = AllergenGroups["gluten"];

    // Ingrédients dont on sait qu'ils ne sont PAS d'origine animale
    private static readonly string[] NonAnimalKeywords =
    {
        "cacao", "sucre", "eau", "carotte", "sel", "celeri", "arachide", "farine", "ble", "huile",
        "jus", "fruit", "legume", "riz", "mais", "amidon", "levure", "vinaigre", "epice", "poivre",
        "soja", "avoine", "orge", "noix", "amande", "noisette", "pomme", "tomate", "oignon", "ail"
    };

    // Expressions qui contiennent un mot-clé trompeur ("beurre de cacao" n'est pas du beurre)
    private static readonly (string Src, string Dst)[] Exceptions =
    {
        ("beurre de cacao", "cacao"), ("lait de coco", "coco"), ("noix de coco", "coco")
    };

    /// <summary>Minuscules, sans accents, "œ" -> "oe" : pour comparer sans se soucier de la saisie.</summary>
    public static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var s = text.Trim().ToLowerInvariant().Replace("œ", "oe");
        var sb = new StringBuilder();
        foreach (var c in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        var result = sb.ToString().Normalize(NormalizationForm.FormC);
        foreach (var (src, dst) in Exceptions) result = result.Replace(src, dst);
        return result;
    }

    /// <summary>
    /// Vrai si le texte contient l'un des mots-clés comme MOT entier (pluriel "s" toléré).
    /// Évite les faux positifs : "lait" ne correspond pas à "laitue".
    /// </summary>
    public static bool MatchesAny(string text, IEnumerable<string> keywords)
    {
        var norm = Normalize(text);
        if (norm.Length == 0) return false;
        return keywords.Any(k => Regex.IsMatch(norm, $@"\b{Regex.Escape(k)}s?\b"));
    }

    /// <summary>Traduit une allergie saisie par l'utilisateur en (libellé canonique, mots-clés).</summary>
    public static (string Label, string[] Keywords) ResolveAllergen(string allergy)
    {
        var norm = Normalize(allergy);
        foreach (var group in AllergenGroups)
            if (group.Key == norm || MatchesAny(norm, group.Value))
                return (group.Key, group.Value);

        // Allergie inconnue de la base : on cherche simplement le terme saisi
        return (norm, new[] { norm });
    }

    public static bool IsAllergenName(string name) => AllergenGroups.Values.Any(k => MatchesAny(name, k));
    public static bool IsAnimalName(string name) => MatchesAny(name, AnimalKeywords);
    public static bool IsMeatName(string name) => MatchesAny(name, MeatKeywords);

    /// <summary>Crée un ingrédient en déduisant automatiquement les drapeaux à partir de son nom.</summary>
    public static Ingredient BuildIngredient(int id, string name)
    {
        bool animal = IsAnimalName(name);
        string origin = animal ? OriginStatuses.Animal
                      : MatchesAny(name, NonAnimalKeywords) ? OriginStatuses.NonAnimal
                      : OriginStatuses.Unknown;   // ex. "arômes" : on ne devine pas
        return new Ingredient(id, name, IsAllergenName(name), animal, origin);
    }

    public static List<Ingredient> BuildIngredients(IEnumerable<string> names) =>
        names.Where(n => !string.IsNullOrWhiteSpace(n))
             .Select((n, index) => BuildIngredient(index + 1, n))
             .ToList();
}
