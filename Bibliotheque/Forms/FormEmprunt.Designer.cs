namespace Bibliotheque.Forms;

partial class FormEmprunt
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitre         = new Label();
        panelEmprunt     = new Panel();
        lblNomEmprunteur = new Label();
        txtEmprunteur    = new TextBox();
        lblDateRetour    = new Label();
        dateRetourPrevue = new DateTimePicker();
        panelRetour      = new Panel();
        lblEmprunteur    = new Label();
        lblDateEmprunt   = new Label();
        lblDatePrevue    = new Label();
        lblRetard        = new Label();
        panelBoutons     = new FlowLayoutPanel();
        btnAction        = new Button();
        btnAnnuler       = new Button();

        panelEmprunt.SuspendLayout();
        panelRetour.SuspendLayout();
        panelBoutons.SuspendLayout();
        SuspendLayout();

        // ── lblTitre ──────────────────────────────────────────────────────────
        lblTitre.Location  = new Point(15, 15);
        lblTitre.Size      = new Size(355, 30);
        lblTitre.Font      = new Font("Segoe UI", 11f, FontStyle.Bold);
        lblTitre.TextAlign = ContentAlignment.MiddleCenter;

        // ── panelEmprunt (visible en mode emprunt) ────────────────────────────
        panelEmprunt.Location = new Point(15, 55);
        panelEmprunt.Size     = new Size(355, 90);
        panelEmprunt.Controls.AddRange(new Control[]
        { lblNomEmprunteur, txtEmprunteur, lblDateRetour, dateRetourPrevue });

        lblNomEmprunteur.Text      = "Emprunteur :";
        lblNomEmprunteur.Location  = new Point(0, 5);
        lblNomEmprunteur.Size      = new Size(100, 23);
        lblNomEmprunteur.TextAlign = ContentAlignment.MiddleRight;

        txtEmprunteur.Location = new Point(110, 5);
        txtEmprunteur.Size     = new Size(240, 25);

        lblDateRetour.Text      = "Retour prévu :";
        lblDateRetour.Location  = new Point(0, 40);
        lblDateRetour.Size      = new Size(100, 23);
        lblDateRetour.TextAlign = ContentAlignment.MiddleRight;

        dateRetourPrevue.Location = new Point(110, 40);
        dateRetourPrevue.Size     = new Size(200, 25);
        dateRetourPrevue.Format   = DateTimePickerFormat.Short;

        // ── panelRetour (visible en mode retour) ──────────────────────────────
        panelRetour.Location = new Point(15, 55);
        panelRetour.Size     = new Size(355, 120);
        panelRetour.Controls.AddRange(new Control[]
        { lblEmprunteur, lblDateEmprunt, lblDatePrevue, lblRetard });

        lblEmprunteur.Location  = new Point(10, 5);
        lblEmprunteur.Size      = new Size(330, 25);
        lblEmprunteur.Font      = new Font("Segoe UI", 9.5f);

        lblDateEmprunt.Location  = new Point(10, 33);
        lblDateEmprunt.Size      = new Size(330, 23);

        lblDatePrevue.Location  = new Point(10, 58);
        lblDatePrevue.Size      = new Size(330, 23);

        lblRetard.Location  = new Point(10, 85);
        lblRetard.Size      = new Size(330, 23);
        lblRetard.ForeColor = Color.Firebrick;
        lblRetard.Font      = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblRetard.Visible   = false;

        // ── panelBoutons ──────────────────────────────────────────────────────
        panelBoutons.Location      = new Point(15, 195);
        panelBoutons.Size          = new Size(355, 45);
        panelBoutons.FlowDirection = FlowDirection.RightToLeft;

        btnAction.Size      = new Size(150, 33);
        btnAction.ForeColor = Color.White;
        btnAction.FlatStyle = FlatStyle.Flat;
        btnAction.Click    += btnAction_Click;

        btnAnnuler.Text      = "Annuler";
        btnAnnuler.Size      = new Size(100, 33);
        btnAnnuler.FlatStyle = FlatStyle.Flat;
        btnAnnuler.Click    += btnAnnuler_Click;

        panelBoutons.Controls.Add(btnAction);
        panelBoutons.Controls.Add(btnAnnuler);

        // ── FormEmprunt ───────────────────────────────────────────────────────
        Controls.AddRange(new Control[] { lblTitre, panelEmprunt, panelRetour, panelBoutons });
        Size            = new Size(400, 285);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition   = FormStartPosition.CenterParent;
        MaximizeBox     = false;
        MinimizeBox     = false;
        CancelButton    = btnAnnuler;

        panelEmprunt.ResumeLayout(false);
        panelRetour.ResumeLayout(false);
        panelBoutons.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Label            lblTitre;
    private Panel            panelEmprunt;
    private Label            lblNomEmprunteur;
    private TextBox          txtEmprunteur;
    private Label            lblDateRetour;
    private DateTimePicker   dateRetourPrevue;
    private Panel            panelRetour;
    private Label            lblEmprunteur;
    private Label            lblDateEmprunt;
    private Label            lblDatePrevue;
    private Label            lblRetard;
    private FlowLayoutPanel  panelBoutons;
    private Button           btnAction;
    private Button           btnAnnuler;
}
