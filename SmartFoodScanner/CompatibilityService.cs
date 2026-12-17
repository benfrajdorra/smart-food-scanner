namespace SmartFoodScanner;

/// <summary>
/// Cœur de l'application : compare un produit à un profil utilisateur.
/// Ordre de priorité de la décision :
///   1) allergène détecté          -> Incompatible (toujours, même si le régime est respecté)
///   2) critère de régime violé    -> Incompatible
///   3) infos manquantes / traces  -> NeedsVerification
///   4) sinon                      -> Compatible
/// </summary>
public class CompatibilityService
{
    public AnalysisResult AnalyzeProduct(Product product, UserProfile user)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(user);

        var result = new AnalysisResult(product, user);

        AnalyzeAllergies(product, user, result);
        AnalyzeDiet(product, user, result);
        CollectMissingData(product, result);

        result.Status = DetermineStatus(result);
        AddConclusion(result);
        return result;
    }

    // ------------------------------------------------------------------
    // 1) Allergies
    // ------------------------------------------------------------------
    private static void AnalyzeAllergies(Product product, UserProfile user, AnalysisResult r)
    {
        // Allergènes déclarés dans le produit (drapeau IsAllergen), à titre informatif
        r.ProductAllergens.AddRange(product.Ingredients.Where(i => i.IsAllergen).Select(i => i.Name));

        foreach (var allergy in user.Allergies)
        {
            var (_, keywords) = FoodKnowledge.ResolveAllergen(allergy);

            // Ingrédients correspondant à l'allergie
            var hits = product.Ingredients
                              .Where(i => FoodKnowledge.MatchesAny(i.Name, keywords))
                              .Select(i => i.Name)
                              .ToList();
            if (hits.Count > 0)
            {
                r.DetectedAllergens.Add(allergy);
                r.Reasons.Add($"🚨 ALERTE PRIORITAIRE : allergène « {allergy} » détecté dans : {string.Join(", ", hits)}.");
            }

            // Mentions de traces ("peut contenir...")
            var traceHits = product.Traces
                                   .Where(t => FoodKnowledge.MatchesAny(t, keywords))
                                   .ToList();
            if (traceHits.Count > 0)
            {
                var msg = $"Traces possibles de « {allergy} » mentionnées ({string.Join(", ", traceHits)}).";
                r.TraceWarnings.Add(msg);
                r.Reasons.Add("⚠ " + msg + " Risque de contamination croisée.");
            }
        }
    }

    // ------------------------------------------------------------------
    // 2) Régimes alimentaires
    // ------------------------------------------------------------------
    private static void AnalyzeDiet(Product product, UserProfile user, AnalysisResult r)
    {
        switch (user.DietType)
        {
            case DietType.Vegan:
                foreach (var i in product.Ingredients.Where(i => i.IsAnimalOrigin))
                    r.UnmetCriteria.Add($"Régime végétalien : « {i.Name} » est d'origine animale.");
                AddUnknownOriginIfAny(product, r);
                break;

            case DietType.Vegetarian:
                foreach (var i in product.Ingredients.Where(i => i.IsAnimalOrigin && FoodKnowledge.IsMeatName(i.Name)))
                    r.UnmetCriteria.Add($"Régime végétarien : « {i.Name} » est de la viande/poisson.");
                AddUnknownOriginIfAny(product, r);
                break;

            case DietType.GlutenFree:
                foreach (var i in product.Ingredients.Where(i => FoodKnowledge.MatchesAny(i.Name, FoodKnowledge.GlutenKeywords)))
                    r.UnmetCriteria.Add($"Régime sans gluten : « {i.Name} » contient du gluten.");
                break;

            case DietType.LowSugar:
                CheckSugar(product, user, r);
                break;

            case DietType.Balanced:
                CheckSugar(product, user, r);
                CheckSalt(product, user, r);
                break;
        }
    }

    private static void CheckSugar(Product product, UserProfile user, AnalysisResult r)
    {
        if (product.Sugars is null)
            AddMissing(r, "Sucres non renseignés : impossible de les comparer à la limite du profil.");
        else if (product.Sugars.Value > user.MaxSugar)
            r.UnmetCriteria.Add($"Sucre trop élevé : {product.Sugars} g > limite du profil {user.MaxSugar} g.");
    }

    private static void CheckSalt(Product product, UserProfile user, AnalysisResult r)
    {
        if (product.Salt is null)
            AddMissing(r, "Sel non renseigné : impossible de le comparer à la limite du profil.");
        else if (product.Salt.Value > user.MaxSalt)
            r.UnmetCriteria.Add($"Sel trop élevé : {product.Salt} g > limite du profil {user.MaxSalt} g.");
    }

    private static void AddUnknownOriginIfAny(Product product, AnalysisResult r)
    {
        foreach (var i in product.Ingredients.Where(i => i.OriginStatus == OriginStatuses.Unknown))
            AddMissing(r, $"Origine de l'ingrédient « {i.Name} » inconnue : impossible de garantir le régime.");
    }

    // ------------------------------------------------------------------
    // 3) Informations insuffisantes : jamais traitées comme des zéros
    // ------------------------------------------------------------------
    private static void CollectMissingData(Product product, AnalysisResult r)
    {
        foreach (var field in product.GetMissingFields())
            AddMissing(r, $"{field} : information manquante (non assimilée à 0).");
    }

    private static void AddMissing(AnalysisResult r, string message)
    {
        if (!r.MissingInfo.Contains(message)) r.MissingInfo.Add(message);
    }

    // ------------------------------------------------------------------
    // 4) Décision finale
    // ------------------------------------------------------------------
    private static CompatibilityStatus DetermineStatus(AnalysisResult r)
    {
        if (r.DetectedAllergens.Count > 0) return CompatibilityStatus.Incompatible;   // priorité obligatoire
        if (r.UnmetCriteria.Count > 0) return CompatibilityStatus.Incompatible;
        if (r.MissingInfo.Count > 0 || r.TraceWarnings.Count > 0) return CompatibilityStatus.NeedsVerification;
        return CompatibilityStatus.Compatible;
    }

    private static void AddConclusion(AnalysisResult r)
    {
        r.Reasons.AddRange(r.UnmetCriteria.Select(c => "✘ " + c));
        r.Reasons.AddRange(r.MissingInfo.Select(m => "? " + m));

        r.Reasons.Add(r.Status switch
        {
            CompatibilityStatus.Incompatible when r.DetectedAllergens.Count > 0 =>
                "Décision : Incompatible — une allergie détectée l'emporte sur tout autre critère.",
            CompatibilityStatus.Incompatible =>
                "Décision : Incompatible — au moins un critère du régime n'est pas respecté.",
            CompatibilityStatus.NeedsVerification =>
                "Décision : À vérifier — conclusion fiable impossible avec les informations disponibles.",
            _ => "Décision : Compatible — aucun allergène, régime respecté, données complètes."
        });
    }
}
