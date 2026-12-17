namespace SmartFoodScanner;

/// <summary>Profil alimentaire d'un utilisateur (régime, allergies, limites sucre/sel pour 100 g).</summary>
public class UserProfile
{
    private readonly List<string> _allergies = new();
    private double _maxSugar;
    private double _maxSalt;

    public int UserId { get; }
    public string FullName { get; }
    public DietType DietType { get; }
    public IReadOnlyList<string> Allergies => _allergies;

    public double MaxSugar
    {
        get => _maxSugar;
        set
        {
            if (double.IsNaN(value) || value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(MaxSugar), value, "La limite de sucre doit être entre 0 et 100 g.");
            _maxSugar = value;
        }
    }

    public double MaxSalt
    {
        get => _maxSalt;
        set
        {
            if (double.IsNaN(value) || value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(MaxSalt), value, "La limite de sel doit être entre 0 et 100 g.");
            _maxSalt = value;
        }
    }

    public UserProfile(int userId, string fullName, DietType dietType,
                       IEnumerable<string>? allergies, double maxSugar, double maxSalt)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId), userId, "L'identifiant utilisateur doit être strictement positif.");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Le nom complet ne peut pas être vide.", nameof(fullName));
        if (!Enum.IsDefined(typeof(DietType), dietType))
            throw new ArgumentException("Régime alimentaire inconnu.", nameof(dietType));

        UserId = userId;
        FullName = fullName.Trim();
        DietType = dietType;
        MaxSugar = maxSugar;   // passe par le setter => validation
        MaxSalt = maxSalt;

        if (allergies != null)
            foreach (var a in allergies) AddAllergy(a);
    }

    public void AddAllergy(string allergy)
    {
        if (string.IsNullOrWhiteSpace(allergy))
            throw new ArgumentException("Une allergie ne peut pas être vide.", nameof(allergy));
        if (!_allergies.Contains(allergy.Trim(), StringComparer.OrdinalIgnoreCase))
            _allergies.Add(allergy.Trim());
    }

    public override string ToString() =>
        $"#{UserId} {FullName} | régime : {DietType} | allergies : " +
        (_allergies.Count == 0 ? "aucune" : string.Join(", ", _allergies)) +
        $" | sucre max {MaxSugar} g | sel max {MaxSalt} g";
}
