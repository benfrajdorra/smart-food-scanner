namespace SmartFoodScanner;

/// <summary>Certification officielle liée à un produit (ex. Halal, Bio...).</summary>
public class Certification
{
    public int CertificationId { get; }
    public int ProductId { get; }
    public string Type { get; }
    public string Issuer { get; }
    public CertificationStatus Status { get; }
    public string EvidenceUrl { get; }
    public DateTime CheckedAt { get; }

    public Certification(int certificationId, int productId, string type, string issuer,
                         CertificationStatus status, string evidenceUrl, DateTime checkedAt)
    {
        if (certificationId <= 0) throw new ArgumentOutOfRangeException(nameof(certificationId), "Identifiant de certification invalide.");
        if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId), "Identifiant de produit invalide.");
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Le type de certification est obligatoire.", nameof(type));

        CertificationId = certificationId;
        ProductId = productId;
        Type = type.Trim();
        Issuer = issuer?.Trim() ?? "";
        Status = status;
        EvidenceUrl = evidenceUrl?.Trim() ?? "";
        CheckedAt = checkedAt;
    }

    public override string ToString() =>
        $"Certification {Type} (produit #{ProductId}) - émetteur : {(Issuer == "" ? "inconnu" : Issuer)} - " +
        $"statut : {Status} - vérifiée le {CheckedAt:yyyy-MM-dd}";
}

/// <summary>Résultat de l'évaluation d'une certification.</summary>
public record CertificationCheckResult(CertificationOutcome Outcome, string Message);
