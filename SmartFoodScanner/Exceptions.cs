namespace SmartFoodScanner;

/// <summary>Levée quand aucun produit ne correspond au code-barres demandé.</summary>
public class ProductNotFoundException : Exception
{
    public string Barcode { get; }

    public ProductNotFoundException(string barcode)
        : base($"Aucun produit enregistré avec le code-barres '{barcode}'.")
    {
        Barcode = barcode;
    }
}

/// <summary>Levée quand on tente d'ajouter un produit dont le code-barres existe déjà.</summary>
public class DuplicateProductException : Exception
{
    public string Barcode { get; }

    public DuplicateProductException(string barcode)
        : base($"Un produit avec le code-barres '{barcode}' est déjà enregistré : ajout refusé.")
    {
        Barcode = barcode;
    }
}
