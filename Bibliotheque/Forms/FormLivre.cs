using Bibliotheque.Data;
using Bibliotheque.Models;

namespace Bibliotheque.Forms;

public partial class FormLivre : Form
{
    private readonly Livre _livre;
    private readonly bool  _modeEdition;

    public FormLivre()
    {
        InitializeComponent();
        _livre       = new Livre();
        _modeEdition = false;
        Text         = "Ajouter un livre";
    }

    public FormLivre(Livre livre)
    {
        InitializeComponent();
        _livre       = livre;
        _modeEdition = true;
        Text         = "Modifier un livre";
        RemplirFormulaire();
    }

    private void RemplirFormulaire()
    {
        txtTitre.Text         = _livre.Titre;
        txtAuteur.Text        = _livre.Auteur;
        txtISBN.Text          = _livre.ISBN;
        txtAnnee.Text         = _livre.AnneePublication > 0 ? _livre.AnneePublication.ToString() : "";
        txtGenre.Text         = _livre.Genre;
        txtRayon.Text         = _livre.Rayon;
        txtEtagere.Text       = _livre.Etagere;
        chkDisponible.Checked = _livre.Disponible;
        txtCouverture.Text    = _livre.CouverturePath;
        AfficherApercu(_livre.CouverturePath);
    }

    // ── Parcourir image ───────────────────────────────────────────────────────
    private void btnParcourir_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Choisir une couverture",
            Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tous les fichiers|*.*"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            txtCouverture.Text = dlg.FileName;
            AfficherApercu(dlg.FileName);
        }
    }

    private void AfficherApercu(string? path)
    {
        pictureBoxApercu.Image?.Dispose();
        pictureBoxApercu.Image = null;

        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            try { pictureBoxApercu.Image = Image.FromFile(path); }
            catch { /* image invalide, on ignore */ }
        }
    }

    // ── Validation ────────────────────────────────────────────────────────────
    private bool Valider()
    {
        if (string.IsNullOrWhiteSpace(txtTitre.Text))
        {
            MessageBox.Show("Le titre est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTitre.Focus(); return false;
        }
        if (string.IsNullOrWhiteSpace(txtAuteur.Text))
        {
            MessageBox.Show("L'auteur est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtAuteur.Focus(); return false;
        }
        if (!string.IsNullOrWhiteSpace(txtAnnee.Text) &&
            (!int.TryParse(txtAnnee.Text, out int a) || a < 1 || a > DateTime.Now.Year))
        {
            MessageBox.Show($"L'année doit être un entier entre 1 et {DateTime.Now.Year}.",
                "Valeur invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtAnnee.Focus(); return false;
        }
        return true;
    }

    // ── Enregistrement ────────────────────────────────────────────────────────
    private void btnEnregistrer_Click(object sender, EventArgs e)
    {
        if (!Valider()) return;

        _livre.Titre            = txtTitre.Text.Trim();
        _livre.Auteur           = txtAuteur.Text.Trim();
        _livre.ISBN             = txtISBN.Text.Trim();
        _livre.AnneePublication = string.IsNullOrWhiteSpace(txtAnnee.Text) ? 0 : int.Parse(txtAnnee.Text);
        _livre.Genre            = txtGenre.Text.Trim();
        _livre.Rayon            = txtRayon.Text.Trim();
        _livre.Etagere          = txtEtagere.Text.Trim();
        _livre.Disponible       = chkDisponible.Checked;
        _livre.CouverturePath   = txtCouverture.Text.Trim();

        try
        {
            if (_modeEdition) DatabaseHelper.ModifierLivre(_livre);
            else              DatabaseHelper.AjouterLivre(_livre);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'enregistrement :\n{ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAnnuler_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
