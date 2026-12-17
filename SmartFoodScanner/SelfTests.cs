namespace SmartFoodScanner;

/// <summary>
/// Partie 6 : tests automatiques (sans framework externe, pour rester simple à expliquer).
/// Lancer avec :  dotnet run -- --tests   ou via l'option 10 du menu.
/// </summary>
public static class SelfTests
{
    private static int _passed, _failed;

    public static void RunAll()
    {
        _passed = _failed = 0;
        var manager = new ProductManager();
        foreach (var p in SeedData.CreateProducts()) manager.AddProduct(p);
        var service = new CompatibilityService();
        var certService = new CertificationService();
        var profiles = SeedData.CreateProfiles();
        var sarra = profiles[0];   // Vegan + allergie arachides
        var ahmed = profiles[1];   // LowSugar + allergie lait

        Console.WriteLine("\n===== TESTS (Partie 6) =====\n");

        // 1) Produit sans allergène (et compatible avec le régime)
        var r1 = service.AnalyzeProduct(manager.GetByBarcode("100005"), sarra);
        Check("1. Produit sans allergène (Fruit Juice / Sarra vegan) -> Compatible",
              r1.Status == CompatibilityStatus.Compatible && r1.DetectedAllergens.Count == 0, r1);

        // 2) Produit contenant un allergène déclaré par l'utilisateur
        var r2 = service.AnalyzeProduct(manager.GetByBarcode("100003"), sarra);
        Check("2. Allergène déclaré (Protein Bar / arachides) -> Incompatible + alerte",
              r2.Status == CompatibilityStatus.Incompatible &&
              r2.DetectedAllergens.Any(a => a.Equals("Arachides", StringComparison.OrdinalIgnoreCase)), r2);

        // 3) Produit incompatible avec le régime végétalien (sans allergie en cause)
        var r3 = service.AnalyzeProduct(manager.GetByBarcode("100001"), sarra);
        Check("3. Régime végétalien (Chocolate Dark contient du lait) -> Incompatible, sans allergène",
              r3.Status == CompatibilityStatus.Incompatible && r3.DetectedAllergens.Count == 0 && r3.UnmetCriteria.Count > 0, r3);

        // 4) Produit sans informations nutritionnelles complètes
        var mystery = new Product(99, "999001", "Mystery Cookie", "Inconnue", "Biscuits",
            FoodKnowledge.BuildIngredients(new[] { "Farine", "sucre", "arômes" }));   // aucune valeur nutritionnelle
        var r4 = service.AnalyzeProduct(mystery, ahmed);
        Check("4. Informations nutritionnelles manquantes -> NeedsVerification (jamais 0 par défaut)",
              r4.Status == CompatibilityStatus.NeedsVerification && !mystery.IsDataComplete && r4.MissingInfo.Count > 0, r4);

        // 5) Deux produits avec le même code-barres
        var m2 = new ProductManager();
        m2.AddProduct(SeedData.CreateProducts()[0]);
        bool duplicateRejected = false;
        try { m2.AddProduct(new Product(50, "100001", "Autre produit", "X", "Y", FoodKnowledge.BuildIngredients(new[] { "eau" }))); }
        catch (DuplicateProductException ex) { duplicateRejected = true; Console.WriteLine("   Message : " + ex.Message); }
        Check("5. Code-barres en double -> DuplicateProductException, collection inchangée",
              duplicateRejected && m2.Count == 1);

        // 6) Recherche d'un produit inexistant
        bool notFound = false;
        try { manager.GetByBarcode("999999"); }
        catch (ProductNotFoundException ex) { notFound = true; Console.WriteLine("   Message : " + ex.Message); }
        Check("6. Produit inexistant -> ProductNotFoundException", notFound);

        // --- Tests complémentaires ---
        Console.WriteLine("\n--- Tests complémentaires ---\n");

        // Priorité : allergie > régime respecté
        var vegetarianCeleryAllergic = new UserProfile(10, "Test Priorité", DietType.Vegetarian, new[] { "Céleri" }, 30, 3);
        var r7 = service.AnalyzeProduct(manager.GetByBarcode("100002"), vegetarianCeleryAllergic);
        Check("7. Priorité : soupe végétarienne mais allergie au céleri -> Incompatible",
              r7.Status == CompatibilityStatus.Incompatible && r7.UnmetCriteria.Count == 0 && r7.DetectedAllergens.Count == 1, r7);

        // Traces
        var traced = new Product(98, "999002", "Cookie Traces", "X", "Biscuits",
            FoodKnowledge.BuildIngredients(new[] { "Farine de blé", "sucre" }),
            energyKcal: 400, proteins: 5, sugars: 15, salt: 0.5, traces: new[] { "arachides" });
        var r8 = service.AnalyzeProduct(traced, sarra);
        Check("8. Traces d'un allergène de l'utilisateur -> NeedsVerification",
              r8.Status == CompatibilityStatus.NeedsVerification && r8.TraceWarnings.Count == 1, r8);

        // Régime sans gluten et faible en sucre
        var leila = profiles[2];
        var r9 = service.AnalyzeProduct(manager.GetByBarcode("100004"), leila);
        Check("9. Sans gluten : Vegan Biscuit (farine de blé) -> Incompatible",
              r9.Status == CompatibilityStatus.Incompatible && r9.UnmetCriteria.Any(c => c.Contains("gluten")), r9);
        var r10 = service.AnalyzeProduct(manager.GetByBarcode("100005"), ahmed);
        Check("10. Faible en sucre : Fruit Juice (25 g > 10 g) -> Incompatible",
              r10.Status == CompatibilityStatus.Incompatible, r10);

        // Validations
        bool invalidNutrition = false;
        try { _ = new Product(97, "999003", "Test", "X", "Y", FoodKnowledge.BuildIngredients(new[] { "eau" }), sugars: -5); }
        catch (ArgumentOutOfRangeException ex) { invalidNutrition = true; Console.WriteLine("   Message : " + ex.Message); }
        Check("11. Valeur nutritionnelle négative -> exception explicite", invalidNutrition);

        bool emptyIngredients = false;
        try { manager.AddProduct(new Product(96, "999004", "Sans liste", "X", "Y", null, energyKcal: 10)); }
        catch (ArgumentException ex) { emptyIngredients = true; Console.WriteLine("   Message : " + ex.Message); }
        Check("12. Liste d'ingrédients vide -> ajout refusé avec message explicite", emptyIngredients);

        // Comparaison avec valeur manquante
        var lines = ProductComparer.Compare(mystery, manager.GetByBarcode("100002"));
        Check("13. Comparaison : valeur manquante signalée (pas traitée comme 0)",
              lines.Any(l => l.Contains("manquante")));

        // Certifications
        var certs = SeedData.CreateCertifications();
        var c1 = certService.Check(manager.GetByBarcode("100002"), "Halal", certs);
        Check("14. Certification Halal valide -> VerifiedCertification", c1.Outcome == CertificationOutcome.VerifiedCertification);
        var c2 = certService.Check(manager.GetByBarcode("100001"), "Halal", certs);
        Check("15. Aucune certification, aucun ingrédient suspect -> NeedsVerification (pas 'Halal' !)",
              c2.Outcome == CertificationOutcome.NeedsVerification);
        var gel = new Product(95, "999005", "Bonbon Gélatine", "X", "Confiserie",
            FoodKnowledge.BuildIngredients(new[] { "sucre", "gélatine de porc" }));
        var c3 = certService.Check(gel, "Halal", certs);
        Check("16. Ingrédient suspect (gélatine de porc) -> FlaggedIngredient", c3.Outcome == CertificationOutcome.FlaggedIngredient);

        Console.WriteLine($"\n===== Résultat : {_passed} réussis, {_failed} échoués =====\n");
    }

    private static void Check(string name, bool condition, AnalysisResult? detail = null)
    {
        if (condition) _passed++; else _failed++;
        Console.WriteLine($"{(condition ? "[OK]    " : "[ECHEC] ")}{name}");
        if (detail != null)
            foreach (var reason in detail.Reasons) Console.WriteLine("          - " + reason);
    }
}
