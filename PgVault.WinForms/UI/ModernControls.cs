using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace PgVault.WinForms.UI;

internal static class UiPalette
{
    public static readonly Color SidebarBg = Color.FromArgb(22, 34, 56);
    public static readonly Color SidebarHover = Color.FromArgb(32, 48, 76);
    public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);
    public static readonly Color SidebarMuted = Color.FromArgb(148, 163, 184);
    public static readonly Color SidebarBadgeBg = Color.FromArgb(35, 51, 79);

    public static readonly Color CanvasBg = Color.FromArgb(243, 246, 251);
    public static readonly Color CardBg = Color.White;
    public static readonly Color SubtleCardBg = Color.FromArgb(248, 250, 252);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color InputBorder = Color.FromArgb(203, 213, 225);

    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
    public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);

    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);

    public static readonly Color Success = Color.FromArgb(46, 133, 64);
    public static readonly Color SuccessHover = Color.FromArgb(36, 110, 52);
    public static readonly Color SuccessSoftBg = Color.FromArgb(236, 253, 245);
    public static readonly Color SuccessSoftBorder = Color.FromArgb(167, 243, 208);
    public static readonly Color SuccessText = Color.FromArgb(22, 101, 52);

    public static readonly Color Teal = Color.FromArgb(13, 148, 136);
    public static readonly Color TealHover = Color.FromArgb(15, 118, 110);

    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color DangerHover = Color.FromArgb(185, 28, 28);
    public static readonly Color DangerSoftBg = Color.FromArgb(254, 242, 242);
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);

    public static readonly Color WarningSoftBg = Color.FromArgb(254, 252, 232);
    public static readonly Color WarningSoftBorder = Color.FromArgb(253, 230, 138);
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);

    public static readonly Color NeutralBadgeBg = Color.FromArgb(226, 232, 240);
    public static readonly Color NeutralBadgeText = Color.FromArgb(51, 65, 85);

    public static readonly Color ConsoleBg = Color.FromArgb(26, 34, 48);
    public static readonly Color ConsoleText = Color.FromArgb(74, 222, 128);
}

internal enum UiIconKind
{
    None,
    Link,
    Play,
    Database,
    History,
    Folder,
    Plus,
    Chart,
    Trash,
    Clock,
    Layers,
    Settings,
    Info,
    Terminal,
    Shield,
    Eye
}

internal static class UiGraphics
{
    public static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0.5f || bounds.Width <= 0 || bounds.Height <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void DrawIcon(Graphics g, UiIconKind kind, RectangleF r, Color color)
    {
        if (kind == UiIconKind.None)
        {
            return;
        }

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, 1.6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        float s = Math.Min(r.Width, r.Height);
        float x = r.X + (r.Width - s) / 2f;
        float y = r.Y + (r.Height - s) / 2f;
        float w = s, h = s;
        switch (kind)
        {
            case UiIconKind.Link:
                g.DrawArc(pen, x + w * 0.08f, y + h * 0.42f, w * 0.46f, h * 0.46f, 45, 225);
                g.DrawArc(pen, x + w * 0.46f, y + h * 0.12f, w * 0.46f, h * 0.46f, 225, 225);
                g.DrawLine(pen, x + w * 0.35f, y + h * 0.65f, x + w * 0.65f, y + h * 0.35f);
                break;

            case UiIconKind.Play:
                g.DrawPolygon(pen,
                [
                    new PointF(x + w * 0.25f, y + h * 0.16f),
                    new PointF(x + w * 0.84f, y + h * 0.50f),
                    new PointF(x + w * 0.25f, y + h * 0.84f)
                ]);
                break;

            case UiIconKind.Database:
                g.DrawEllipse(pen, x + w * 0.16f, y + h * 0.12f, w * 0.68f, h * 0.24f);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.24f, x + w * 0.16f, y + h * 0.76f);
                g.DrawLine(pen, x + w * 0.84f, y + h * 0.24f, x + w * 0.84f, y + h * 0.76f);
                g.DrawArc(pen, x + w * 0.16f, y + h * 0.38f, w * 0.68f, h * 0.24f, 0, 180);
                g.DrawArc(pen, x + w * 0.16f, y + h * 0.64f, w * 0.68f, h * 0.24f, 0, 180);
                break;

            case UiIconKind.History:
                g.DrawArc(pen, x + w * 0.16f, y + h * 0.16f, w * 0.68f, h * 0.68f, 30, 300);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.22f, x + w * 0.16f, y + h * 0.44f);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.44f, x + w * 0.38f, y + h * 0.44f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.32f, x + w * 0.50f, y + h * 0.52f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.52f, x + w * 0.66f, y + h * 0.60f);
                break;

            case UiIconKind.Folder:
                g.DrawPolygon(pen,
                [
                    new PointF(x + w * 0.12f, y + h * 0.24f),
                    new PointF(x + w * 0.42f, y + h * 0.24f),
                    new PointF(x + w * 0.52f, y + h * 0.36f),
                    new PointF(x + w * 0.88f, y + h * 0.36f),
                    new PointF(x + w * 0.88f, y + h * 0.80f),
                    new PointF(x + w * 0.12f, y + h * 0.80f)
                ]);
                break;

            case UiIconKind.Plus:
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.20f, x + w * 0.50f, y + h * 0.80f);
                g.DrawLine(pen, x + w * 0.20f, y + h * 0.50f, x + w * 0.80f, y + h * 0.50f);
                break;

            case UiIconKind.Chart:
                g.DrawLine(pen, x + w * 0.24f, y + h * 0.82f, x + w * 0.24f, y + h * 0.52f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.82f, x + w * 0.50f, y + h * 0.24f);
                g.DrawLine(pen, x + w * 0.76f, y + h * 0.82f, x + w * 0.76f, y + h * 0.38f);
                break;

            case UiIconKind.Trash:
                g.DrawLine(pen, x + w * 0.18f, y + h * 0.28f, x + w * 0.82f, y + h * 0.28f);
                g.DrawLine(pen, x + w * 0.38f, y + h * 0.16f, x + w * 0.62f, y + h * 0.16f);
                g.DrawRectangle(pen, x + w * 0.26f, y + h * 0.28f, w * 0.48f, h * 0.56f);
                g.DrawLine(pen, x + w * 0.42f, y + h * 0.44f, x + w * 0.42f, y + h * 0.70f);
                g.DrawLine(pen, x + w * 0.58f, y + h * 0.44f, x + w * 0.58f, y + h * 0.70f);
                break;

            case UiIconKind.Clock:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.30f, x + w * 0.50f, y + h * 0.52f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.52f, x + w * 0.68f, y + h * 0.62f);
                break;

            case UiIconKind.Layers:
                g.DrawPolygon(pen,
                [
                    new PointF(x + w * 0.50f, y + h * 0.16f),
                    new PointF(x + w * 0.86f, y + h * 0.36f),
                    new PointF(x + w * 0.50f, y + h * 0.56f),
                    new PointF(x + w * 0.14f, y + h * 0.36f)
                ]);
                g.DrawLines(pen,
                [
                    new PointF(x + w * 0.14f, y + h * 0.56f),
                    new PointF(x + w * 0.50f, y + h * 0.76f),
                    new PointF(x + w * 0.86f, y + h * 0.56f)
                ]);
                break;

            case UiIconKind.Settings:
                g.DrawEllipse(pen, x + w * 0.34f, y + h * 0.34f, w * 0.32f, h * 0.32f);
                g.DrawEllipse(pen, x + w * 0.16f, y + h * 0.16f, w * 0.68f, h * 0.68f);
                break;

            case UiIconKind.Info:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.44f, x + w * 0.50f, y + h * 0.70f);
                g.DrawLine(pen, x + w * 0.50f, y + h * 0.30f, x + w * 0.50f, y + h * 0.32f);
                break;

            case UiIconKind.Terminal:
                g.DrawLines(pen,
                [
                    new PointF(x + w * 0.18f, y + h * 0.28f),
                    new PointF(x + w * 0.44f, y + h * 0.50f),
                    new PointF(x + w * 0.18f, y + h * 0.72f)
                ]);
                g.DrawLine(pen, x + w * 0.52f, y + h * 0.72f, x + w * 0.84f, y + h * 0.72f);
                break;

            case UiIconKind.Shield:
                g.DrawPolygon(pen,
                [
                    new PointF(x + w * 0.50f, y + h * 0.14f),
                    new PointF(x + w * 0.82f, y + h * 0.28f),
                    new PointF(x + w * 0.76f, y + h * 0.66f),
                    new PointF(x + w * 0.50f, y + h * 0.86f),
                    new PointF(x + w * 0.24f, y + h * 0.66f),
                    new PointF(x + w * 0.18f, y + h * 0.28f)
                ]);
                break;

            case UiIconKind.Eye:
                g.DrawArc(pen, x + w * 0.10f, y + h * 0.24f, w * 0.80f, h * 0.52f, 180, 180);
                g.DrawArc(pen, x + w * 0.10f, y + h * 0.24f, w * 0.80f, h * 0.52f, 0, 180);
                g.DrawEllipse(pen, x + w * 0.38f, y + h * 0.38f, w * 0.24f, h * 0.24f);
                break;
        }
    }
}

internal class RoundedPanel : Panel
{
    private Color _fillColor = UiPalette.CardBg;
    private Color _borderColor = UiPalette.Border;
    private int _cornerRadius = 10;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);
        BackColor = Color.Transparent;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set { _fillColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        using var path = UiGraphics.CreateRoundedRect(rect, _cornerRadius);
        using var fill = new SolidBrush(_fillColor);
        e.Graphics.FillPath(fill, path);

        if (_borderColor != Color.Transparent)
        {
            using var pen = new Pen(_borderColor, 1f);
            e.Graphics.DrawPath(pen, path);
        }
    }
}

internal class RoundedButton : Button
{
    private bool _hovered;
    private bool _pressed;
    private bool _isActive;

    public RoundedButton()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 8;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalBackColor { get; set; } = UiPalette.SubtleCardBg;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverBackColor { get; set; } = Color.FromArgb(241, 245, 249);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveBackColor { get; set; } = UiPalette.Primary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = UiPalette.InputBorder;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalForeColor { get; set; } = UiPalette.TextPrimary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveForeColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public UiIconKind IconKind { get; set; } = UiIconKind.None;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool AlignLeft { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActive
    {
        get => _isActive;
        set { _isActive = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        g.Clear(ResolveOpaqueParentColor(Parent));

        Color fill = _isActive
            ? ActiveBackColor
            : (_hovered || _pressed ? HoverBackColor : NormalBackColor);
        Color textColor = _isActive ? ActiveForeColor : NormalForeColor;
        Color border = _isActive ? Color.Transparent : BorderColor;

        if (!Enabled)
        {
            fill = ControlPaint.Light(fill, 0.35f);
            textColor = UiPalette.TextSecondary;
            border = UiPalette.Border;
        }

        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = UiGraphics.CreateRoundedRect(rect, CornerRadius);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);

        if (border != Color.Transparent)
        {
            using var pen = new Pen(border, 1f);
            g.DrawPath(pen, path);
        }

        const int iconSize = 15;
        const int gap = 8;
        bool hasIcon = IconKind != UiIconKind.None;
        bool hasText = !string.IsNullOrEmpty(Text);
        Size textSize = hasText ? TextRenderer.MeasureText(Text, Font) : Size.Empty;

        int contentWidth = (hasIcon ? iconSize : 0) + (hasIcon && hasText ? gap : 0) + textSize.Width;
        int startX = AlignLeft ? 14 : Math.Max(8, (Width - contentWidth) / 2);

        if (hasIcon)
        {
            var iconRect = new RectangleF(startX, (Height - iconSize) / 2f, iconSize, iconSize);
            UiGraphics.DrawIcon(g, IconKind, iconRect, textColor);
            startX += iconSize + gap;
        }

        if (hasText)
        {
            var textRect = new Rectangle(startX, 0, Math.Max(0, Width - startX - 8), Height);
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        if (Focused && ShowFocusCues)
        {
            ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -3, -3));
        }
    }

    private static Color ResolveOpaqueParentColor(Control? parent)
    {
        for (Control? cur = parent; cur is not null; cur = cur.Parent)
        {
            if (cur is RoundedPanel rp && rp.FillColor.A == 255)
            {
                return rp.FillColor;
            }

            if (cur.BackColor.A == 255)
            {
                return cur.BackColor;
            }
        }

        return UiPalette.CanvasBg;
    }
}

internal sealed class IconBox : Control
{
    public IconBox()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint,
            true);
        BackColor = Color.Transparent;
        Size = new Size(20, 20);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public UiIconKind IconKind { get; set; } = UiIconKind.None;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color IconColor { get; set; } = UiPalette.Primary;

    protected override void OnPaint(PaintEventArgs e)
    {
        int pad = 2;
        var rect = new RectangleF(pad, pad, Width - pad * 2, Height - pad * 2);
        UiGraphics.DrawIcon(e.Graphics, IconKind, rect, IconColor);
    }
}
