namespace SmartFoodScanner;

/// <summary>
/// Distingue : certification vérifiée / ingrédient signalé / informations à vérifier.
/// IMPORTANT : l'absence d'ingrédient problématique ne prouve PAS qu'un produit est Halal.
/// Seule une certification officielle valide fait foi.
/// </summary>
public class CertificationService
{
    private const int ValidityDays = 365;

    // Ingrédients à signaler selon le type de certification
    private static readonly Dictionary<string, string[]> FlaggedKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Halal"] = new[] { "porc", "alcool", "vin", "rhum", "bière", "biere", "saindoux", "gelatine", "gélatine", "lard", "jambon" }
    };

    public CertificationCheckResult Check(Product product, string certificationType,
                                          IEnumerable<Certification> certifications, DateTime? now = null)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (string.IsNullOrWhiteSpace(certificationType))
            throw new ArgumentException("Le type de certification est obligatoire.", nameof(certificationType));
        var today = now ?? DateTime.Now;

        var cert = certifications
            .Where(c => c.ProductId == product.Id &&
                        c.Type.Equals(certificationType.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.CheckedAt)
            .FirstOrDefault();

        // 1) Preuve officielle valide ?
        if (cert != null && IsValid(cert, today))
            return new CertificationCheckResult(CertificationOutcome.VerifiedCertification,
                $"Certification {cert.Type} vérifiée (émetteur : {cert.Issuer}, preuve : {cert.EvidenceUrl}).");

        // 2) Ingrédient signalé ?
        if (FlaggedKeywords.TryGetValue(certificationType.Trim(), out var keywords))
        {
            var flagged = product.Ingredients
                                 .Where(i => FoodKnowledge.MatchesAny(i.Name, keywords.Select(FoodKnowledge.Normalize)))
                                 .Select(i => i.Name)
                                 .ToList();
            if (flagged.Count > 0)
                return new CertificationCheckResult(CertificationOutcome.FlaggedIngredient,
                    $"Ingrédient(s) signalé(s) pour {certificationType} : {string.Join(", ", flagged)}.");
        }

        // 3) Sinon : à vérifier (jamais "certifié" sur la seule base des ingrédients)
        var why = cert == null ? "aucune certification enregistrée"
                               : $"certification non valide (statut {cert.Status}, ou preuve/émetteur/date insuffisants)";
        return new CertificationCheckResult(CertificationOutcome.NeedsVerification,
            $"À vérifier : {why}. L'analyse des ingrédients ne constitue pas une preuve officielle de certification {certificationType}.");
    }

    private static bool IsValid(Certification c, DateTime now) =>
        c.Status == CertificationStatus.Verified
        && !string.IsNullOrWhiteSpace(c.EvidenceUrl)
        && !string.IsNullOrWhiteSpace(c.Issuer)
        && (now - c.CheckedAt).TotalDays <= ValidityDays;
}
