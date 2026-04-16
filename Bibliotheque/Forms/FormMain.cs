using Bibliotheque.Data;
using Bibliotheque.Models;

namespace Bibliotheque.Forms;

public partial class FormMain : Form
{
    private List<Livre> _livresEnCours = new();
    private string      _sortColonne   = "Titre";
    private bool        _sortAsc       = true;

    // ── Constructeur ──────────────────────────────────────────────────────────
    public FormMain()
    {
        InitializeComponent();
        ConfigurerGrille();
        ChargerLivres();
    }

    // ── Configuration DataGridView ────────────────────────────────────────────
    private void ConfigurerGrille()
    {
        dataGridView1.AutoGenerateColumns = false;
        dataGridView1.Columns.Clear();

        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Id",               HeaderText = "ID",         Width = 40,  ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Titre",            HeaderText = "Titre",      Width = 175, ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Auteur",           HeaderText = "Auteur",     Width = 135, ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "ISBN",             HeaderText = "ISBN",       Width = 125, ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "AnneePublication", HeaderText = "Année",      Width = 52,  ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Genre",            HeaderText = "Genre",      Width = 95,  ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Rayon",            HeaderText = "Rayon",      Width = 55,  ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewTextBoxColumn  { DataPropertyName = "Etagere",          HeaderText = "Étagère",    Width = 60,  ReadOnly = true });
        dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Disponible",       HeaderText = "Dispo",      Width = 48,  ReadOnly = true });
    }

    // ── Chargement ────────────────────────────────────────────────────────────
    private void ChargerLivres(List<Livre>? livres = null)
    {
        try
        {
            _livresEnCours = livres ?? DatabaseHelper.GetAllLivres();
            AppliquerFiltreStatut();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur de connexion à la base :\n{ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Filtre statut (Tous / Disponibles / Empruntés) ────────────────────────
    private void AppliquerFiltreStatut()
    {
        var liste = cboStatut.SelectedItem?.ToString() switch
        {
            "Disponibles" => _livresEnCours.Where(l => l.Disponible).ToList(),
            "Empruntés"   => _livresEnCours.Where(l => !l.Disponible).ToList(),
            _             => _livresEnCours
        };

        AppliquerTri(liste);
    }

    // ── Tri ───────────────────────────────────────────────────────────────────
    private void AppliquerTri(List<Livre> liste)
    {
        var triee = _sortColonne switch
        {
            "Titre"            => _sortAsc ? liste.OrderBy(l => l.Titre)            : liste.OrderByDescending(l => l.Titre),
            "Auteur"           => _sortAsc ? liste.OrderBy(l => l.Auteur)           : liste.OrderByDescending(l => l.Auteur),
            "AnneePublication" => _sortAsc ? liste.OrderBy(l => l.AnneePublication) : liste.OrderByDescending(l => l.AnneePublication),
            "Genre"            => _sortAsc ? liste.OrderBy(l => l.Genre)            : liste.OrderByDescending(l => l.Genre),
            _                  => _sortAsc ? liste.OrderBy(l => l.Titre)            : liste.OrderByDescending(l => l.Titre),
        };

        dataGridView1.DataSource = triee.ToList();
        lblStatut.Text = $"{triee.Count()} livre(s) affiché(s)";
        ViderCouverture();
    }

    private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        string col = dataGridView1.Columns[e.ColumnIndex].DataPropertyName;
        if (_sortColonne == col)
            _sortAsc = !_sortAsc;
        else
        {
            _sortColonne = col;
            _sortAsc     = true;
        }
        AppliquerFiltreStatut();
    }

    private void cboStatut_SelectedIndexChanged(object sender, EventArgs e) => AppliquerFiltreStatut();

    // ── Sélection → afficher couverture ───────────────────────────────────────
    private void dataGridView1_SelectionChanged(object sender, EventArgs e)
    {
        if (dataGridView1.CurrentRow?.DataBoundItem is not Livre l) return;
        AfficherCouverture(l.CouverturePath);
        lblCouvertureTitre.Text = l.Titre;
    }

    private void AfficherCouverture(string? path)
    {
        pictureBox1.Image?.Dispose();
        pictureBox1.Image = null;

        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            try { pictureBox1.Image = Image.FromFile(path); }
            catch { ViderCouverture(); }
        }
    }

    private void ViderCouverture()
    {
        pictureBox1.Image?.Dispose();
        pictureBox1.Image       = null;
        lblCouvertureTitre.Text = "";
    }

    // ── Livre sélectionné ─────────────────────────────────────────────────────
    private Livre? LivreSelectionne() =>
        dataGridView1.CurrentRow?.DataBoundItem as Livre;

    // ── Recherche ─────────────────────────────────────────────────────────────
    private void btnRechercher_Click(object sender, EventArgs e) => Rechercher();
    private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) Rechercher();
    }

    private void Rechercher()
    {
        string motCle = txtRecherche.Text.Trim();
        if (motCle == "") { ChargerLivres(); return; }

        string champ = cboTypeRecherche.SelectedItem?.ToString() == "Tous"
            ? "" : cboTypeRecherche.SelectedItem?.ToString() ?? "";

        try   { ChargerLivres(DatabaseHelper.Rechercher(motCle, champ)); }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur recherche :\n{ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnReinitialiser_Click(object sender, EventArgs e)
    {
        txtRecherche.Clear();
        cboTypeRecherche.SelectedIndex = 0;
        cboStatut.SelectedIndex        = 0;
        ChargerLivres();
    }

    // ── CRUD ──────────────────────────────────────────────────────────────────
    private void btnAjouter_Click(object sender, EventArgs e)
    {
        using var form = new FormLivre();
        if (form.ShowDialog() == DialogResult.OK) ChargerLivres();
    }

    private void btnModifier_Click(object sender, EventArgs e)
    {
        var livre = LivreSelectionne();
        if (livre == null) { InfoSelection(); return; }

        using var form = new FormLivre(livre);
        if (form.ShowDialog() == DialogResult.OK) ChargerLivres();
    }

    private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnModifier_Click(sender, EventArgs.Empty);
    }

    private void btnSupprimer_Click(object sender, EventArgs e)
    {
        var livre = LivreSelectionne();
        if (livre == null) { InfoSelection(); return; }

        if (MessageBox.Show(
            $"Supprimer « {livre.Titre} » ?\nCette action est irréversible.",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            try   { DatabaseHelper.SupprimerLivre(livre.Id); ChargerLivres(); }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur suppression :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ── Emprunt / Retour ──────────────────────────────────────────────────────
    private void btnEmprunt_Click(object sender, EventArgs e)
    {
        var livre = LivreSelectionne();
        if (livre == null) { InfoSelection(); return; }

        using var form = new FormEmprunt(livre);
        if (form.ShowDialog() == DialogResult.OK) ChargerLivres();
    }

    // ── Helper ────────────────────────────────────────────────────────────────
    private static void InfoSelection() =>
        MessageBox.Show("Veuillez sélectionner un livre.",
            "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
