namespace FlyingToaster;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        // ── Toaster-Gruppe (links) ────────────────────────────────────────────
        grpToaster         = new GroupBox();
        lblFarbeToaster    = new Label();
        txtFarbeToaster    = new TextBox();
        lblSchaechteToaster= new Label();
        txtSchaechteToaster= new TextBox();
        btnErstellenToaster= new Button();
        btnFarbeToaster    = new Button();

        lblAnzahlToaster   = new Label();
        txtAnzahlToaster   = new TextBox();
        btnReintunToaster  = new Button();

        lblZeitToaster     = new Label();
        txtZeitToaster     = new TextBox();
        btnZeitToaster     = new Button();

        btnToastenToaster  = new Button();
        btnAuswerfenToaster= new Button();
        btnInfoToaster     = new Button();

        // ── SuperToaster-Gruppe (rechts) ─────────────────────────────────────
        grpSuper           = new GroupBox();
        lblFarbeSuper      = new Label();
        txtFarbeSuper      = new TextBox();
        lblSchaechteSuper  = new Label();
        txtSchaechteSuper  = new TextBox();
        btnErstellenSuper  = new Button();
        btnFarbeSuper      = new Button();

        lblAnzahlSuper     = new Label();
        txtAnzahlSuper     = new TextBox();
        btnReintunSuper    = new Button();

        lblZeitSuper       = new Label();
        txtZeitSuper       = new TextBox();
        btnZeitSuper       = new Button();

        lblTempSuper       = new Label();
        txtTempSuper       = new TextBox();
        btnTempSuper       = new Button();

        btnToastenSuper    = new Button();
        btnAuswerfenSuper  = new Button();
        btnInfoSuper       = new Button();

        // ── Log ──────────────────────────────────────────────────────────────
        grpLog             = new GroupBox();
        lstLog             = new ListBox();

        // ── Visual panels ────────────────────────────────────────────────────
        grpVisualToaster   = new GroupBox();
        grpVisualSuper     = new GroupBox();
        visToaster         = new ToasterVisualControl();
        visSuper           = new ToasterVisualControl();

        grpToaster.SuspendLayout();
        grpSuper.SuspendLayout();
        grpVisualToaster.SuspendLayout();
        grpVisualSuper.SuspendLayout();
        grpLog.SuspendLayout();
        SuspendLayout();

        // ─────────────────────────────────────────────────────────────────────
        // grpToaster
        // ─────────────────────────────────────────────────────────────────────
        grpToaster.Text     = "Toaster";
        grpToaster.Font     = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpToaster.Location = new Point(10, 10);
        grpToaster.Size     = new Size(370, 310);

        SetLabel(lblFarbeToaster,    "Farbe:",       10,  28);
        SetText (txtFarbeToaster,    "Silber",       90,  25, 100);
        SetBtn  (btnFarbeToaster,    "🎨 Farbe",    195,  24,  82);
        btnFarbeToaster.BackColor           = Color.Silver;
        btnFarbeToaster.ForeColor           = Color.Black;
        btnFarbeToaster.UseVisualStyleBackColor = false;
        btnFarbeToaster.Click += btnFarbeToaster_Click;
        SetLabel(lblSchaechteToaster,"Schaechte:",  10,  58);
        SetText (txtSchaechteToaster,"2",            90,  55, 60);
        SetBtn  (btnErstellenToaster,"Erstellen",   160, 53, 100);
        btnErstellenToaster.Click += btnErstellenToaster_Click;

        SetLabel(lblAnzahlToaster,   "Toasts:",      10,  95);
        SetText (txtAnzahlToaster,   "1",            90,  92, 60);
        SetBtn  (btnReintunToaster,  "Reintun",     160,  90, 100);
        btnReintunToaster.Click += btnReintunToaster_Click;

        SetLabel(lblZeitToaster,     "Zeit (s):",    10, 130);
        SetText (txtZeitToaster,     "20",           90, 127, 60);
        SetBtn  (btnZeitToaster,     "Einstellen",  160, 125, 100);
        btnZeitToaster.Click += btnZeitToaster_Click;

        SetBtn(btnToastenToaster,   "Toasten",       10, 165, 110);
        btnToastenToaster.Click += btnToastenToaster_Click;
        SetBtn(btnAuswerfenToaster, "Auswerfen",    130, 165, 110);
        btnAuswerfenToaster.Click += btnAuswerfenToaster_Click;
        SetBtn(btnInfoToaster,      "Info",         250, 165, 100);
        btnInfoToaster.Click += btnInfoToaster_Click;

        grpToaster.Controls.AddRange(new Control[] {
            lblFarbeToaster, txtFarbeToaster, btnFarbeToaster,
            lblSchaechteToaster, txtSchaechteToaster, btnErstellenToaster,
            lblAnzahlToaster, txtAnzahlToaster, btnReintunToaster,
            lblZeitToaster, txtZeitToaster, btnZeitToaster,
            btnToastenToaster, btnAuswerfenToaster, btnInfoToaster
        });

        // ─────────────────────────────────────────────────────────────────────
        // grpSuper
        // ─────────────────────────────────────────────────────────────────────
        grpSuper.Text     = "SuperToaster";
        grpSuper.Font     = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpSuper.Location = new Point(395, 10);
        grpSuper.Size     = new Size(400, 310);

        SetLabel(lblFarbeSuper,    "Farbe:",       10,  28);
        SetText (txtFarbeSuper,    "Schwarz",      100,  25, 100);
        SetBtn  (btnFarbeSuper,    "🎨 Farbe",    205,  24,  82);
        btnFarbeSuper.BackColor           = Color.Black;
        btnFarbeSuper.ForeColor           = Color.White;
        btnFarbeSuper.UseVisualStyleBackColor = false;
        btnFarbeSuper.Click += btnFarbeSuper_Click;
        SetLabel(lblSchaechteSuper,"Schaechte:",  10,  58);
        SetText (txtSchaechteSuper,"4",            100,  55, 60);
        SetBtn  (btnErstellenSuper,"Erstellen",   170,  53, 110);
        btnErstellenSuper.Click += btnErstellenSuper_Click;

        SetLabel(lblAnzahlSuper,   "Toasts:",      10,  95);
        SetText (txtAnzahlSuper,   "1",            100,  92, 60);
        SetBtn  (btnReintunSuper,  "Reintun",     170,  90, 110);
        btnReintunSuper.Click += btnReintunSuper_Click;

        SetLabel(lblZeitSuper,     "Zeit (s):",    10, 130);
        SetText (txtZeitSuper,     "20",           100, 127, 60);
        SetBtn  (btnZeitSuper,     "Einstellen",  170, 125, 110);
        btnZeitSuper.Click += btnZeitSuper_Click;

        SetLabel(lblTempSuper,     "Temp (°C):",   10, 165);
        SetText (txtTempSuper,     "200",          100, 162, 60);
        SetBtn  (btnTempSuper,     "Setzen",       170, 160, 110);
        btnTempSuper.Click += btnTempSuper_Click;

        SetBtn(btnToastenSuper,   "Toasten",        10, 200, 110);
        btnToastenSuper.Click += btnToastenSuper_Click;
        SetBtn(btnAuswerfenSuper, "Auswerfen",     130, 200, 110);
        btnAuswerfenSuper.Click += btnAuswerfenSuper_Click;
        SetBtn(btnInfoSuper,      "Info",           250, 200, 100);
        btnInfoSuper.Click += btnInfoSuper_Click;

        grpSuper.Controls.AddRange(new Control[] {
            lblFarbeSuper, txtFarbeSuper, btnFarbeSuper,
            lblSchaechteSuper, txtSchaechteSuper, btnErstellenSuper,
            lblAnzahlSuper, txtAnzahlSuper, btnReintunSuper,
            lblZeitSuper, txtZeitSuper, btnZeitSuper,
            lblTempSuper, txtTempSuper, btnTempSuper,
            btnToastenSuper, btnAuswerfenSuper, btnInfoSuper
        });

        // ─────────────────────────────────────────────────────────────────────
        // grpVisualToaster
        // ─────────────────────────────────────────────────────────────────────
        grpVisualToaster.Text     = "Toaster – Ansicht";
        grpVisualToaster.Font     = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpVisualToaster.Location = new Point(10, 328);
        grpVisualToaster.Size     = new Size(370, 205);

        visToaster.Location = new Point(6, 18);
        visToaster.Size     = new Size(358, 181);
        grpVisualToaster.Controls.Add(visToaster);

        // ─────────────────────────────────────────────────────────────────────
        // grpVisualSuper
        // ─────────────────────────────────────────────────────────────────────
        grpVisualSuper.Text     = "SuperToaster – Ansicht";
        grpVisualSuper.Font     = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpVisualSuper.Location = new Point(395, 328);
        grpVisualSuper.Size     = new Size(400, 205);

        visSuper.Location = new Point(6, 18);
        visSuper.Size     = new Size(388, 181);
        grpVisualSuper.Controls.Add(visSuper);

        // ─────────────────────────────────────────────────────────────────────
        // grpLog
        // ─────────────────────────────────────────────────────────────────────
        grpLog.Text     = "Ausgabe";
        grpLog.Font     = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpLog.Location = new Point(10, 542);
        grpLog.Size     = new Size(785, 200);

        lstLog.Location            = new Point(8, 20);
        lstLog.Size                = new Size(769, 172);
        lstLog.Font                = new Font("Consolas", 9f);
        lstLog.HorizontalScrollbar = true;
        grpLog.Controls.Add(lstLog);

        // ─────────────────────────────────────────────────────────────────────
        // Form
        // ─────────────────────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7f, 15f);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(810, 756);
        Text                = "Flying Toaster – OOP Demo";
        Font                = new Font("Segoe UI", 9f);
        Controls.AddRange(new Control[] { grpToaster, grpSuper, grpVisualToaster, grpVisualSuper, grpLog });

        grpToaster.ResumeLayout(false);
        grpSuper.ResumeLayout(false);
        grpVisualToaster.ResumeLayout(false);
        grpVisualSuper.ResumeLayout(false);
        grpLog.ResumeLayout(false);
        ResumeLayout(false);
    }

    // ── Layout-Hilfsmethoden ─────────────────────────────────────────────────
    private static void SetLabel(Label lbl, string text, int x, int y)
    {
        lbl.Text      = text;
        lbl.Location  = new Point(x, y);
        lbl.AutoSize  = true;
        lbl.Font      = new Font("Segoe UI", 9f);
    }

    private static void SetText(TextBox txt, string def, int x, int y, int w)
    {
        txt.Text     = def;
        txt.Location = new Point(x, y);
        txt.Size     = new Size(w, 23);
    }

    private static void SetBtn(Button btn, string text, int x, int y, int w)
    {
        btn.Text     = text;
        btn.Location = new Point(x, y);
        btn.Size     = new Size(w, 27);
        btn.Font     = new Font("Segoe UI", 9f);
    }
    #endregion

    // ── Felder ───────────────────────────────────────────────────────────────
    private GroupBox grpToaster, grpSuper, grpLog, grpVisualToaster, grpVisualSuper;
    private ToasterVisualControl visToaster, visSuper;
    private Label    lblFarbeToaster, lblSchaechteToaster, lblAnzahlToaster, lblZeitToaster;
    private TextBox  txtFarbeToaster, txtSchaechteToaster, txtAnzahlToaster, txtZeitToaster;
    private Button   btnErstellenToaster, btnReintunToaster, btnToastenToaster,
                     btnAuswerfenToaster, btnZeitToaster, btnInfoToaster, btnFarbeToaster;

    private Label    lblFarbeSuper, lblSchaechteSuper, lblAnzahlSuper,
                     lblZeitSuper, lblTempSuper;
    private TextBox  txtFarbeSuper, txtSchaechteSuper, txtAnzahlSuper,
                     txtZeitSuper, txtTempSuper;
    private Button   btnErstellenSuper, btnReintunSuper, btnToastenSuper,
                     btnAuswerfenSuper, btnZeitSuper, btnTempSuper, btnInfoSuper, btnFarbeSuper;

    private ListBox  lstLog;
}
