namespace Bibliotheque.Forms;

partial class FormMain
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelTop         = new Panel();
        lblRecherche     = new Label();
        cboTypeRecherche = new ComboBox();
        txtRecherche     = new TextBox();
        btnRechercher    = new Button();
        btnReinitialiser = new Button();
        lblStatut2       = new Label();
        cboStatut        = new ComboBox();
        dataGridView1    = new DataGridView();
        panelRight       = new Panel();
        pictureBox1      = new PictureBox();
        lblCouvertureTitre = new Label();
        panelBottom      = new Panel();
        btnAjouter       = new Button();
        btnModifier      = new Button();
        btnSupprimer     = new Button();
        btnEmprunt       = new Button();
        lblStatut        = new Label();

        panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        panelRight.SuspendLayout();
        panelBottom.SuspendLayout();
        SuspendLayout();

        // ── panelTop ─────────────────────────────────────────────────────────
        panelTop.Controls.AddRange(new Control[]
        {
            lblRecherche, cboTypeRecherche, txtRecherche,
            btnRechercher, btnReinitialiser, lblStatut2, cboStatut
        });
        panelTop.Dock      = DockStyle.Top;
        panelTop.Height    = 65;
        panelTop.BackColor = Color.FromArgb(240, 240, 245);
        panelTop.Padding   = new Padding(10, 0, 10, 0);

        lblRecherche.Text      = "Recherche :";
        lblRecherche.Location  = new Point(10, 22);
        lblRecherche.Size      = new Size(78, 23);
        lblRecherche.TextAlign = ContentAlignment.MiddleLeft;

        cboTypeRecherche.Items.AddRange(new object[] { "Tous", "Titre", "Auteur", "Genre", "ISBN" });
        cboTypeRecherche.SelectedIndex = 0;
        cboTypeRecherche.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTypeRecherche.Location      = new Point(93, 20);
        cboTypeRecherche.Size          = new Size(100, 25);

        txtRecherche.Location  = new Point(203, 20);
        txtRecherche.Size      = new Size(240, 25);
        txtRecherche.KeyDown  += txtRecherche_KeyDown;

        btnRechercher.Text     = "Rechercher";
        btnRechercher.Location = new Point(453, 19);
        btnRechercher.Size     = new Size(95, 27);
        btnRechercher.Click   += btnRechercher_Click;

        btnReinitialiser.Text     = "Réinitialiser";
        btnReinitialiser.Location = new Point(558, 19);
        btnReinitialiser.Size     = new Size(100, 27);
        btnReinitialiser.Click   += btnReinitialiser_Click;

        lblStatut2.Text      = "Statut :";
        lblStatut2.Location  = new Point(670, 22);
        lblStatut2.Size      = new Size(55, 23);
        lblStatut2.TextAlign = ContentAlignment.MiddleLeft;

        cboStatut.Items.AddRange(new object[] { "Tous", "Disponibles", "Empruntés" });
        cboStatut.SelectedIndex             = 0;
        cboStatut.DropDownStyle             = ComboBoxStyle.DropDownList;
        cboStatut.Location                  = new Point(727, 20);
        cboStatut.Size                      = new Size(110, 25);
        cboStatut.SelectedIndexChanged     += cboStatut_SelectedIndexChanged;

        // ── panelRight ────────────────────────────────────────────────────────
        panelRight.Controls.Add(pictureBox1);
        panelRight.Controls.Add(lblCouvertureTitre);
        panelRight.Dock      = DockStyle.Right;
        panelRight.Width     = 170;
        panelRight.BackColor = Color.FromArgb(248, 248, 252);
        panelRight.Padding   = new Padding(8);

        pictureBox1.Location  = new Point(8, 8);
        pictureBox1.Size      = new Size(154, 200);
        pictureBox1.SizeMode  = PictureBoxSizeMode.Zoom;
        pictureBox1.BackColor = Color.FromArgb(230, 230, 235);
        pictureBox1.BorderStyle = BorderStyle.FixedSingle;

        lblCouvertureTitre.Location  = new Point(8, 215);
        lblCouvertureTitre.Size      = new Size(154, 60);
        lblCouvertureTitre.TextAlign = ContentAlignment.TopCenter;
        lblCouvertureTitre.Font      = new Font("Segoe UI", 8.5f);
        lblCouvertureTitre.ForeColor = Color.FromArgb(60, 60, 80);

        // ── dataGridView1 ─────────────────────────────────────────────────────
        dataGridView1.Dock                  = DockStyle.Fill;
        dataGridView1.AllowUserToAddRows    = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.ReadOnly              = true;
        dataGridView1.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.MultiSelect           = false;
        dataGridView1.RowHeadersVisible     = false;
        dataGridView1.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.None;
        dataGridView1.BackgroundColor       = Color.White;
        dataGridView1.BorderStyle           = BorderStyle.None;
        dataGridView1.CellDoubleClick      += dataGridView1_CellDoubleClick;
        dataGridView1.SelectionChanged     += dataGridView1_SelectionChanged;
        dataGridView1.ColumnHeaderMouseClick += dataGridView1_ColumnHeaderMouseClick;

        // ── panelBottom ───────────────────────────────────────────────────────
        panelBottom.Controls.AddRange(new Control[]
        { btnAjouter, btnModifier, btnSupprimer, btnEmprunt, lblStatut });
        panelBottom.Dock      = DockStyle.Bottom;
        panelBottom.Height    = 55;
        panelBottom.BackColor = Color.FromArgb(240, 240, 245);

        btnAjouter.Text      = "+ Ajouter";
        btnAjouter.Location  = new Point(10, 13);
        btnAjouter.Size      = new Size(105, 30);
        btnAjouter.BackColor = Color.FromArgb(46, 139, 87);
        btnAjouter.ForeColor = Color.White;
        btnAjouter.FlatStyle = FlatStyle.Flat;
        btnAjouter.Click    += btnAjouter_Click;

        btnModifier.Text      = "✎ Modifier";
        btnModifier.Location  = new Point(125, 13);
        btnModifier.Size      = new Size(105, 30);
        btnModifier.BackColor = Color.FromArgb(70, 130, 180);
        btnModifier.ForeColor = Color.White;
        btnModifier.FlatStyle = FlatStyle.Flat;
        btnModifier.Click    += btnModifier_Click;

        btnSupprimer.Text      = "✕ Supprimer";
        btnSupprimer.Location  = new Point(240, 13);
        btnSupprimer.Size      = new Size(105, 30);
        btnSupprimer.BackColor = Color.FromArgb(178, 34, 34);
        btnSupprimer.ForeColor = Color.White;
        btnSupprimer.FlatStyle = FlatStyle.Flat;
        btnSupprimer.Click    += btnSupprimer_Click;

        btnEmprunt.Text      = "📖 Emprunter";
        btnEmprunt.Location  = new Point(355, 13);
        btnEmprunt.Size      = new Size(120, 30);
        btnEmprunt.BackColor = Color.FromArgb(140, 90, 180);
        btnEmprunt.ForeColor = Color.White;
        btnEmprunt.FlatStyle = FlatStyle.Flat;
        btnEmprunt.Click    += btnEmprunt_Click;

        lblStatut.Text      = "";
        lblStatut.Location  = new Point(490, 18);
        lblStatut.Size      = new Size(300, 23);
        lblStatut.ForeColor = Color.Gray;

        // ── FormMain ──────────────────────────────────────────────────────────
        Text          = "Gestion de Bibliothèque";
        Size          = new Size(1050, 640);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize   = new Size(900, 520);
        Controls.Add(dataGridView1);
        Controls.Add(panelRight);
        Controls.Add(panelTop);
        Controls.Add(panelBottom);

        panelTop.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        panelRight.ResumeLayout(false);
        panelBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel              panelTop;
    private Label              lblRecherche;
    private ComboBox           cboTypeRecherche;
    private TextBox            txtRecherche;
    private Button             btnRechercher;
    private Button             btnReinitialiser;
    private Label              lblStatut2;
    private ComboBox           cboStatut;
    private DataGridView       dataGridView1;
    private Panel              panelRight;
    private PictureBox         pictureBox1;
    private Label              lblCouvertureTitre;
    private Panel              panelBottom;
    private Button             btnAjouter;
    private Button             btnModifier;
    private Button             btnSupprimer;
    private Button             btnEmprunt;
    private Label              lblStatut;
}
