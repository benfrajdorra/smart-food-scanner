using System.Globalization;
using System.Text;
using SmartFoodScanner;

// =====================================================================
//  SMART FOOD SCANNER - interface console (Partie 5)
//  Lancer l'application :  dotnet run
//  Lancer les tests     :  dotnet run -- --tests
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

var manager = new ProductManager();
var service = new CompatibilityService();
var certService = new CertificationService();
var profiles = SeedData.CreateProfiles();
var certifications = SeedData.CreateCertifications();

foreach (var p in SeedData.CreateProducts())
    manager.AddProduct(p);

if (args.Contains("--tests"))
{
    SelfTests.RunAll();
    return;
}

bool running = true;
while (running)
{
    ShowMenu();
    Console.Write("Votre choix : ");
    string? choice = Console.ReadLine();
    if (choice is null) break;   // fin de flux (Ctrl+D / Ctrl+Z)

    Console.WriteLine();
    try
    {
        switch (choice.Trim())
        {
            case "1": AddProductFlow(); break;
            case "2": ShowAllProducts(); break;
            case "3": SearchByBarcodeFlow(); break;
            case "4": SearchByNameFlow(); break;
            case "5": AnalyzeFlow(); break;
            case "6": ShowIncompatibleFlow(); break;
            case "7": ShowStatistics(); break;
            case "8": CompareFlow(); break;
            case "9": running = false; Console.WriteLine("Au revoir !"); break;
            case "10": SelfTests.RunAll(); break;
            case "11": CertificationFlow(); break;
            default: Console.WriteLine("⚠ Choix invalide : entrez un numéro de la liste."); break;
        }
    }
    catch (ProductNotFoundException ex)
    {
        Console.WriteLine($"❌ Produit introuvable : {ex.Message}");
    }
    catch (Exception ex)
    {
        // Filet de sécurité : l'application ne doit jamais s'arrêter sur une erreur imprévue
        Console.WriteLine($"❌ Erreur inattendue : {ex.Message}");
    }
}

// ----------------------------------------------------------------------
//  Menu
// ----------------------------------------------------------------------
void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("========== SMART FOOD SCANNER ==========");
    Console.WriteLine(" 1. Ajouter un produit");
    Console.WriteLine(" 2. Afficher tous les produits");
    Console.WriteLine(" 3. Rechercher un produit par code-barres");
    Console.WriteLine(" 4. Rechercher un produit par nom ou marque");
    Console.WriteLine(" 5. Analyser un produit selon un profil alimentaire");
    Console.WriteLine(" 6. Afficher les produits incompatibles");
    Console.WriteLine(" 7. Afficher les statistiques nutritionnelles");
    Console.WriteLine(" 8. Comparer deux produits");
    Console.WriteLine(" 9. Quitter");
    Console.WriteLine("10. (Bonus) Exécuter les tests de la Partie 6");
    Console.WriteLine("11. (Bonus) Vérifier une certification (ex. Halal)");
    Console.WriteLine("=========================================");
}

// ----------------------------------------------------------------------
//  1. Ajout d'un produit (try / catch / finally)
// ----------------------------------------------------------------------
void AddProductFlow()
{
    try
    {
        string barcode = ReadRequired("Code-barres (6 à 14 chiffres) : ");
        string name = ReadRequired("Nom : ");
        Console.Write("Marque : ");
        string brand = Console.ReadLine() ?? "";
        Console.Write("Catégorie : ");
        string category = Console.ReadLine() ?? "";
        Console.Write("Ingrédients (séparés par des virgules) : ");
        var ingredientNames = (Console.ReadLine() ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Console.Write("Traces possibles (séparées par des virgules, vide = aucune) : ");
        var traces = (Console.ReadLine() ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        double? kcal = ReadOptionalNumber("Calories (kcal/100 g)");
        double? proteins = ReadOptionalNumber("Protéines (g/100 g)");
        double? carbs = ReadOptionalNumber("Glucides (g/100 g)");
        double? sugars = ReadOptionalNumber("Sucres (g/100 g)");
        double? fats = ReadOptionalNumber("Lipides (g/100 g)");
        double? salt = ReadOptionalNumber("Sel (g/100 g)");

        var product = new Product(manager.NextId(), barcode, name, brand, category,
                                  FoodKnowledge.BuildIngredients(ingredientNames),
                                  kcal, proteins, carbs, sugars, fats, salt, traces);
        manager.AddProduct(product);

        Console.WriteLine("✔ Produit ajouté :");
        Console.WriteLine("  " + product);
        if (!product.IsDataComplete)
            Console.WriteLine("  ⚠ Données incomplètes : les analyses renverront « À vérifier » tant qu'elles manquent.");
    }
    catch (DuplicateProductException ex)
    {
        Console.WriteLine($"❌ Produit déjà enregistré : {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"❌ Valeur invalide : {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"❌ Donnée incorrecte : {ex.Message}");
    }
    finally
    {
        Console.WriteLine("(Fin de l'opération d'ajout)");
    }
}

// ----------------------------------------------------------------------
//  2. Affichage de tous les produits
// ----------------------------------------------------------------------
void ShowAllProducts()
{
    if (manager.Count == 0) { Console.WriteLine("Aucun produit enregistré."); return; }
    Console.WriteLine($"{manager.Count} produit(s) enregistré(s) :");
    foreach (var p in manager.Products) Console.WriteLine(" • " + p);
}

// ----------------------------------------------------------------------
//  3. Recherche par code-barres
// ----------------------------------------------------------------------
void SearchByBarcodeFlow()
{
    string barcode = ReadRequired("Code-barres : ");
    try
    {
        var p = manager.GetByBarcode(barcode);
        Console.WriteLine("✔ Trouvé : " + p);
    }
    catch (ProductNotFoundException ex)
    {
        Console.WriteLine($"❌ {ex.Message}");
    }
    finally
    {
        Console.WriteLine("(Fin de la recherche)");
    }
}

// ----------------------------------------------------------------------
//  4. Recherche par nom ou marque
// ----------------------------------------------------------------------
void SearchByNameFlow()
{
    string term = ReadRequired("Nom ou marque (insensible à la casse) : ");
    var found = manager.SearchByNameOrBrand(term).ToList();
    if (found.Count == 0) Console.WriteLine("Aucun produit ne correspond.");
    else found.ForEach(p => Console.WriteLine(" • " + p));
}

// ----------------------------------------------------------------------
//  5. Analyse d'un produit
// ----------------------------------------------------------------------
void AnalyzeFlow()
{
    var product = manager.GetByBarcode(ReadRequired("Code-barres du produit à analyser : "));
    var user = ChooseProfile();
    PrintAnalysis(service.AnalyzeProduct(product, user));
}

void PrintAnalysis(AnalysisResult r)
{
    Console.WriteLine($"Produit : {r.Product.Name}  |  Profil : {r.User.FullName} ({r.User.DietType})");
    string icon = r.Status switch
    {
        CompatibilityStatus.Compatible => "✅",
        CompatibilityStatus.Incompatible => "⛔",
        _ => "❓"
    };
    Console.WriteLine($"Statut : {icon} {r.Status}");
    PrintList("Allergènes détectés (profil)", r.DetectedAllergens);
    PrintList("Allergènes présents dans le produit", r.ProductAllergens);
    PrintList("Critères non satisfaits", r.UnmetCriteria);
    PrintList("Informations manquantes", r.MissingInfo);
    Console.WriteLine("Raisons de l'analyse :");
    foreach (var reason in r.Reasons) Console.WriteLine("   " + reason);
}

void PrintList(string title, List<string> items)
{
    Console.WriteLine($"{title} : " + (items.Count == 0 ? "aucun" : ""));
    foreach (var i in items) Console.WriteLine("   - " + i);
}

// ----------------------------------------------------------------------
//  6. Produits incompatibles pour un profil
// ----------------------------------------------------------------------
void ShowIncompatibleFlow()
{
    var user = ChooseProfile();
    var results = manager.Products.Select(p => service.AnalyzeProduct(p, user)).ToList();

    var incompatible = results.Where(r => r.Status == CompatibilityStatus.Incompatible).ToList();
    Console.WriteLine($"Produits incompatibles pour {user.FullName} ({user.DietType}) :");
    if (incompatible.Count == 0) Console.WriteLine("   aucun");
    foreach (var r in incompatible)
        Console.WriteLine($"   ⛔ {r.Product.Name} — " +
            (r.DetectedAllergens.Count > 0 ? $"allergène(s) : {string.Join(", ", r.DetectedAllergens)}" : r.UnmetCriteria.First()));

    int toVerify = results.Count(r => r.Status == CompatibilityStatus.NeedsVerification);
    if (toVerify > 0) Console.WriteLine($"   (+ {toVerify} produit(s) « À vérifier »)");
}

// ----------------------------------------------------------------------
//  7. Statistiques nutritionnelles (LINQ)
// ----------------------------------------------------------------------
void ShowStatistics()
{
    Console.WriteLine($"Nombre total de produits : {manager.Count}");

    var avg = manager.GetAverageCalories();
    Console.WriteLine("Moyenne des calories : " +
        (avg.HasValue ? $"{avg.Value.ToString("0.##", CultureInfo.InvariantCulture)} kcal" : "N/D (aucune donnée)"));

    Console.WriteLine("Les 3 produits les plus sucrés :");
    foreach (var p in manager.GetTopSugarProducts(3))
        Console.WriteLine($"   • {p.Name} : {p.Sugars} g");

    var lowSalt = manager.GetLowestSaltProduct();
    Console.WriteLine("Produit le moins salé : " + (lowSalt is null ? "N/D" : $"{lowSalt.Name} ({lowSalt.Salt} g)"));

    double? threshold = ReadOptionalNumber("Seuil de sucre à dépasser pour la liste des produits sucrés (g)");
    if (threshold.HasValue)
    {
        var above = manager.GetProductsWithSugarAbove(threshold.Value).ToList();
        Console.WriteLine($"Produits dont le sucre dépasse {threshold} g :");
        if (above.Count == 0) Console.WriteLine("   aucun");
        above.ForEach(p => Console.WriteLine($"   • {p.Name} : {p.Sugars} g"));
    }
}

// ----------------------------------------------------------------------
//  8. Comparaison de deux produits
// ----------------------------------------------------------------------
void CompareFlow()
{
    var a = manager.GetByBarcode(ReadRequired("Code-barres du premier produit : "));
    var b = manager.GetByBarcode(ReadRequired("Code-barres du deuxième produit : "));
    ProductComparer.Compare(a, b).ForEach(Console.WriteLine);
}

// ----------------------------------------------------------------------
//  11. Certification
// ----------------------------------------------------------------------
void CertificationFlow()
{
    var product = manager.GetByBarcode(ReadRequired("Code-barres du produit : "));
    Console.Write("Type de certification (défaut : Halal) : ");
    string type = Console.ReadLine() is { } t && !string.IsNullOrWhiteSpace(t) ? t.Trim() : "Halal";
    var res = certService.Check(product, type, certifications);
    Console.WriteLine($"{product.Name} — {type} : {res.Outcome}");
    Console.WriteLine("   " + res.Message);
}

// ----------------------------------------------------------------------
//  Utilitaires de saisie sécurisée
// ----------------------------------------------------------------------
UserProfile ChooseProfile()
{
    Console.WriteLine("Profils disponibles :");
    for (int i = 0; i < profiles.Count; i++)
        Console.WriteLine($"  {i + 1}. {profiles[i]}");

    while (true)
    {
        Console.Write("Numéro du profil : ");
        string? s = Console.ReadLine();
        if (s is null) Environment.Exit(0);
        if (int.TryParse(s, out int n) && n >= 1 && n <= profiles.Count)
            return profiles[n - 1];
        Console.WriteLine($"⚠ Entrez un nombre entre 1 et {profiles.Count}.");
    }
}

string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (s is null) Environment.Exit(0);
        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
        Console.WriteLine("⚠ Ce champ est obligatoire.");
    }
}

// Retourne null si l'utilisateur laisse vide (= information inconnue, PAS zéro)
double? ReadOptionalNumber(string label)
{
    while (true)
    {
        Console.Write($"{label} (vide = inconnu) : ");
        string? s = Console.ReadLine();
        if (s is null) Environment.Exit(0);
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
            return v;   // les valeurs négatives/aberrantes seront rejetées par Product avec un message explicite
        Console.WriteLine("⚠ Nombre invalide, réessayez (ex. 12.5).");
    }
}
