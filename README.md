Smart Food Scanner

Smart Food Scanner est une application C# (.NET 8) qui aide à analyser des produits alimentaires à partir de leur code-barres : elle détecte les allergènes, vérifie la compatibilité avec des régimes alimentaires et justifie chacun de ses verdicts. Elle existe en version console et en version Windows Forms.

Fonctionnalités
Ajouter un produit (code-barres unique)
Rechercher un produit par code-barres, nom ou marque
Détecter les allergènes et les traces
Vérifier 5 régimes alimentaires
Signaler les informations manquantes
Comparer deux produits et afficher des statistiques
Vérifier une certification (données fictives à titre de démonstration)
Principes de conception
Fiabilité : toute saisie est contrôlée.
Modularité : architecture en couches.
Explicabilité : chaque verdict est justifié.
Sécurité : une valeur manquante n'est jamais traitée comme 0.
Robustesse : exceptions personnalisées.
Maintenabilité : code commenté et sans répétition.
Technologies
C# et .NET 8
Programmation orientée objet
Collections génériques (List, Dictionary, HashSet)
LINQ
Interface console et Windows Forms (tableau de bord, produits, comparaison, analyse, certifications)
Tests automatiques (classe SelfTests)
Structure du projet
SmartFoodScanner : application console (logique métier, moteur d'analyse, menu)
SmartFoodScanner.Desktop : interface Windows Forms, qui s'appuie sur le projet console
Lancer le projet
bash
dotnet build
dotnet run --project SmartFoodScanner
dotnet run --project SmartFoodScanner.Desktop
Contexte

Mini-projet réalisé en C# dans le cadre d'un cours de programmation orientée objet à l'ISSAT Mateur.
