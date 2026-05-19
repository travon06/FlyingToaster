namespace FlyingToaster;

public partial class Form1 : Form
{
    private Toaster?      _toaster;
    private SuperToaster? _superToaster;

    // ── Toaster body colours (updated via ColorDialog) ────────────────────────
    private Color _colorToaster = Color.Silver;
    private Color _colorSuper   = Color.Black;

    // ── Animation timers (one per toaster, independent) ───────────────────────
    private readonly System.Windows.Forms.Timer _timerToaster = new() { Interval = 50 };
    private readonly System.Windows.Forms.Timer _timerSuper   = new() { Interval = 50 };
    private DateTime _toastStartToaster;
    private DateTime _toastStartSuper;

    public Form1()
    {
        InitializeComponent();
        _timerToaster.Tick += TimerToaster_Tick;
        _timerSuper.Tick   += TimerSuper_Tick;
        UpdateButtons();
    }

    // -------------------------------------------------------------------------
    // Erstellen
    // -------------------------------------------------------------------------
    private void btnErstellenToaster_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSchaechteToaster.Text, out int schaechte) || schaechte <= 0)
        { Log("Bitte eine gueltige Schachtanzahl (>0) eingeben."); return; }

        string farbe = txtFarbeToaster.Text.Trim().Length == 0 ? "Silber" : txtFarbeToaster.Text.Trim();
        _toaster = new Toaster(schaechte, farbe);
        Log($"Toaster erstellt: {_toaster}");
        UpdateButtons();
        RefreshToaster();
    }

    private void btnErstellenSuper_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSchaechteSuper.Text, out int schaechte) || schaechte <= 0)
        { Log("Bitte eine gueltige Schachtanzahl (>0) eingeben."); return; }

        string farbe = txtFarbeSuper.Text.Trim().Length == 0 ? "Schwarz" : txtFarbeSuper.Text.Trim();
        _superToaster = new SuperToaster(schaechte, farbe);
        Log($"SuperToaster erstellt: {_superToaster}");
        UpdateButtons();
        RefreshSuperToaster();
    }

    // -------------------------------------------------------------------------
    // Farbe wählen (ColorDialog)
    // -------------------------------------------------------------------------
    private void btnFarbeToaster_Click(object sender, EventArgs e)
    {
        using var dlg = new ColorDialog { Color = _colorToaster, FullOpen = true };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        _colorToaster = dlg.Color;
        txtFarbeToaster.Text      = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
        btnFarbeToaster.BackColor = _colorToaster;
        btnFarbeToaster.ForeColor = GetContrastColor(_colorToaster);
        RefreshToaster();
    }

    private void btnFarbeSuper_Click(object sender, EventArgs e)
    {
        using var dlg = new ColorDialog { Color = _colorSuper, FullOpen = true };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        _colorSuper = dlg.Color;
        txtFarbeSuper.Text      = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
        btnFarbeSuper.BackColor = _colorSuper;
        btnFarbeSuper.ForeColor = GetContrastColor(_colorSuper);
        RefreshSuperToaster();
    }

    // -------------------------------------------------------------------------
    // Toaster-Aktionen
    // -------------------------------------------------------------------------
    private void btnReintunToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        if (!int.TryParse(txtAnzahlToaster.Text, out int n) || n <= 0)
        { Log("Bitte eine gueltige Toast-Anzahl eingeben."); return; }
        Log("[Toaster] " + _toaster.ToastReintun(n));
        RefreshToaster();
    }

    private void btnToastenToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null || _toaster.AnzahlToasts == 0) return;

        if (_toaster.Toastzeit <= 0)
        {
            Log("[Toaster] " + _toaster.Toasten());
            RefreshToaster();
            return;
        }

        Log($"[Toaster] 🔥 Toasten gestartet — {_toaster.Toastzeit} s ...");
        _toastStartToaster = DateTime.Now;
        SetToasterBusy(true);
        _timerToaster.Start();
    }

    private void btnAuswerfenToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        Log("[Toaster] " + _toaster.ToastAuswerfen());
        RefreshToaster();
    }

    private void btnZeitToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        if (!int.TryParse(txtZeitToaster.Text, out int sek) || sek < 0)
        { Log("Bitte eine gueltige Zeit (>= 0 s) eingeben."); return; }
        _toaster.ToastZeitEinstellen(sek);
        Log($"[Toaster] Toastzeit auf {sek} s gesetzt.");
    }

    private void btnInfoToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        Log("[Toaster] " + _toaster.ToString());
    }

    // -------------------------------------------------------------------------
    // SuperToaster-Aktionen
    // -------------------------------------------------------------------------
    private void btnReintunSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!int.TryParse(txtAnzahlSuper.Text, out int n) || n <= 0)
        { Log("Bitte eine gueltige Toast-Anzahl eingeben."); return; }
        Log("[SuperToaster] " + _superToaster.ToastReintun(n));
        RefreshSuperToaster();
    }

    private void btnToastenSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null || _superToaster.AnzahlToasts == 0) return;

        // Temperature guard – call Toasten() which returns the error message
        if (_superToaster.Temperatur > 500)
        {
            Log("[SuperToaster] " + _superToaster.Toasten());
            return;
        }

        if (_superToaster.Toastzeit <= 0)
        {
            Log("[SuperToaster] " + _superToaster.Toasten());
            RefreshSuperToaster();
            return;
        }

        Log($"[SuperToaster] 🔥 Toasten gestartet — {_superToaster.Toastzeit} s ...");
        _toastStartSuper = DateTime.Now;
        SetSuperBusy(true);
        _timerSuper.Start();
    }

    private void btnAuswerfenSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        Log("[SuperToaster] " + _superToaster.ToastAuswerfen());
        RefreshSuperToaster();
    }

    private void btnZeitSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!int.TryParse(txtZeitSuper.Text, out int sek) || sek < 0)
        { Log("Bitte eine gueltige Zeit (>= 0 s) eingeben."); return; }
        _superToaster.ToastZeitEinstellen(sek);
        Log($"[SuperToaster] Toastzeit auf {sek} s gesetzt.");
    }

    private void btnTempSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!double.TryParse(txtTempSuper.Text, out double temp))
        { Log("Bitte eine gueltige Temperatur eingeben."); return; }
        _superToaster.Temperatur = temp;
        Log($"[SuperToaster] Temperatur auf {temp:F1} °C gesetzt.");
    }

    private void btnInfoSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        Log("[SuperToaster] " + _superToaster.ToString());
    }

    // -------------------------------------------------------------------------
    // Timer tick handlers (50 ms = ~20 fps)
    // -------------------------------------------------------------------------
    private void TimerToaster_Tick(object? sender, EventArgs e)
    {
        if (_toaster == null) { _timerToaster.Stop(); return; }

        double elapsed   = (DateTime.Now - _toastStartToaster).TotalSeconds;
        double total     = _toaster.Toastzeit;
        float  progress  = (float)Math.Min(1.0, elapsed / total);
        int    finalSt   = GetFinalState((int)total);
        int    remaining = Math.Max(0, (int)Math.Ceiling(total - elapsed));

        visToaster.BeginToasting(progress, finalSt, remaining);

        if (progress >= 1.0f)
        {
            _timerToaster.Stop();
            Log("[Toaster] " + _toaster.Toasten());
            RefreshToaster();
            SetToasterBusy(false);
        }
    }

    private void TimerSuper_Tick(object? sender, EventArgs e)
    {
        if (_superToaster == null) { _timerSuper.Stop(); return; }

        double elapsed   = (DateTime.Now - _toastStartSuper).TotalSeconds;
        double total     = _superToaster.Toastzeit;
        float  progress  = (float)Math.Min(1.0, elapsed / total);
        int    finalSt   = GetFinalState((int)total);
        int    remaining = Math.Max(0, (int)Math.Ceiling(total - elapsed));

        visSuper.BeginToasting(progress, finalSt, remaining);

        if (progress >= 1.0f)
        {
            _timerSuper.Stop();
            Log("[SuperToaster] " + _superToaster.Toasten());
            RefreshSuperToaster();
            SetSuperBusy(false);
        }
    }

    // -------------------------------------------------------------------------
    // Visual refresh
    // -------------------------------------------------------------------------
    private void RefreshToaster()
    {
        if (_toaster != null)
            visToaster.UpdateState(_toaster.Schaechte, _toaster.AnzahlToasts,
                                   _toaster.ToastZustand, _colorToaster);
    }

    private void RefreshSuperToaster()
    {
        if (_superToaster != null)
            visSuper.UpdateState(_superToaster.Schaechte, _superToaster.AnzahlToasts,
                                 _superToaster.ToastZustand, _colorSuper);
    }

    // -------------------------------------------------------------------------
    // Busy-state helpers (disable controls while timer runs)
    // -------------------------------------------------------------------------
    private void SetToasterBusy(bool busy)
    {
        bool has = _toaster != null;
        btnReintunToaster.Enabled    = has && !busy;
        btnToastenToaster.Enabled    = has && !busy;
        btnAuswerfenToaster.Enabled  = has && !busy;
        btnZeitToaster.Enabled       = has && !busy;
        btnInfoToaster.Enabled       = has && !busy;
        btnErstellenToaster.Enabled  = !busy;
        btnFarbeToaster.Enabled      = !busy;
    }

    private void SetSuperBusy(bool busy)
    {
        bool has = _superToaster != null;
        btnReintunSuper.Enabled      = has && !busy;
        btnToastenSuper.Enabled      = has && !busy;
        btnAuswerfenSuper.Enabled    = has && !busy;
        btnZeitSuper.Enabled         = has && !busy;
        btnTempSuper.Enabled         = has && !busy;
        btnInfoSuper.Enabled         = has && !busy;
        btnErstellenSuper.Enabled    = !busy;
        btnFarbeSuper.Enabled        = !busy;
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------
    private void Log(string message)
    {
        lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void UpdateButtons()
    {
        bool t = _toaster != null;
        bool s = _superToaster != null;

        btnReintunToaster.Enabled   = t;
        btnToastenToaster.Enabled   = t;
        btnAuswerfenToaster.Enabled = t;
        btnZeitToaster.Enabled      = t;
        btnInfoToaster.Enabled      = t;

        btnReintunSuper.Enabled     = s;
        btnToastenSuper.Enabled     = s;
        btnAuswerfenSuper.Enabled   = s;
        btnZeitSuper.Enabled        = s;
        btnTempSuper.Enabled        = s;
        btnInfoSuper.Enabled        = s;
    }

    private static int GetFinalState(int toastzeit)
    {
        if (toastzeit <= 0)  return 0;
        if (toastzeit <= 15) return 1;
        if (toastzeit <= 30) return 2;
        return 3;
    }

    /// <summary>Returns black or white for readable contrast against the given background.</summary>
    private static Color GetContrastColor(Color bg)
    {
        double luminance = 0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B;
        return luminance > 128 ? Color.Black : Color.White;
    }
}