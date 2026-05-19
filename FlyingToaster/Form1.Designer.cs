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
        grpToaster = new GroupBox();
        lblColorToaster = new Label();
        txtColorToaster = new TextBox();
        lblSlotsToaster = new Label();
        txtSlotsToaster = new TextBox();
        btnCreateToaster = new Button();
        btnColorToaster = new Button();

        lblCountToaster = new Label();
        txtCountToaster = new TextBox();
        btnInsertToaster = new Button();

        lblTimeToaster = new Label();
        txtTimeToaster = new TextBox();
        btnTimeToaster = new Button();

        btnToastToaster = new Button();
        btnEjectToaster = new Button();
        btnInfoToaster = new Button();

        // ── SuperToaster-Gruppe (rechts) ─────────────────────────────────────
        grpSuper = new GroupBox();
        lblColorSuper = new Label();
        txtColorSuper = new TextBox();
        lblSlotsSuper = new Label();
        txtSlotsSuper = new TextBox();
        btnCreateSuper = new Button();
        btnColorSuper = new Button();

        lblCountSuper = new Label();
        txtCountSuper = new TextBox();
        btnInsertSuper = new Button();

        lblTimeSuper = new Label();
        txtTimeSuper = new TextBox();
        btnTimeSuper = new Button();

        lblTempSuper = new Label();
        txtTempSuper = new TextBox();
        btnTempSuper = new Button();

        btnToastSuper = new Button();
        btnEjectSuper = new Button();
        btnInfoSuper = new Button();

        // ── Log ──────────────────────────────────────────────────────────────
        grpLog = new GroupBox();
        lstLog = new ListBox();

        // ── Visual panels ────────────────────────────────────────────────────
        grpVisualToaster = new GroupBox();
        grpVisualSuper = new GroupBox();
        visToaster = new ToasterVisualControl();
        visSuper = new ToasterVisualControl();

        grpToaster.SuspendLayout();
        grpSuper.SuspendLayout();
        grpVisualToaster.SuspendLayout();
        grpVisualSuper.SuspendLayout();
        grpLog.SuspendLayout();
        SuspendLayout();

        // ─────────────────────────────────────────────────────────────────────
        // grpToaster
        // ─────────────────────────────────────────────────────────────────────
        grpToaster.Text = "Toaster";
        grpToaster.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpToaster.Location = new Point(10, 10);
        grpToaster.Size = new Size(370, 310);

        SetLabel(lblColorToaster, "Farbe:", 10, 28);
        SetText(txtColorToaster, "Silber", 90, 25, 100);
        SetBtn(btnColorToaster, "🎨 Farbe", 195, 24, 82);
        btnColorToaster.BackColor = Color.Silver;
        btnColorToaster.ForeColor = Color.Black;
        btnColorToaster.UseVisualStyleBackColor = false;
        btnColorToaster.Click += btnColorToaster_Click;
        SetLabel(lblSlotsToaster, "Schaechte:", 10, 58);
        SetText(txtSlotsToaster, "2", 90, 55, 60);
        SetBtn(btnCreateToaster, "Erstellen", 160, 53, 100);
        btnCreateToaster.Click += btnCreateToaster_Click;

        SetLabel(lblCountToaster, "Toasts:", 10, 95);
        SetText(txtCountToaster, "1", 90, 92, 60);
        SetBtn(btnInsertToaster, "Reintun", 160, 90, 100);
        btnInsertToaster.Click += btnInsertToaster_Click;

        SetLabel(lblTimeToaster, "Zeit (s):", 10, 130);
        SetText(txtTimeToaster, "20", 90, 127, 60);
        SetBtn(btnTimeToaster, "Einstellen", 160, 125, 100);
        btnTimeToaster.Click += btnTimeToaster_Click;

        SetBtn(btnToastToaster, "Toasten", 10, 165, 110);
        btnToastToaster.Click += btnToastToaster_Click;
        SetBtn(btnEjectToaster, "Auswerfen", 130, 165, 110);
        btnEjectToaster.Click += btnEjectToaster_Click;
        SetBtn(btnInfoToaster, "Info", 250, 165, 100);
        btnInfoToaster.Click += btnInfoToaster_Click;

        grpToaster.Controls.AddRange(new Control[] {
            lblColorToaster, txtColorToaster, btnColorToaster,
            lblSlotsToaster, txtSlotsToaster, btnCreateToaster,
            lblCountToaster, txtCountToaster, btnInsertToaster,
            lblTimeToaster, txtTimeToaster, btnTimeToaster,
            btnToastToaster, btnEjectToaster, btnInfoToaster
        });

        // ─────────────────────────────────────────────────────────────────────
        // grpSuper
        // ─────────────────────────────────────────────────────────────────────
        grpSuper.Text = "SuperToaster";
        grpSuper.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grpSuper.Location = new Point(395, 10);
        grpSuper.Size = new Size(400, 310);

        SetLabel(lblColorSuper, "Farbe:", 10, 28);
        SetText(txtColorSuper, "Schwarz", 100, 25, 100);
        SetBtn(btnColorSuper, "🎨 Farbe", 205, 24, 82);
        btnColorSuper.BackColor = Color.Black;
        btnColorSuper.ForeColor = Color.White;
        btnColorSuper.UseVisualStyleBackColor = false;
        btnColorSuper.Click += btnColorSuper_Click;
        SetLabel(lblSlotsSuper, "Schaechte:", 10, 58);
        SetText(txtSlotsSuper, "4", 100, 55, 60);
        SetBtn(btnCreateSuper, "Erstellen", 170, 53, 110);
        btnCreateSuper.Click += btnCreateSuper_Click;

        SetLabel(lblCountSuper, "Toasts:", 10, 95);
        SetText(txtCountSuper, "1", 100, 92, 60);
        SetBtn(btnInsertSuper, "Reintun", 170, 90, 110);
        btnInsertSuper.Click += btnInsertSuper_Click;

        SetLabel(lblTimeSuper, "Zeit (s):", 10, 130);
        SetText(txtTimeSuper, "20", 100, 127, 60);
        SetBtn(btnTimeSuper, "Einstellen", 170, 125, 110);
        btnTimeSuper.Click += btnTimeSuper_Click;

        SetLabel(lblTempSuper, "Temp (°C):", 10, 165);
        SetText(txtTempSuper, "200", 100, 162, 60);
        SetBtn(btnTempSuper, "Setzen", 170, 160, 110);
        btnTempSuper.Click += btnTempSuper_Click;

        SetBtn(btnToastSuper, "Toasten", 10, 200, 110);
        btnToastSuper.Click += btnToastSuper_Click;
        SetBtn(btnEjectSuper, "Auswerfen", 130, 200, 110);
        btnEjectSuper.Click += btnEjectSuper_Click;
        SetBtn(btnInfoSuper, "Info", 250, 200, 100);
        btnInfoSuper.Click += btnInfoSuper_Click;

        grpSuper.Controls.AddRange(new Control[] {
            lblColorSuper, txtColorSuper, btnColorSuper,
            lblSlotsSuper, txtSlotsSuper, btnCreateSuper,
            lblCountSuper, txtCountSuper, btnInsertSuper,
            lblTimeSuper, txtTimeSuper, btnTimeSuper,
            lblTempSuper, txtTempSuper, btnTempSuper,
            btnToastSuper, btnEjectSuper, btnInfoSuper
        });

        // ─────────────────────────────────────────────────────────────────────
        // grpVisualToaster
        // ─────────────────────────────────────────────────────────────────────
        grpVisualToaster.Text = "Toaster – Ansicht";
        grpVisualToaster.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpVisualToaster.Location = new Point(10, 328);
        grpVisualToaster.Size = new Size(370, 205);

        visToaster.Location = new Point(6, 18);
        visToaster.Size = new Size(358, 181);
        grpVisualToaster.Controls.Add(visToaster);

        // ─────────────────────────────────────────────────────────────────────
        // grpVisualSuper
        // ─────────────────────────────────────────────────────────────────────
        grpVisualSuper.Text = "SuperToaster – Ansicht";
        grpVisualSuper.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpVisualSuper.Location = new Point(395, 328);
        grpVisualSuper.Size = new Size(400, 205);

        visSuper.Location = new Point(6, 18);
        visSuper.Size = new Size(388, 181);
        grpVisualSuper.Controls.Add(visSuper);

        // ─────────────────────────────────────────────────────────────────────
        // grpLog
        // ─────────────────────────────────────────────────────────────────────
        grpLog.Text = "Ausgabe";
        grpLog.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        grpLog.Location = new Point(10, 542);
        grpLog.Size = new Size(785, 200);

        lstLog.Location = new Point(8, 20);
        lstLog.Size = new Size(769, 172);
        lstLog.Font = new Font("Consolas", 9f);
        lstLog.HorizontalScrollbar = true;
        grpLog.Controls.Add(lstLog);

        // ─────────────────────────────────────────────────────────────────────
        // Form
        // ─────────────────────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7f, 15f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(810, 756);
        Text = "Flying Toaster – OOP Demo";
        Font = new Font("Segoe UI", 9f);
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
        lbl.Text = text;
        lbl.Location = new Point(x, y);
        lbl.AutoSize = true;
        lbl.Font = new Font("Segoe UI", 9f);
    }

    private static void SetText(TextBox txt, string def, int x, int y, int w)
    {
        txt.Text = def;
        txt.Location = new Point(x, y);
        txt.Size = new Size(w, 23);
    }

    private static void SetBtn(Button btn, string text, int x, int y, int w)
    {
        btn.Text = text;
        btn.Location = new Point(x, y);
        btn.Size = new Size(w, 27);
        btn.Font = new Font("Segoe UI", 9f);
    }
    #endregion

    // ── Felder ───────────────────────────────────────────────────────────────
    private GroupBox grpToaster, grpSuper, grpLog, grpVisualToaster, grpVisualSuper;
    private ToasterVisualControl visToaster, visSuper;
    private Label lblColorToaster, lblSlotsToaster, lblCountToaster, lblTimeToaster;
    private TextBox txtColorToaster, txtSlotsToaster, txtCountToaster, txtTimeToaster;
    private Button btnCreateToaster, btnInsertToaster, btnToastToaster,
                   btnEjectToaster, btnTimeToaster, btnInfoToaster, btnColorToaster;

    private Label lblColorSuper, lblSlotsSuper, lblCountSuper,
                  lblTimeSuper, lblTempSuper;
    private TextBox txtColorSuper, txtSlotsSuper, txtCountSuper,
                    txtTimeSuper, txtTempSuper;
    private Button btnCreateSuper, btnInsertSuper, btnToastSuper,
                   btnEjectSuper, btnTimeSuper, btnTempSuper, btnInfoSuper, btnColorSuper;

    private ListBox lstLog;
}
