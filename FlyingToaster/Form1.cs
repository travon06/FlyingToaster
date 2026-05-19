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
    private void btnCreateToaster_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSlotsToaster.Text, out int slots) || slots <= 0)
        { Log("Please enter a valid slot count (>0)."); return; }

        string color = txtColorToaster.Text.Trim().Length == 0 ? "Silber" : txtColorToaster.Text.Trim();
        _toaster = new Toaster(slots, color);
        Log($"Toaster created: {_toaster}");
        UpdateButtons();
        RefreshToaster();
    }

    private void btnCreateSuper_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSlotsSuper.Text, out int slots) || slots <= 0)
        { Log("Please enter a valid slot count (>0)."); return; }

        string color = txtColorSuper.Text.Trim().Length == 0 ? "Schwarz" : txtColorSuper.Text.Trim();
        _superToaster = new SuperToaster(slots, color);
        Log($"SuperToaster created: {_superToaster}");
        UpdateButtons();
        RefreshSuperToaster();
    }

    // -------------------------------------------------------------------------
    // Farbe wählen (ColorDialog)
    // -------------------------------------------------------------------------
    private void btnColorToaster_Click(object sender, EventArgs e)
    {
        using var dlg = new ColorDialog { Color = _colorToaster, FullOpen = true };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        _colorToaster = dlg.Color;
        txtColorToaster.Text = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
        btnColorToaster.BackColor = _colorToaster;
        btnColorToaster.ForeColor = GetContrastColor(_colorToaster);
        RefreshToaster();
    }

    private void btnColorSuper_Click(object sender, EventArgs e)
    {
        using var dlg = new ColorDialog { Color = _colorSuper, FullOpen = true };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        _colorSuper = dlg.Color;
        txtColorSuper.Text = $"#{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
        btnColorSuper.BackColor = _colorSuper;
        btnColorSuper.ForeColor = GetContrastColor(_colorSuper);
        RefreshSuperToaster();
    }

    // -------------------------------------------------------------------------
    // Toaster-Aktionen
    // -------------------------------------------------------------------------
    private void btnInsertToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        if (!int.TryParse(txtCountToaster.Text, out int count) || count <= 0)
        { Log("Please enter a valid toast count."); return; }
        Log("[Toaster] " + _toaster.InsertToast(count));
        RefreshToaster();
    }

    private void btnToastToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null || _toaster.ToastCount == 0) return;

        if (_toaster.ToastTime <= 0)
        {
            Log("[Toaster] " + _toaster.Toast());
            RefreshToaster();
            return;
        }

        Log($"[Toaster] 🔥 Toasting started — {_toaster.ToastTime} s ...");
        _toastStartToaster = DateTime.Now;
        SetToasterBusy(true);
        _timerToaster.Start();
    }

    private void btnEjectToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        Log("[Toaster] " + _toaster.EjectToast());
        RefreshToaster();
    }

    private void btnTimeToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        if (!int.TryParse(txtTimeToaster.Text, out int seconds) || seconds < 0)
        { Log("Please enter a valid time (>= 0 s)."); return; }
        _toaster.SetToastTime(seconds);
        Log($"[Toaster] Toast time set to {seconds} s.");
    }

    private void btnInfoToaster_Click(object sender, EventArgs e)
    {
        if (_toaster == null) return;
        Log("[Toaster] " + _toaster.ToString());
    }

    // -------------------------------------------------------------------------
    // SuperToaster-Aktionen
    // -------------------------------------------------------------------------
    private void btnInsertSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!int.TryParse(txtCountSuper.Text, out int count) || count <= 0)
        { Log("Please enter a valid toast count."); return; }
        Log("[SuperToaster] " + _superToaster.InsertToast(count));
        RefreshSuperToaster();
    }

    private void btnToastSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null || _superToaster.ToastCount == 0) return;

        // Temperature guard – call Toast() which returns the error message
        if (_superToaster.Temperature > 500)
        {
            Log("[SuperToaster] " + _superToaster.Toast());
            return;
        }

        if (_superToaster.ToastTime <= 0)
        {
            Log("[SuperToaster] " + _superToaster.Toast());
            RefreshSuperToaster();
            return;
        }

        Log($"[SuperToaster] 🔥 Toasting started — {_superToaster.ToastTime} s ...");
        _toastStartSuper = DateTime.Now;
        SetSuperBusy(true);
        _timerSuper.Start();
    }

    private void btnEjectSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        Log("[SuperToaster] " + _superToaster.EjectToast());
        RefreshSuperToaster();
    }

    private void btnTimeSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!int.TryParse(txtTimeSuper.Text, out int seconds) || seconds < 0)
        { Log("Please enter a valid time (>= 0 s)."); return; }
        _superToaster.SetToastTime(seconds);
        Log($"[SuperToaster] Toast time set to {seconds} s.");
    }

    private void btnTempSuper_Click(object sender, EventArgs e)
    {
        if (_superToaster == null) return;
        if (!double.TryParse(txtTempSuper.Text, out double temperature))
        { Log("Please enter a valid temperature."); return; }
        _superToaster.Temperature = temperature;
        Log($"[SuperToaster] Temperature set to {temperature:F1} °C.");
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

        double elapsed = (DateTime.Now - _toastStartToaster).TotalSeconds;
        double total = _toaster.ToastTime;
        float progress = (float)Math.Min(1.0, elapsed / total);
        int finalState = GetFinalState((int)total);
        int remaining = Math.Max(0, (int)Math.Ceiling(total - elapsed));

        visToaster.BeginToasting(progress, finalState, remaining);

        if (progress >= 1.0f)
        {
            _timerToaster.Stop();
            Log("[Toaster] " + _toaster.Toast());
            RefreshToaster();
            SetToasterBusy(false);
        }
    }

    private void TimerSuper_Tick(object? sender, EventArgs e)
    {
        if (_superToaster == null) { _timerSuper.Stop(); return; }

        double elapsed = (DateTime.Now - _toastStartSuper).TotalSeconds;
        double total = _superToaster.ToastTime;
        float progress = (float)Math.Min(1.0, elapsed / total);
        int finalState = GetFinalState((int)total);
        int remaining = Math.Max(0, (int)Math.Ceiling(total - elapsed));

        visSuper.BeginToasting(progress, finalState, remaining);

        if (progress >= 1.0f)
        {
            _timerSuper.Stop();
            Log("[SuperToaster] " + _superToaster.Toast());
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
            visToaster.UpdateState(_toaster.Slots, _toaster.ToastCount,
                                   _toaster.ToastState, _colorToaster);
    }

    private void RefreshSuperToaster()
    {
        if (_superToaster != null)
            visSuper.UpdateState(_superToaster.Slots, _superToaster.ToastCount,
                                 _superToaster.ToastState, _colorSuper);
    }

    // -------------------------------------------------------------------------
    // Busy-state helpers (disable controls while timer runs)
    // -------------------------------------------------------------------------
    private void SetToasterBusy(bool busy)
    {
        bool has = _toaster != null;
        btnInsertToaster.Enabled = has && !busy;
        btnToastToaster.Enabled = has && !busy;
        btnEjectToaster.Enabled = has && !busy;
        btnTimeToaster.Enabled = has && !busy;
        btnInfoToaster.Enabled = has && !busy;
        btnCreateToaster.Enabled = !busy;
        btnColorToaster.Enabled = !busy;
    }

    private void SetSuperBusy(bool busy)
    {
        bool has = _superToaster != null;
        btnInsertSuper.Enabled = has && !busy;
        btnToastSuper.Enabled = has && !busy;
        btnEjectSuper.Enabled = has && !busy;
        btnTimeSuper.Enabled = has && !busy;
        btnTempSuper.Enabled = has && !busy;
        btnInfoSuper.Enabled = has && !busy;
        btnCreateSuper.Enabled = !busy;
        btnColorSuper.Enabled = !busy;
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

        btnInsertToaster.Enabled = t;
        btnToastToaster.Enabled = t;
        btnEjectToaster.Enabled = t;
        btnTimeToaster.Enabled = t;
        btnInfoToaster.Enabled = t;

        btnInsertSuper.Enabled = s;
        btnToastSuper.Enabled = s;
        btnEjectSuper.Enabled = s;
        btnTimeSuper.Enabled = s;
        btnTempSuper.Enabled = s;
        btnInfoSuper.Enabled = s;
    }

    private static int GetFinalState(int toastTime)
    {
        if (toastTime <= 0)  return 0;
        if (toastTime <= 15) return 1;
        if (toastTime <= 30) return 2;
        return 3;
    }

    /// <summary>Returns black or white for readable contrast against the given background.</summary>
    private static Color GetContrastColor(Color bg)
    {
        double luminance = 0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B;
        return luminance > 128 ? Color.Black : Color.White;
    }
}
