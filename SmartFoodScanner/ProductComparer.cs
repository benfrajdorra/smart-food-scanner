using System.Globalization;

namespace SmartFoodScanner;

/// <summary>Compare deux produits. Une valeur manquante est signalée, jamais utilisée comme 0.</summary>
public static class ProductComparer
{
    public static List<string> Compare(Product a, Product b)
    {
        var lines = new List<string>
        {
            $"Comparaison : « {a.Name} » (A) vs « {b.Name} » (B)",
            new string('-', 60)
        };

        lines.Add(CompareMetric("Calories", "kcal", a.EnergyKcal, b.EnergyKcal, a, b));
        lines.Add(CompareMetric("Protéines", "g", a.Proteins, b.Proteins, a, b));
        lines.Add(CompareMetric("Sucre", "g", a.Sugars, b.Sugars, a, b));
        lines.Add(CompareMetric("Sel", "g", a.Salt, b.Salt, a, b));

        // Ingrédients de A absents de B (comparaison insensible à la casse/accents)
        if (a.Ingredients.Count == 0 || b.Ingredients.Count == 0)
        {
            lines.Add("Ingrédients : liste vide pour au moins un produit -> comparaison non fiable.");
        }
        else
        {
            var namesB = b.Ingredients.Select(i => FoodKnowledge.Normalize(i.Name)).ToHashSet();
            var onlyInA = a.Ingredients.Where(i => !namesB.Contains(FoodKnowledge.Normalize(i.Name)))
                                       .Select(i => i.Name).ToList();
            lines.Add(onlyInA.Count == 0
                ? "Ingrédients présents dans A mais absents de B : aucun."
                : $"Ingrédients présents dans A mais absents de B : {string.Join(", ", onlyInA)}.");
        }

        return lines;
    }

    private static string CompareMetric(string label, string unit, double? va, double? vb, Product a, Product b)
    {
        if (va is null || vb is null)
        {
            var who = new List<string>();
            if (va is null) who.Add($"« {a.Name} »");
            if (vb is null) who.Add($"« {b.Name} »");
            return $"{label} : donnée manquante pour {string.Join(" et ", who)} -> comparaison impossible (non traitée comme 0).";
        }

        double diff = va.Value - vb.Value;
        string sign = diff > 0 ? "+" : "";
        string fmt(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
        return $"{label} : A = {fmt(va.Value)} {unit} | B = {fmt(vb.Value)} {unit} | différence (A - B) = {sign}{fmt(diff)} {unit}";
    }
}
