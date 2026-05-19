using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace FlyingToaster;

/// <summary>
/// Custom double-buffered Panel: draws a schematic toaster with coloured
/// toast pieces that fade in real-time as toasting progresses.
/// </summary>
public sealed class ToasterVisualControl : Panel
{
    // ── State ─────────────────────────────────────────────────────────────────
    private int   _schaechte    = 2;
    private int   _anzahlToasts = 0;
    private int   _toastZustand = 0;
    private Color _bodyColor    = Color.Silver;
    private bool  _initialized  = false;

    // ── Animation state ───────────────────────────────────────────────────────
    private bool  _isToasting   = false;
    private float _progress     = 0f;   // 0..1
    private int   _finalState   = 1;
    private int   _remainingSecs = 0;

    // ── Burn colours (one per level) ──────────────────────────────────────────
    private static readonly Color[] ToastFill =
    {
        Color.FromArgb(245, 222, 179),  // 0 ungetoastet  – wheat
        Color.FromArgb(210, 155,  75),  // 1 leicht        – golden
        Color.FromArgb(145,  85,  40),  // 2 stark         – brown
        Color.FromArgb( 28,  12,   0),  // 3 verbrannt     – near-black
    };

    private static readonly string[] ZustandLabel =
        { "Ungetoastet", "Leicht getoastet", "Stark getoastet", "Verbrannt ⚠" };

    // ── Ctor ──────────────────────────────────────────────────────────────────
    public ToasterVisualControl()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint  |
                 ControlStyles.UserPaint, true);
        BackColor = Color.FromArgb(228, 228, 232);
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>Call after any state change (Erstellen, Reintun, Auswerfen, done Toasten).</summary>
    public void UpdateState(int schaechte, int anzahlToasts, int toastZustand, Color bodyColor)
    {
        _schaechte    = Math.Max(1, schaechte);
        _anzahlToasts = Math.Clamp(anzahlToasts, 0, _schaechte);
        _toastZustand = Math.Clamp(toastZustand, 0, 3);
        _bodyColor    = bodyColor;
        _isToasting   = false;
        _progress     = 1f;
        _initialized  = true;
        Invalidate();
    }

    /// <summary>Call on every timer tick while toasting is in progress.</summary>
    public void BeginToasting(float progress, int finalState, int remainingSecs)
    {
        _progress     = Math.Clamp(progress, 0f, 1f);
        _finalState   = Math.Clamp(finalState, 0, 3);
        _remainingSecs = remainingSecs;
        _isToasting   = true;
        _initialized  = true;
        Invalidate();
    }

    /// <summary>Reset to "not yet created" state.</summary>
    public void Clear()
    {
        _initialized = false;
        Invalidate();
    }

    // ── Painting ──────────────────────────────────────────────────────────────
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode     = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        if (!_initialized)
        {
            using var italic = new Font("Segoe UI", 9f, FontStyle.Italic);
            g.DrawString("Noch kein Toaster erstellt.", italic, Brushes.Gray, 10, 10);
            return;
        }

        int w = Width;
        int h = Height;

        // ── Body geometry ──────────────────────────────────────────────────────
        const int margin = 16;
        int bodyLeft   = margin;
        int bodyWidth  = w - margin * 2;
        int bodyTop    = h - 70;
        int bodyBottom = h - 12;
        int bodyHeight = bodyBottom - bodyTop;
        int bodyRight  = bodyLeft + bodyWidth;

        // ── Slot geometry ──────────────────────────────────────────────────────
        const int gap  = 10;
        int rawSlot    = (bodyWidth - (_schaechte + 1) * gap) / _schaechte;
        int slotWidth  = Math.Clamp(rawSlot, 20, 64);
        int totalSlots = _schaechte * slotWidth + (_schaechte - 1) * gap;
        int slotStartX = bodyLeft + (bodyWidth - totalSlots) / 2;
        int slotDepth  = bodyHeight - 6;

        // ── Toast geometry ─────────────────────────────────────────────────────
        const int popUp = 52;
        int toastHeight = popUp + slotDepth - 2;

        // ── Choose current toast colour ────────────────────────────────────────
        Color toastColor = _isToasting
            ? LerpToastColor(_progress, _finalState)
            : ToastFill[_toastZustand];

        // ── 1. Draw toasts (under body so body covers the in-slot part) ────────
        bool showSplotches = (_isToasting && _progress > 0.80f && _finalState == 3)
                          || (!_isToasting && _toastZustand == 3);

        for (int i = 0; i < _anzahlToasts; i++)
        {
            int sx       = slotStartX + i * (slotWidth + gap);
            int tx       = sx + 2;
            int tw       = slotWidth - 4;
            int toastTop = bodyTop - popUp;

            using var fill = new SolidBrush(toastColor);
            g.FillRectangle(fill, tx, toastTop, tw, toastHeight);

            if (!showSplotches)
            {
                using var lp = new Pen(Color.FromArgb(35, 0, 0, 0), 1f);
                for (int ly = toastTop + 7; ly < toastTop + popUp - 5; ly += 8)
                    g.DrawLine(lp, tx + 4, ly, tx + tw - 5, ly);
            }
            else
            {
                using var sp = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
                int cx = tx + tw / 2;
                g.FillEllipse(sp, cx - 8, toastTop + 6,  14, 8);
                g.FillEllipse(sp, tx + 4,  toastTop + 21, 10, 6);
                g.FillEllipse(sp, cx - 2,  toastTop + 34, 12, 7);
            }

            Color crust = DarkBlend(toastColor, 0.28f);
            using var cp = new Pen(crust, 1.5f);
            g.DrawRectangle(cp, tx, toastTop, tw, toastHeight);
        }

        // ── 2. Toaster body (covers in-slot portion of toasts) ─────────────────
        var bodyRect  = new Rectangle(bodyLeft, bodyTop, bodyWidth, bodyHeight);
        Color bodyTop_c    = LightBlend(_bodyColor, 0.35f);
        Color bodyBottom_c = DarkBlend(_bodyColor, 0.25f);
        using (var grad = new LinearGradientBrush(bodyRect, bodyTop_c, bodyBottom_c, 90f))
            g.FillRectangle(grad, bodyRect);

        // Specular highlight
        g.FillRectangle(new SolidBrush(Color.FromArgb(65, 255, 255, 255)),
            bodyLeft + 2, bodyTop + 2, bodyWidth - 4, 5);

        using var bodyPen = new Pen(Color.FromArgb(80, 80, 92), 1.5f);
        g.DrawRectangle(bodyPen, bodyLeft, bodyTop, bodyWidth, bodyHeight);

        // Feet
        int feetY = bodyBottom - 4;
        g.FillRectangle(Brushes.DimGray, bodyLeft  + 12, feetY, 18, 6);
        g.FillRectangle(Brushes.DimGray, bodyRight - 30,  feetY, 18, 6);

        // ── 3. Slots on top of body ────────────────────────────────────────────
        for (int i = 0; i < _schaechte; i++)
        {
            int sx       = slotStartX + i * (slotWidth + gap);
            var slotRect = new Rectangle(sx, bodyTop, slotWidth, slotDepth);

            g.FillRectangle(new SolidBrush(Color.FromArgb(18, 18, 18)), slotRect);
            g.FillRectangle(new SolidBrush(Color.FromArgb(55, 0, 0, 0)),
                new Rectangle(sx, bodyTop, 3, slotDepth));
            g.FillRectangle(new SolidBrush(Color.FromArgb(55, 0, 0, 0)),
                new Rectangle(sx + slotWidth - 3, bodyTop, 3, slotDepth));
            g.DrawRectangle(Pens.DimGray, slotRect);
        }

        // ── 4. Progress bar (only while toasting with toasts inside) ──────────
        if (_isToasting && _anzahlToasts > 0)
        {
            int barY  = bodyTop - popUp - 16;
            int barW  = bodyWidth;
            int fillW = (int)(barW * _progress);

            g.FillRectangle(new SolidBrush(Color.FromArgb(60, 0, 0, 0)),
                bodyLeft, barY, barW, 10);
            g.FillRectangle(new SolidBrush(LerpToastColor(_progress, _finalState)),
                bodyLeft, barY, fillW, 10);
            g.DrawRectangle(Pens.DarkGray, bodyLeft, barY, barW, 10);
        }

        // ── 5. Status text ─────────────────────────────────────────────────────
        string statusLine;
        if (_isToasting && _anzahlToasts > 0)
            statusLine = $"🔥 Toasten... noch {_remainingSecs} s  |  {_anzahlToasts} von {_schaechte}";
        else if (_anzahlToasts == 0)
            statusLine = $"Leer  |  {_schaechte} Schacht/-schächte";
        else
            statusLine = $"{_anzahlToasts} von {_schaechte}  ·  {ZustandLabel[_toastZustand]}";

        Color statusColor = (!_isToasting && _toastZustand == 3) ? Color.DarkRed : Color.FromArgb(40, 40, 55);
        using var sf = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        g.DrawString(statusLine, sf, new SolidBrush(statusColor), 8, 6);

        // ── 6. Colour legend ───────────────────────────────────────────────────
        DrawLegend(g, h);
    }

    // ── Colour helpers ────────────────────────────────────────────────────────

    /// <summary>Smooth interpolation through toast colour stages 0..finalState.</summary>
    private static Color LerpToastColor(float progress, int finalState)
    {
        if (finalState == 0 || progress <= 0f) return ToastFill[0];
        if (progress >= 1f) return ToastFill[finalState];

        float scaled    = progress * finalState;
        int   fromStage = Math.Clamp((int)scaled, 0, finalState - 1);
        int   toStage   = Math.Min(fromStage + 1, finalState);
        float t         = scaled - fromStage;
        return Lerp(ToastFill[fromStage], ToastFill[toStage], t);
    }

    private static Color Lerp(Color a, Color b, float t) =>
        Color.FromArgb(
            Clamp((int)(a.R + (b.R - a.R) * t)),
            Clamp((int)(a.G + (b.G - a.G) * t)),
            Clamp((int)(a.B + (b.B - a.B) * t)));

    private static Color LightBlend(Color c, float f) =>
        Color.FromArgb(Clamp(c.R + (int)((255 - c.R) * f)),
                       Clamp(c.G + (int)((255 - c.G) * f)),
                       Clamp(c.B + (int)((255 - c.B) * f)));

    private static Color DarkBlend(Color c, float f) =>
        Color.FromArgb(Clamp((int)(c.R * (1 - f))),
                       Clamp((int)(c.G * (1 - f))),
                       Clamp((int)(c.B * (1 - f))));

    private static int Clamp(int v) => Math.Clamp(v, 0, 255);

    private static void DrawLegend(Graphics g, int h)
    {
        string[] labels = { "Roh", "Leicht", "Stark", "Verbrannt" };
        using var font = new Font("Segoe UI", 7f);
        int x = 8, y = h - 14;
        for (int i = 0; i < 4; i++)
        {
            g.FillRectangle(new SolidBrush(ToastFill[i]), x, y - 2, 10, 10);
            g.DrawRectangle(Pens.DarkGray, x, y - 2, 10, 10);
            g.DrawString(labels[i], font, Brushes.DimGray, x + 13, y - 2);
            x += 13 + (int)g.MeasureString(labels[i], font).Width + 3;
        }
    }
}