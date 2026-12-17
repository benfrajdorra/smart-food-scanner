namespace SmartFoodScanner;

/// <summary>Un ingrédient d'un produit alimentaire.</summary>
public class Ingredient
{
    public int Id { get; }
    public string Name { get; }
    public bool IsAllergen { get; }
    public bool IsAnimalOrigin { get; }
    public string OriginStatus { get; }   // Animal / NonAnimal / Unknown

    public Ingredient(int id, string name, bool isAllergen, bool isAnimalOrigin, string originStatus)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), id, "L'identifiant d'un ingrédient doit être strictement positif.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom de l'ingrédient ne peut pas être vide.", nameof(name));

        Id = id;
        Name = name.Trim();
        IsAllergen = isAllergen;
        IsAnimalOrigin = isAnimalOrigin;
        OriginStatus = string.IsNullOrWhiteSpace(originStatus) ? OriginStatuses.Unknown : originStatus.Trim();
    }

    public override string ToString() =>
        $"{Name} (allergène : {(IsAllergen ? "oui" : "non")}, origine animale : {(IsAnimalOrigin ? "oui" : "non")}, origine : {OriginStatus})";
}
