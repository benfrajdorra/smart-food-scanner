
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartFoodScanner.Desktop;

public partial class Form1 : Form
{
    private readonly ProductManager manager = new();
    private readonly List<UserProfile> profiles = SeedData.CreateProfiles();

    private readonly Color navy = Color.FromArgb(25, 38, 58);
    private readonly Color green = Color.FromArgb(34, 160, 107);
    private readonly Color background = Color.FromArgb(245, 247, 250);

    private Panel sidebar = null!;
    private Panel content = null!;
    private Label pageTitle = null!;
    private DataGridView grid = null!;
    private TextBox searchBox = null!;

    public Form1()
    {
        InitializeComponent();

        Text = "Smart Food Scanner";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1050, 650);
        BackColor = background;
        Font = new Font("Segoe UI", 10);

        foreach (var product in SeedData.CreateProducts())
            manager.AddProduct(product);

        BuildLayout();
        ShowDashboard();
    }

    private void BuildLayout()
    {
        sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 235,
            BackColor = navy
        };
        Controls.Add(sidebar);

        var logo = new Label
        {
            Text = "🥗 SMART FOOD\n     SCANNER",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            Location = new Point(20, 25),
            Size = new Size(205, 75)
        };
        sidebar.Controls.Add(logo);

        AddMenuButton("⌂   Tableau de bord", 135, ShowDashboard);
        AddMenuButton("▣   Produits", 195, ShowProducts);
        AddMenuButton("⚖   Comparaison", 255, ShowComparison);
        AddMenuButton("◉   Analyse alimentaire", 315, ShowAnalysis);
        AddMenuButton("✓   Certifications", 375, ShowCertifications);

        var footer = new Label
        {
            Text = "SMART FOOD SCANNER\nVersion 1.0",
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 9),
            Location = new Point(20, 570),
            Size = new Size(200, 45),
            Anchor = AnchorStyles.Left | AnchorStyles.Bottom
        };
        sidebar.Controls.Add(footer);

        content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = background,
            Padding = new Padding(30)
        };
        Controls.Add(content);
        content.BringToFront();

        pageTitle = new Label
        {
            Text = "Tableau de bord",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = navy,
            Dock = DockStyle.Top,
            Height = 55
        };
        content.Controls.Add(pageTitle);
    }

    private void AddMenuButton(string text, int top, Action action)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(12, top),
            Size = new Size(210, 48),
            FlatStyle = FlatStyle.Flat,
            BackColor = navy,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 65, 90);
        button.Click += (s, e) => action();
        sidebar.Controls.Add(button);
    }

    private void PreparePage(string title)
    {
        content.Controls.Clear();
        pageTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = navy,
            Dock = DockStyle.Top,
            Height = 60
        };
        content.Controls.Add(pageTitle);
    }

    private void ShowDashboard()
    {
        PreparePage("Tableau de bord");

        AddCard("TOTAL PRODUITS", manager.Count.ToString(), 30, 100);
        AddCard("PRODUITS COMPLETS",
            manager.Products.Count(p => p.IsDataComplete).ToString(), 290, 100);
        AddCard("MOYENNE CALORIES",
            manager.GetAverageCalories()?.ToString("0.0") ?? "N/D",
            550, 100);

        var welcome = new Label
        {
            Text = "Bienvenue dans Smart Food Scanner !\n\n" +
                   "Gérez vos produits alimentaires, recherchez leurs informations " +
                   "et comparez leurs valeurs nutritionnelles.",
            Location = new Point(35, 270),
            Size = new Size(750, 120),
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.FromArgb(65, 75, 90)
        };
        content.Controls.Add(welcome);

        var subtitle = new Label
        {
            Text = "PRODUITS ENREGISTRÉS",
            Location = new Point(35, 420),
            Size = new Size(400, 35),
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = navy
        };
        content.Controls.Add(subtitle);

        var recent = CreateGrid();
        recent.Location = new Point(35, 460);
        recent.Size = new Size(850, 220);
        content.Controls.Add(recent);

        foreach (var p in manager.Products)
            AddProductRow(recent, p);
    }

    private void AddCard(string title, string value, int x, int y)
    {
        var card = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(235, 125),
            BackColor = Color.White
        };
        content.Controls.Add(card);

        card.Controls.Add(new Label
        {
            Text = title,
            Location = new Point(18, 18),
            Size = new Size(205, 28),
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        });

        card.Controls.Add(new Label
        {
            Text = value,
            Location = new Point(18, 52),
            Size = new Size(205, 55),
            ForeColor = green,
            Font = new Font("Segoe UI", 25, FontStyle.Bold)
        });
    }

    private DataGridView CreateGrid()
    {
        var table = new DataGridView
        {
            Dock = DockStyle.None,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 9),
            EnableHeadersVisualStyles = false
        };

        table.ColumnHeadersDefaultCellStyle.BackColor = navy;
        table.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        table.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);
        table.ColumnHeadersHeight = 38;
        table.RowTemplate.Height = 32;

        table.Columns.Add("Barcode", "Code-barres");
        table.Columns.Add("Name", "Produit");
        table.Columns.Add("Brand", "Marque");
        table.Columns.Add("Category", "Catégorie");
        table.Columns.Add("Calories", "Calories");
        table.Columns.Add("Sugar", "Sucre (g)");
        table.Columns.Add("Salt", "Sel (g)");

        return table;
    }

    private void AddProductRow(DataGridView table, Product p)
    {
        table.Rows.Add(
            p.Barcode,
            p.Name,
            p.Brand,
            p.Category,
            p.EnergyKcal?.ToString("0.##") ?? "N/D",
            p.Sugars?.ToString("0.##") ?? "N/D",
            p.Salt?.ToString("0.##") ?? "N/D"
        );
    }

    private void ShowProducts()
    {
        PreparePage("Gestion des produits");

        searchBox = new TextBox
        {
            Location = new Point(35, 85),
            Size = new Size(330, 35),
            Font = new Font("Segoe UI", 11),
            PlaceholderText = "Rechercher un produit ou une marque..."
        };
        content.Controls.Add(searchBox);

        var searchButton = CreateActionButton("Rechercher", 380, 82, green);
        searchButton.Click += (s, e) => LoadProducts(searchBox.Text);
        content.Controls.Add(searchButton);

        var allButton = CreateActionButton("Afficher tout", 535, 82, navy);
        allButton.Click += (s, e) => LoadProducts("");
        content.Controls.Add(allButton);

        var addButton = CreateActionButton("+ Ajouter produit", 690, 82, green);
        addButton.Click += (s, e) => AddProductDialog();
        content.Controls.Add(addButton);

        grid = CreateGrid();
        grid.Location = new Point(35, 145);
        grid.Size = new Size(950, 480);
        content.Controls.Add(grid);

        LoadProducts("");
    }

    private void LoadProducts(string term)
    {
        if (grid == null || grid.IsDisposed) return;

        grid.Rows.Clear();

        var products = string.IsNullOrWhiteSpace(term)
            ? manager.Products
            : manager.SearchByNameOrBrand(term);

        foreach (var p in products)
            AddProductRow(grid, p);
    }

    private Button CreateActionButton(string text, int x, int y, Color color)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(140, 38),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private void AddProductDialog()
    {
        using var dialog = new Form
        {
            Text = "Ajouter un produit",
            Size = new Size(480, 570),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = background
        };

        var fields = new (string Label, int Y)[]
        {
            ("Code-barres", 25),
            ("Nom du produit", 85),
            ("Marque", 145),
            ("Catégorie", 205),
            ("Ingrédients (séparés par des virgules)", 265),
            ("Calories (kcal)", 335),
            ("Protéines (g)", 395),
            ("Sucre (g)", 455)
        };

        var inputs = new System.Collections.Generic.List<TextBox>();

        foreach (var field in fields)
        {
            dialog.Controls.Add(new Label
            {
                Text = field.Label,
                Location = new Point(20, field.Y),
                Size = new Size(400, 22),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });

            var input = new TextBox
            {
                Location = new Point(20, field.Y + 25),
                Size = new Size(410, 28),
                Font = new Font("Segoe UI", 10)
            };
            dialog.Controls.Add(input);
            inputs.Add(input);
        }

        var save = new Button
        {
            Text = "Enregistrer le produit",
            Location = new Point(20, 515),
            Size = new Size(410, 38),
            BackColor = green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        save.Click += (s, e) =>
        {
            try
            {
                var ingredients = inputs[4].Text
                    .Split(',', StringSplitOptions.RemoveEmptyEntries |
                                 StringSplitOptions.TrimEntries);

                var product = new Product(
                    manager.NextId(),
                    inputs[0].Text.Trim(),
                    inputs[1].Text.Trim(),
                    inputs[2].Text.Trim(),
                    inputs[3].Text.Trim(),
                    FoodKnowledge.BuildIngredients(ingredients),
                    energyKcal: ParseNumber(inputs[5].Text),
                    proteins: ParseNumber(inputs[6].Text),
                    sugars: ParseNumber(inputs[7].Text),
                    salt: 0
                );

                manager.AddProduct(product);
                MessageBox.Show("Produit ajouté avec succès !",
                    "Smart Food Scanner",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        dialog.Controls.Add(save);

        if (dialog.ShowDialog(this) == DialogResult.OK)
            ShowProducts();
    }

    private double ParseNumber(string value)
    {
        if (!double.TryParse(value, out double result))
            throw new ArgumentException("Veuillez saisir des valeurs numériques valides.");
        return result;
    }

    private void ShowComparison()
    {
        PreparePage("Comparaison nutritionnelle");

        var products = manager.Products.ToList();

        var first = new ComboBox
        {
            Location = new Point(40, 110),
            Size = new Size(300, 35),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        var second = new ComboBox
        {
            Location = new Point(390, 110),
            Size = new Size(300, 35),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        foreach (var p in products)
        {
            first.Items.Add(p.Name);
            second.Items.Add(p.Name);
        }

        if (products.Count > 0) first.SelectedIndex = 0;
        if (products.Count > 1) second.SelectedIndex = 1;

        content.Controls.Add(first);
        content.Controls.Add(second);

        var result = new Label
        {
            Location = new Point(40, 230),
            Size = new Size(800, 300),
            Font = new Font("Segoe UI", 12),
            ForeColor = navy
        };
        content.Controls.Add(result);

        var compare = CreateActionButton("Comparer", 730, 108, green);
        compare.Click += (s, e) =>
        {
            if (first.SelectedIndex < 0 || second.SelectedIndex < 0)
                return;

            var a = products[first.SelectedIndex];
            var b = products[second.SelectedIndex];

            result.Text =
                $"COMPARAISON : {a.Name} / {b.Name}\n\n" +
                $"Calories : {Format(a.EnergyKcal)} / {Format(b.EnergyKcal)} kcal\n\n" +
                $"Protéines : {Format(a.Proteins)} / {Format(b.Proteins)} g\n\n" +
                $"Sucre : {Format(a.Sugars)} / {Format(b.Sugars)} g\n\n" +
                $"Sel : {Format(a.Salt)} / {Format(b.Salt)} g\n\n" +
                "N/D signifie que la donnée n'est pas disponible.";
        };
        content.Controls.Add(compare);
    }

    private string Format(double? value) =>
        value.HasValue ? value.Value.ToString("0.##") : "N/D";

    
private void ShowAnalysis()
{
    PreparePage("Analyse de compatibilité");

    var productLabel = new Label
    {
        Text = "Sélectionner un produit :",
        Location = new Point(40, 100),
        Size = new Size(250, 30),
        Font = new Font("Segoe UI", 11, FontStyle.Bold)
    };

    var productBox = new ComboBox
    {
        Location = new Point(40, 135),
        Size = new Size(350, 35),
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 10)
    };

    foreach (var p in manager.Products)
        productBox.Items.Add(p.Name);

    if (productBox.Items.Count > 0)
        productBox.SelectedIndex = 0;

    var profileLabel = new Label
    {
        Text = "Sélectionner un profil utilisateur :",
        Location = new Point(450, 100),
        Size = new Size(350, 30),
        Font = new Font("Segoe UI", 11, FontStyle.Bold)
    };

    var profileBox = new ComboBox
    {
        Location = new Point(450, 135),
        Size = new Size(350, 35),
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 10)
    };

    foreach (var profile in profiles)
        profileBox.Items.Add(profile.FullName);

    if (profileBox.Items.Count > 0)
        profileBox.SelectedIndex = 0;

    var analyzeButton = CreateActionButton(
        "Analyser le produit", 40, 200, green);

    var statusLabel = new Label
    {
        Location = new Point(40, 270),
        Size = new Size(850, 55),
        Font = new Font("Segoe UI", 18, FontStyle.Bold)
    };

    var detailsLabel = new Label
    {
        Location = new Point(40, 340),
        Size = new Size(950, 300),
        Font = new Font("Segoe UI", 11),
        ForeColor = navy
    };

    analyzeButton.Click += (s, e) =>
    {
        if (productBox.SelectedIndex < 0 ||
            profileBox.SelectedIndex < 0)
        {
            MessageBox.Show("Veuillez sélectionner un produit et un profil.");
            return;
        }

        try
        {
            var product = manager.Products[productBox.SelectedIndex];
            var profile = profiles[profileBox.SelectedIndex];

            var service = new CompatibilityService();
            var result = service.AnalyzeProduct(product, profile);

            statusLabel.Text = result.Status switch
            {
                CompatibilityStatus.Compatible => "✓ COMPATIBLE",
                CompatibilityStatus.Incompatible => "✗ INCOMPATIBLE",
                CompatibilityStatus.NeedsVerification => "? À VÉRIFIER",
                _ => "Résultat inconnu"
            };

            statusLabel.ForeColor = result.Status switch
            {
                CompatibilityStatus.Compatible => green,
                CompatibilityStatus.Incompatible => Color.Firebrick,
                CompatibilityStatus.NeedsVerification => Color.DarkOrange,
                _ => navy
            };

            detailsLabel.Text =
                $"PRODUIT : {product.Name}\n" +
                $"UTILISATEUR : {profile.FullName}\n" +
                $"RÉGIME : {profile.DietType}\n\n" +
                "DÉTAILS DE L'ANALYSE :\n\n" +
                string.Join("\n\n", result.Reasons);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur d'analyse");
        }
    };

    content.Controls.Add(productLabel);
    content.Controls.Add(productBox);
    content.Controls.Add(profileLabel);
    content.Controls.Add(profileBox);
    content.Controls.Add(analyzeButton);
    content.Controls.Add(statusLabel);
    content.Controls.Add(detailsLabel);
}


   
private void ShowCertifications()
{
    PreparePage("Certifications");

    // Récupération des certifications de démonstration
    var certifications = SeedData.CreateCertifications();

    // Description
    var description = new Label
    {
        Text = "Gestion et suivi des certifications alimentaires",
        Location = new Point(40, 85),
        Size = new Size(850, 30),
        Font = new Font("Segoe UI", 12),
        ForeColor = navy
    };
    content.Controls.Add(description);

    // Cartes statistiques
    int verified = certifications.Count(c =>
        c.Status == CertificationStatus.Verified);

    int expired = certifications.Count(c =>
        c.Status == CertificationStatus.Expired);

    AddCertificationCard("TOTAL CERTIFICATIONS",
        certifications.Count.ToString(), 40, 135, navy);

    AddCertificationCard("VÉRIFIÉES",
        verified.ToString(), 330, 135, green);

    AddCertificationCard("EXPIRÉES",
        expired.ToString(), 620, 135, Color.Firebrick);

    // Tableau
    var grid = new DataGridView
    {
        Location = new Point(40, 260),
        Size = new Size(950, 300),
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        ReadOnly = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        Font = new Font("Segoe UI", 10),
        EnableHeadersVisualStyles = false
    };

    grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
    grid.ColumnHeadersDefaultCellStyle.Font =
        new Font("Segoe UI", 10, FontStyle.Bold);
    grid.ColumnHeadersHeight = 42;

    grid.DefaultCellStyle.SelectionBackColor =
        Color.FromArgb(220, 235, 230);
    grid.DefaultCellStyle.SelectionForeColor = navy;
    grid.RowTemplate.Height = 42;

    grid.Columns.Add("Product", "PRODUIT");
    grid.Columns.Add("Type", "TYPE");
    grid.Columns.Add("Issuer", "ORGANISME");
    grid.Columns.Add("Status", "STATUT");
    grid.Columns.Add("Date", "DATE DE VÉRIFICATION");

    var linkColumn = new DataGridViewLinkColumn
    {
        Name = "Evidence",
        HeaderText = "PREUVE",
        LinkColor = green,
        ActiveLinkColor = Color.DarkGreen,
        TrackVisitedState = false
    };
    grid.Columns.Add(linkColumn);

    foreach (var cert in certifications)
    {
        var product = manager.Products.FirstOrDefault(
            p => p.Id == cert.ProductId);

        string productName = product?.Name ?? "Produit inconnu";

        string statusText = cert.Status switch
        {
            CertificationStatus.Verified => "Vérifiée",
            CertificationStatus.Expired => "Expirée",
            CertificationStatus.Pending => "En attente",
            CertificationStatus.Rejected => "Rejetée",
            _ => "Inconnu"
        };

        int rowIndex = grid.Rows.Add(
            productName,
            cert.Type,
            cert.Issuer,
            statusText,
            cert.CheckedAt.ToString("dd/MM/yyyy"),
            string.IsNullOrWhiteSpace(cert.EvidenceUrl)
                ? "Indisponible"
                : "Consulter");

        grid.Rows[rowIndex].Tag = cert.EvidenceUrl;

        grid.Rows[rowIndex].Cells["Status"].Style.ForeColor =
            cert.Status == CertificationStatus.Verified
                ? green
                : cert.Status == CertificationStatus.Expired
                    ? Color.Firebrick
                    : Color.DarkOrange;

        grid.Rows[rowIndex].Cells["Status"].Style.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
    }

    // Ouverture du lien de preuve
    grid.CellContentClick += (sender, e) =>
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 5)
            return;

        string url = grid.Rows[e.RowIndex].Tag?.ToString() ?? "";

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps))
        {
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(url)
                    {
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur d'ouverture",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        else
        {
            MessageBox.Show("Aucun lien de preuve disponible.");
        }
    };

    content.Controls.Add(grid);

    var note = new Label
    {
        Text = "Remarque : les certifications affichées sont des données fictives de démonstration.",
        Location = new Point(40, 575),
        Size = new Size(950, 30),
        Font = new Font("Segoe UI", 9, FontStyle.Italic),
        ForeColor = Color.Gray
    };

    content.Controls.Add(note);
}

private void AddCertificationCard(
    string title, string value, int x, int y, Color accent)
{
    var card = new Panel
    {
        Location = new Point(x, y),
        Size = new Size(260, 100),
        BackColor = Color.White
    };

    var titleLabel = new Label
    {
        Text = title,
        Location = new Point(15, 15),
        Size = new Size(230, 25),
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        ForeColor = Color.Gray
    };

    var valueLabel = new Label
    {
        Text = value,
        Location = new Point(15, 42),
        Size = new Size(230, 45),
        Font = new Font("Segoe UI", 23, FontStyle.Bold),
        ForeColor = accent
    };

    card.Controls.Add(titleLabel);
    card.Controls.Add(valueLabel);
    content.Controls.Add(card);
}

}
