namespace Bibliotheque.Forms;

partial class FormLivre
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tableLayout      = new TableLayoutPanel();
        lblTitre         = new Label();   txtTitre         = new TextBox();
        lblAuteur        = new Label();   txtAuteur        = new TextBox();
        lblISBN          = new Label();   txtISBN          = new TextBox();
        lblAnnee         = new Label();   txtAnnee         = new TextBox();
        lblGenre         = new Label();   txtGenre         = new TextBox();
        lblRayon         = new Label();   txtRayon         = new TextBox();
        lblEtagere       = new Label();   txtEtagere       = new TextBox();
        lblDisponible    = new Label();   chkDisponible    = new CheckBox();
        lblCouverture    = new Label();
        panelCouverture  = new Panel();
        txtCouverture    = new TextBox();
        btnParcourir     = new Button();
        pictureBoxApercu = new PictureBox();
        panelBoutons     = new FlowLayoutPanel();
        btnEnregistrer   = new Button();
        btnAnnuler       = new Button();

        tableLayout.SuspendLayout();
        panelCouverture.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxApercu).BeginInit();
        panelBoutons.SuspendLayout();
        SuspendLayout();

        // ── tableLayout ───────────────────────────────────────────────────────
        tableLayout.ColumnCount = 2;
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,  100));
        tableLayout.RowCount = 11; // 8 champs + couverture + apercu + boutons
        for (int i = 0; i < 9;  i++) tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130)); // apercu
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));  // boutons
        tableLayout.Dock    = DockStyle.Fill;
        tableLayout.Padding = new Padding(12);

        void AddRow(int row, Label lbl, string labelText, Control ctrl)
        {
            lbl.Text      = labelText;
            lbl.TextAlign = ContentAlignment.MiddleRight;
            lbl.Dock      = DockStyle.Fill;
            lbl.Padding   = new Padding(0, 0, 8, 0);
            ctrl.Dock     = DockStyle.Fill;
            if (ctrl is TextBox tb) tb.Margin = new Padding(0, 8, 0, 0);
            tableLayout.Controls.Add(lbl,  0, row);
            tableLayout.Controls.Add(ctrl, 1, row);
        }

        AddRow(0, lblTitre,    "Titre *",   txtTitre);
        AddRow(1, lblAuteur,   "Auteur *",  txtAuteur);
        AddRow(2, lblISBN,     "ISBN",      txtISBN);
        AddRow(3, lblAnnee,    "Année",     txtAnnee);
        AddRow(4, lblGenre,    "Genre",     txtGenre);
        AddRow(5, lblRayon,    "Rayon",     txtRayon);
        AddRow(6, lblEtagere,  "Étagère",   txtEtagere);

        // Disponible
        lblDisponible.Text      = "Disponible";
        lblDisponible.TextAlign = ContentAlignment.MiddleRight;
        lblDisponible.Dock      = DockStyle.Fill;
        lblDisponible.Padding   = new Padding(0, 0, 8, 0);
        chkDisponible.Checked   = true;
        chkDisponible.Dock      = DockStyle.Fill;
        chkDisponible.Text      = "";
        tableLayout.Controls.Add(lblDisponible, 0, 7);
        tableLayout.Controls.Add(chkDisponible, 1, 7);

        // Couverture (label + panel txtBox + btn)
        lblCouverture.Text      = "Couverture";
        lblCouverture.TextAlign = ContentAlignment.MiddleRight;
        lblCouverture.Dock      = DockStyle.Fill;
        lblCouverture.Padding   = new Padding(0, 0, 8, 0);

        panelCouverture.Dock = DockStyle.Fill;
        txtCouverture.Dock   = DockStyle.Fill;
        txtCouverture.ReadOnly = true;
        btnParcourir.Text    = "…";
        btnParcourir.Dock    = DockStyle.Right;
        btnParcourir.Width   = 35;
        btnParcourir.Click  += btnParcourir_Click;
        panelCouverture.Controls.Add(txtCouverture);
        panelCouverture.Controls.Add(btnParcourir);

        tableLayout.Controls.Add(lblCouverture,  0, 8);
        tableLayout.Controls.Add(panelCouverture, 1, 8);

        // Aperçu image
        pictureBoxApercu.Dock        = DockStyle.Fill;
        pictureBoxApercu.SizeMode    = PictureBoxSizeMode.Zoom;
        pictureBoxApercu.BackColor   = Color.FromArgb(230, 230, 235);
        pictureBoxApercu.BorderStyle = BorderStyle.FixedSingle;
        pictureBoxApercu.Margin      = new Padding(0, 4, 0, 4);
        tableLayout.Controls.Add(pictureBoxApercu, 1, 9);

        // Boutons
        panelBoutons.FlowDirection = FlowDirection.RightToLeft;
        panelBoutons.Dock          = DockStyle.Fill;
        panelBoutons.Padding       = new Padding(0, 10, 0, 0);

        btnEnregistrer.Text      = "Enregistrer";
        btnEnregistrer.Size      = new Size(120, 32);
        btnEnregistrer.BackColor = Color.FromArgb(46, 139, 87);
        btnEnregistrer.ForeColor = Color.White;
        btnEnregistrer.FlatStyle = FlatStyle.Flat;
        btnEnregistrer.Click    += btnEnregistrer_Click;

        btnAnnuler.Text      = "Annuler";
        btnAnnuler.Size      = new Size(100, 32);
        btnAnnuler.FlatStyle = FlatStyle.Flat;
        btnAnnuler.Click    += btnAnnuler_Click;

        panelBoutons.Controls.Add(btnEnregistrer);
        panelBoutons.Controls.Add(btnAnnuler);
        tableLayout.Controls.Add(panelBoutons, 0, 10);
        tableLayout.SetColumnSpan(panelBoutons, 2);

        // ── FormLivre ─────────────────────────────────────────────────────────
        Controls.Add(tableLayout);
        Size            = new Size(430, 610);
        MinimumSize     = new Size(410, 590);
        StartPosition   = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        AcceptButton    = btnEnregistrer;
        CancelButton    = btnAnnuler;

        tableLayout.ResumeLayout(false);
        panelCouverture.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBoxApercu).EndInit();
        panelBoutons.ResumeLayout(false);
        ResumeLayout(false);
    }

    private TableLayoutPanel  tableLayout;
    private Label             lblTitre, lblAuteur, lblISBN, lblAnnee;
    private Label             lblGenre, lblRayon,  lblEtagere, lblDisponible, lblCouverture;
    private TextBox           txtTitre, txtAuteur, txtISBN, txtAnnee;
    private TextBox           txtGenre, txtRayon,  txtEtagere, txtCouverture;
    private CheckBox          chkDisponible;
    private Panel             panelCouverture;
    private Button            btnParcourir;
    private PictureBox        pictureBoxApercu;
    private FlowLayoutPanel   panelBoutons;
    private Button            btnEnregistrer;
    private Button            btnAnnuler;
}
