using System.Drawing.Drawing2D;
using System.Globalization;

namespace FoodOrderingWinForms;

// Colours, fonts and the small set of hand-drawn controls the window is built from.
internal static class Ui
{
    public static float Scale { get; private set; } = 1f;

    public static void Init()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        Scale = g.DpiX / 96f;
    }

    public static int S(int v) => (int)Math.Round(v * Scale);

    public static readonly Color Bg = Color.FromArgb(250, 246, 241);
    public static readonly Color Card = Color.White;
    public static readonly Color Line = Color.FromArgb(236, 227, 217);
    public static readonly Color Ink = Color.FromArgb(40, 33, 29);
    public static readonly Color Muted = Color.FromArgb(135, 124, 115);
    public static readonly Color Disabled = Color.FromArgb(214, 205, 196);

    public static readonly Color Accent = Color.FromArgb(232, 112, 52);
    public static readonly Color AccentDark = Color.FromArgb(206, 92, 36);
    public static readonly Color AccentSoft = Color.FromArgb(253, 235, 223);

    public static readonly Color Green = Color.FromArgb(46, 145, 82);
    public static readonly Color GreenSoft = Color.FromArgb(225, 243, 231);
    public static readonly Color Amber = Color.FromArgb(196, 132, 16);
    public static readonly Color AmberSoft = Color.FromArgb(252, 242, 214);
    public static readonly Color Blue = Color.FromArgb(52, 120, 190);
    public static readonly Color BlueSoft = Color.FromArgb(225, 236, 249);
    public static readonly Color Pink = Color.FromArgb(196, 74, 116);
    public static readonly Color PinkSoft = Color.FromArgb(251, 230, 238);
    public static readonly Color Red = Color.FromArgb(201, 58, 48);
    public static readonly Color RedSoft = Color.FromArgb(252, 228, 225);

    public static readonly Color Sidebar = Color.FromArgb(30, 25, 22);
    public static readonly Color SidebarHover = Color.FromArgb(46, 39, 35);
    public static readonly Color SidebarActive = Color.FromArgb(56, 47, 41);
    public static readonly Color SidebarText = Color.FromArgb(205, 195, 185);
    public static readonly Color SidebarMuted = Color.FromArgb(150, 139, 129);

    public static Font Font(float size, bool semibold = false) =>
        new(semibold ? "Segoe UI Semibold" : "Segoe UI", size);

    public static Font Icons(float size) => new("Segoe MDL2 Assets", size);
    public static Font Emoji(float size) => new("Segoe UI Emoji", size);

    public static string Money(double v) => v.ToString("N2", CultureInfo.InvariantCulture) + " EGP";

    // Segoe MDL2 Assets glyphs
    public const string GlyphShop = "";
    public const string GlyphCart = "";
    public const string GlyphOrders = "";
    public const string GlyphPerson = "";
    public const string GlyphSignOut = "";
    public const string GlyphAdd = "";
    public const string GlyphRemove = "";
    public const string GlyphDelete = "";
    public const string GlyphCheck = "";
    public const string GlyphSave = "";

    public static (Color Fg, Color Soft) CategoryColors(string category) => category switch
    {
        "Appetizers" => (Amber, AmberSoft),
        "Main Courses" => (Accent, AccentSoft),
        "Desserts" => (Pink, PinkSoft),
        "Drinks" => (Blue, BlueSoft),
        _ => (Muted, Line),
    };

    public static (string Text, Color Fg, Color Soft) StatusStyle(OrderStatus s) => s switch
    {
        OrderStatus.Preparing => ("Preparing", Amber, AmberSoft),
        OrderStatus.OnTheWay => ("On the way", Blue, BlueSoft),
        _ => ("Delivered", Green, GreenSoft),
    };

    public static Label Text(string text, Font font, Color color, bool autoSize = true) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        AutoSize = autoSize,
        BackColor = Color.Transparent,
        UseMnemonic = false,
    };

    public static Panel Divider() => new() { Height = 1, BackColor = Line };

    public static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 1)
        {
            path.AddRectangle(r);
            return path;
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal class RoundedPanel : Panel
{
    public int Radius { get; set; } = 16;
    public Color Fill { get; set; } = Ui.Card;
    public Color BorderColor { get; set; } = Ui.Line;

    public RoundedPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Ui.S(Radius));
        using (var b = new SolidBrush(Fill)) g.FillPath(b, path);
        if (BorderColor.A > 0)
        {
            using var p = new Pen(BorderColor, 1f);
            g.DrawPath(p, path);
        }
        base.OnPaint(e);
    }
}

internal sealed class SmoothFlow : FlowLayoutPanel
{
    public SmoothFlow()
    {
        DoubleBuffered = true;
        BackColor = Ui.Bg;
    }
}

internal class PillButton : Control
{
    public Color Fill { get; set; } = Ui.Accent;
    public Color HoverFill { get; set; } = Ui.AccentDark;
    public Color TextColor { get; set; } = Color.White;
    public Color BorderColor { get; set; } = Color.Empty;
    public int Radius { get; set; } = 10;
    public string? Glyph { get; set; }

    private bool hover, pressed;

    public PillButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable |
                 ControlStyles.StandardClick, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = Ui.Font(10f, semibold: true);
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Enter or Keys.Space) OnClick(EventArgs.Empty);
        base.OnKeyUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var fill = !Enabled ? (Fill == Ui.Card ? Ui.Card : Ui.Disabled) : (hover || pressed) ? HoverFill : Fill;
        using (var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Ui.S(Radius)))
        {
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            var border = Focused && ShowFocusCues ? Ui.Ink : BorderColor;
            if (border.A > 0)
            {
                using var p = new Pen(border, Focused && ShowFocusCues ? 1.5f : 1f);
                g.DrawPath(p, path);
            }
        }

        var color = Enabled ? TextColor : Fill == Ui.Card ? Ui.Disabled : Color.White;
        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        if (string.IsNullOrEmpty(Glyph))
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, color, flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            return;
        }

        using var iconFont = Ui.Icons(Math.Max(8f, Font.Size - 1f));
        var textSize = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, Size.Empty, flags);
        var iconSize = TextRenderer.MeasureText(g, Glyph, iconFont, Size.Empty, flags);
        int gap = textSize.Width > 0 ? Ui.S(8) : 0;
        int x = (Width - (iconSize.Width + gap + textSize.Width)) / 2;
        TextRenderer.DrawText(g, Glyph, iconFont, new Rectangle(x, 0, iconSize.Width, Height), color, flags);
        if (textSize.Width > 0)
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x + iconSize.Width + gap, 0, textSize.Width + 2, Height), color, flags);
    }
}

internal sealed class NavButton : Control
{
    private readonly string glyph;
    private bool active, hover;
    private int badge;

    public bool Active { get => active; set { active = value; Invalidate(); } }
    public int Badge { get => badge; set { badge = value; Invalidate(); } }

    public NavButton(string text, string glyph)
    {
        this.glyph = glyph;
        Text = text;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick, true);
        BackColor = Ui.Sidebar;
        Cursor = Cursors.Hand;
        Font = Ui.Font(10.5f, semibold: true);
        Height = Ui.S(46);
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Enter or Keys.Space) OnClick(EventArgs.Empty);
        base.OnKeyUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.Sidebar);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (active || hover)
        {
            using var path = Ui.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), Ui.S(10));
            using var b = new SolidBrush(active ? Ui.SidebarActive : Ui.SidebarHover);
            g.FillPath(b, path);
        }
        if (active)
        {
            using var bar = Ui.RoundRect(new RectangleF(0, Ui.S(12), Ui.S(4), Height - Ui.S(24)), Ui.S(2));
            using var b = new SolidBrush(Ui.Accent);
            g.FillPath(b, bar);
        }

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        using (var iconFont = Ui.Icons(12f))
            TextRenderer.DrawText(g, glyph, iconFont, new Rectangle(Ui.S(16), 0, Ui.S(24), Height),
                active ? Ui.Accent : Ui.SidebarText, flags | TextFormatFlags.HorizontalCenter);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(Ui.S(52), 0, Width - Ui.S(52), Height),
            active ? Color.White : Ui.SidebarText, flags);

        if (badge > 0)
        {
            string t = badge > 99 ? "99+" : badge.ToString(CultureInfo.InvariantCulture);
            using var badgeFont = Ui.Font(8.5f, semibold: true);
            var size = TextRenderer.MeasureText(g, t, badgeFont, Size.Empty, flags);
            int w = Math.Max(Ui.S(24), size.Width + Ui.S(12));
            var r = new Rectangle(Width - Ui.S(14) - w, (Height - Ui.S(22)) / 2, w, Ui.S(22));
            using (var path = Ui.RoundRect(r, Ui.S(11)))
            using (var b = new SolidBrush(Ui.Accent))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, t, badgeFont, r, Color.White, flags | TextFormatFlags.HorizontalCenter);
        }
    }
}

internal sealed class InputField : RoundedPanel
{
    public TextBox Box { get; } = new() { BorderStyle = BorderStyle.None, BackColor = Ui.Card, ForeColor = Ui.Ink };
    private bool error;

    public InputField(string placeholder = "")
    {
        Fill = Ui.Card;
        BorderColor = Ui.Line;
        Radius = 10;
        Height = Ui.S(42);
        Cursor = Cursors.IBeam;
        Box.Font = Ui.Font(10.5f);
        Box.PlaceholderText = placeholder;
        Controls.Add(Box);
        Box.GotFocus += (_, _) => Restyle();
        Box.LostFocus += (_, _) => Restyle();
        Box.TextChanged += (_, _) => { if (error) Error = false; };
        Click += (_, _) => Box.Focus();
    }

    public string Value { get => Box.Text; set => Box.Text = value; }

    public bool Error { get => error; set { error = value; Restyle(); } }

    private void Restyle()
    {
        BorderColor = error ? Ui.Red : Box.Focused ? Ui.Accent : Ui.Line;
        Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int pad = Ui.S(12);
        Box.SetBounds(pad, (Height - Box.Height) / 2, Math.Max(10, Width - pad * 2), Box.Height);
    }
}

internal sealed class QtyStepper : RoundedPanel
{
    private readonly PillButton minus, plus;
    private readonly Label number;
    private int value = 1;

    public int Minimum { get; set; } = 1;
    public int Maximum { get; set; } = 99;
    public event EventHandler? ValueChanged;

    public QtyStepper()
    {
        Fill = Ui.Bg;
        BorderColor = Ui.Line;
        Radius = 10;
        minus = MakeButton(Ui.GlyphRemove, "Decrease quantity");
        plus = MakeButton(Ui.GlyphAdd, "Increase quantity");
        number = Ui.Text("1", Ui.Font(10.5f, semibold: true), Ui.Ink, autoSize: false);
        number.TextAlign = ContentAlignment.MiddleCenter;
        Controls.AddRange(new Control[] { minus, number, plus });
        Size = new Size(Ui.S(104), Ui.S(36));
        minus.Click += (_, _) => Value--;
        plus.Click += (_, _) => Value++;
        Sync();
    }

    public int Value
    {
        get => value;
        set
        {
            int next = Math.Clamp(value, Minimum, Maximum);
            if (next == this.value) return;
            this.value = next;
            Sync();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Sync()
    {
        number.Text = value.ToString(CultureInfo.InvariantCulture);
        minus.Enabled = value > Minimum;
        plus.Enabled = value < Maximum;
    }

    private static PillButton MakeButton(string glyph, string name) => new()
    {
        Glyph = glyph,
        AccessibleName = name,
        Fill = Ui.Card,
        HoverFill = Ui.AccentSoft,
        TextColor = Ui.Accent,
        Radius = 8,
        Font = Ui.Font(9f, semibold: true),
        TabStop = false,
    };

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        int p = Ui.S(3);
        int b = Height - p * 2;
        minus.SetBounds(p, p, b, b);
        plus.SetBounds(Width - p - b, p, b, b);
        number.SetBounds(p + b, 0, Width - 2 * (p + b), Height);
    }
}

internal sealed class Avatar : Control
{
    public Color Fill { get; set; } = Ui.Accent;

    public Avatar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Font = Ui.Font(12f, semibold: true);
    }

    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var b = new SolidBrush(Fill)) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }
}

internal sealed class StatusBadge : Control
{
    private readonly Color fill, textColor;

    public StatusBadge(OrderStatus status)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Ui.Font(9f, semibold: true);
        (Text, textColor, fill) = Ui.StatusStyle(status);
        var size = TextRenderer.MeasureText(Text, Font);
        Size = new Size(size.Width + Ui.S(34), Ui.S(28));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = Ui.RoundRect(new RectangleF(0, 0, Width - 1, Height - 1), Height / 2f))
        using (var b = new SolidBrush(fill))
            g.FillPath(b, path);
        int dot = Ui.S(8);
        using (var b = new SolidBrush(textColor))
            g.FillEllipse(b, Ui.S(12), (Height - dot) / 2f, dot, dot);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(Ui.S(26), 0, Width - Ui.S(30), Height), textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }
}

// Three-step tracker: Preparing -> On the way -> Delivered
internal sealed class StatusTrack : Control
{
    private static readonly string[] Steps = { "Preparing", "On the way", "Delivered" };
    private readonly OrderStatus status;

    public StatusTrack(OrderStatus status)
    {
        this.status = status;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = Ui.Font(8.75f);
        Height = Ui.S(56);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int current = (int)status;
        var color = status == OrderStatus.Delivered ? Ui.Green : Ui.Accent;
        int margin = Ui.S(44), r = Ui.S(11), cy = Ui.S(13);
        float span = (Width - 2f * margin) / (Steps.Length - 1);

        using (var track = new Pen(Ui.Line, Ui.S(3)))
            g.DrawLine(track, margin, cy, Width - margin, cy);
        using (var done = new Pen(color, Ui.S(3)))
            g.DrawLine(done, margin, cy, margin + span * current, cy);

        using var iconFont = Ui.Icons(7.5f);
        using var boldFont = Ui.Font(8.75f, semibold: true);
        for (int i = 0; i < Steps.Length; i++)
        {
            float cx = margin + span * i;
            var circle = new RectangleF(cx - r, cy - r, r * 2, r * 2);
            bool reached = i <= current;
            if (reached)
            {
                using var b = new SolidBrush(color);
                g.FillEllipse(b, circle);
                TextRenderer.DrawText(g, Ui.GlyphCheck, iconFont, Rectangle.Round(circle), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
            else
            {
                using var b = new SolidBrush(Ui.Card);
                using var p = new Pen(Ui.Line, Ui.S(2));
                g.FillEllipse(b, circle);
                g.DrawEllipse(p, circle);
            }
            var labelRect = new Rectangle((int)(cx - Ui.S(60)), cy + r + Ui.S(6), Ui.S(120), Ui.S(20));
            TextRenderer.DrawText(g, Steps[i], i == current ? boldFont : Font, labelRect, reached ? Ui.Ink : Ui.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.SingleLine);
        }
    }
}

internal sealed class Toast : RoundedPanel
{
    private readonly Label message;
    private readonly Label icon;
    private readonly System.Windows.Forms.Timer timer = new();

    public Toast()
    {
        Fill = Ui.Ink;
        BorderColor = Color.Empty;
        Radius = 12;
        Visible = false;
        icon = Ui.Text(Ui.GlyphCheck, Ui.Icons(11f), Ui.GreenSoft);
        message = Ui.Text("", Ui.Font(10f, semibold: true), Color.White);
        Controls.Add(icon);
        Controls.Add(message);
        timer.Tick += (_, _) => { timer.Stop(); Visible = false; };
    }

    public void Show(string text, bool error = false, int milliseconds = 2800)
    {
        Fill = error ? Ui.Red : Ui.Ink;
        icon.Text = error ? "" : Ui.GlyphCheck;
        icon.ForeColor = error ? Color.White : Ui.GreenSoft;
        message.Text = text;
        var size = TextRenderer.MeasureText(text, message.Font);
        Size = new Size(size.Width + Ui.S(64), Ui.S(48));
        icon.Location = new Point(Ui.S(18), (Height - icon.PreferredHeight) / 2);
        message.Location = new Point(Ui.S(44), (Height - size.Height) / 2);
        Reposition();
        Visible = true;
        BringToFront();
        Invalidate(true);
        timer.Stop();
        timer.Interval = milliseconds;
        timer.Start();
    }

    public void Reposition()
    {
        if (Parent == null) return;
        Left = (Parent.ClientSize.Width - Width) / 2;
        Top = Parent.ClientSize.Height - Height - Ui.S(24);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }
}
