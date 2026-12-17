namespace SmartFoodScanner;

/// <summary>Données de test imposées par le sujet + profils et certifications d'exemple.</summary>
public static class SeedData
{
    // Marques et catégories : non fournies par le sujet, donc choisies librement pour la démonstration.
    public static List<Product> CreateProducts() => new()
    {
        new Product(1, "100001", "Chocolate Dark", "Délice", "Confiserie",
            FoodKnowledge.BuildIngredients(new[] { "Cacao", "sucre", "lait" }),
            energyKcal: 550, proteins: 7, sugars: 45, salt: 0.2),

        new Product(2, "100002", "Vegetable Soup", "Jardin", "Soupes",
            FoodKnowledge.BuildIngredients(new[] { "Eau", "carotte", "sel", "céleri" }),
            energyKcal: 80, proteins: 3, sugars: 5, salt: 1.8),

        new Product(3, "100003", "Protein Bar", "FitPower", "Snacks",
            FoodKnowledge.BuildIngredients(new[] { "Arachides", "protéines de lait", "sucre" }),
            energyKcal: 420, proteins: 20, sugars: 30, salt: 0.4),

        new Product(4, "100004", "Vegan Biscuit", "GreenBite", "Biscuits",
            FoodKnowledge.BuildIngredients(new[] { "Farine de blé", "huile végétale", "sucre" }),
            energyKcal: 390, proteins: 6, sugars: 18, salt: 0.6),

        new Product(5, "100005", "Fruit Juice", "Verger", "Boissons",
            FoodKnowledge.BuildIngredients(new[] { "Eau", "jus de fruits", "sucre" }),
            energyKcal: 110, proteins: 1, sugars: 25, salt: 0.1),
    };

    public static List<UserProfile> CreateProfiles() => new()
    {
        new UserProfile(1, "Sarra Ben Ali",   DietType.Vegan,       new[] { "Arachides" }, maxSugar: 20, maxSalt: 1.5),
        new UserProfile(2, "Ahmed Trabelsi",  DietType.LowSugar,    new[] { "Lait" },      maxSugar: 10, maxSalt: 1.0),
        new UserProfile(3, "Leila Mansour",   DietType.GlutenFree,  new[] { "Céleri" },    maxSugar: 25, maxSalt: 2.0),
        new UserProfile(4, "Karim Gharbi",    DietType.Vegetarian,  null,                  maxSugar: 30, maxSalt: 2.0),
    };

    public static List<Certification> CreateCertifications() => new()
    {
        // Exemple de certification Halal vérifiée pour Vegetable Soup (données fictives de démonstration)
        new Certification(1, 2, "Halal", "Organisme de démonstration", CertificationStatus.Verified,
                          "https://example.org/certificats/halal-100002", DateTime.Today.AddDays(-30)),
        // Exemple de certification expirée pour Fruit Juice
        new Certification(2, 5, "Halal", "Organisme de démonstration", CertificationStatus.Expired,
                          "https://example.org/certificats/halal-100005", DateTime.Today.AddDays(-500)),
    };
}
