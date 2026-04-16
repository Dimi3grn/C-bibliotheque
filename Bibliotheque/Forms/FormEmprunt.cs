using Bibliotheque.Data;
using Bibliotheque.Models;

namespace Bibliotheque.Forms;

public partial class FormEmprunt : Form
{
    private readonly Livre    _livre;
    private readonly Emprunt? _empruntActif;

    public FormEmprunt(Livre livre)
    {
        InitializeComponent();
        _livre        = livre;
        _empruntActif = DatabaseHelper.GetEmpruntActif(livre.Id);

        lblTitre.Text = $"« {livre.Titre} »";

        if (_empruntActif == null)
            ModeEmprunt();
        else
            ModeRetour();
    }

    // ── Mode : emprunter ──────────────────────────────────────────────────────
    private void ModeEmprunt()
    {
        Text                      = "Emprunter un livre";
        panelEmprunt.Visible      = true;
        panelRetour.Visible       = false;
        dateRetourPrevue.Value    = DateTime.Today.AddDays(14);
        btnAction.Text            = "Emprunter";
        btnAction.BackColor       = Color.FromArgb(140, 90, 180);
    }

    // ── Mode : retourner ──────────────────────────────────────────────────────
    private void ModeRetour()
    {
        Text               = "Retourner un livre";
        panelEmprunt.Visible = false;
        panelRetour.Visible  = true;

        lblEmprunteur.Text  = $"Emprunté par : {_empruntActif!.NomEmprunteur}";
        lblDateEmprunt.Text = $"Le : {_empruntActif.DateEmprunt:dd/MM/yyyy}";
        lblDatePrevue.Text  = $"Retour prévu : {_empruntActif.DateRetourPrevue:dd/MM/yyyy}";

        bool enRetard = DateTime.Today > _empruntActif.DateRetourPrevue;
        lblRetard.Visible  = enRetard;
        lblRetard.Text     = enRetard
            ? $"⚠ En retard de {(DateTime.Today - _empruntActif.DateRetourPrevue).Days} jour(s) !"
            : "";

        btnAction.Text      = "Confirmer le retour";
        btnAction.BackColor = Color.FromArgb(46, 139, 87);
    }

    // ── Action principale ─────────────────────────────────────────────────────
    private void btnAction_Click(object sender, EventArgs e)
    {
        try
        {
            if (_empruntActif == null)
            {
                // Emprunt
                if (string.IsNullOrWhiteSpace(txtEmprunteur.Text))
                {
                    MessageBox.Show("Le nom de l'emprunteur est obligatoire.",
                        "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmprunteur.Focus();
                    return;
                }
                DatabaseHelper.EmprunterLivre(
                    _livre.Id,
                    txtEmprunteur.Text.Trim(),
                    dateRetourPrevue.Value);
                MessageBox.Show($"Livre emprunté jusqu'au {dateRetourPrevue.Value:dd/MM/yyyy}.",
                    "Emprunt enregistré", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Retour
                DatabaseHelper.RetournerLivre(_empruntActif.Id, _livre.Id);
                MessageBox.Show("Retour enregistré. Merci !",
                    "Retour confirmé", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAnnuler_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
