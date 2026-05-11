using LegacySymbolKeyboard.UI.Core;
using System.Drawing;
using System.Windows.Forms;

namespace LegacySymbolKeyboard.UI.Elements
{
    internal class ButtonElement : UIElement
    {
        public string TopLeftText { get; set; }
        public string CenterText { get; set; }
        public string BottomRightText { get; set; }
        public int VirtualKeyCode { get; set; }
        public Font CenterFont { get; set; }

        public override void Draw(Graphics g)
        {
            Rectangle bounds = base.Bounds;
            int offset = base.MouseIsPressed ? 2 : 0;

            // 建立縮放後字體，防止文字在高DPI下被放大
            float scale = g.DpiX / 96f;
            Font defaultFont = SystemFonts.DefaultFont;
            Font defaultFontScaled = new Font(defaultFont.FontFamily, 9f / scale);
            Font centerFontScaled = CenterFont == null
                ? defaultFontScaled :
                new Font(CenterFont.FontFamily, CenterFont.Size / scale, CenterFont.Style);

            // 左上文字
            if (!string.IsNullOrEmpty(TopLeftText))
            {
                Rectangle rect = new Rectangle(
                    bounds.X + 1 + offset,
                    bounds.Y + 2 + offset,
                    bounds.Width,
                    bounds.Height);

                TextRenderer.DrawText(
                    g,
                    TopLeftText,
                    defaultFontScaled,
                    rect,
                    Color.Teal,
                    TextFormatFlags.Left |
                    TextFormatFlags.Top);
            }

            // 中間文字
            if (!string.IsNullOrEmpty(CenterText))
            {
                Rectangle rect = new Rectangle(
                    bounds.X + offset,
                    bounds.Y + offset,
                    bounds.Width,
                    bounds.Height);

                TextRenderer.DrawText(
                    g,
                    CenterText,
                    centerFontScaled,
                    rect,
                    Color.Black,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);
            }

            // 右下文字
            if (!string.IsNullOrEmpty(BottomRightText))
            {
                Rectangle rect = new Rectangle(
                    bounds.X + offset,
                    bounds.Y + offset,
                    bounds.Width + 1,
                    bounds.Height - 2);

                TextRenderer.DrawText(
                    g,
                    BottomRightText,
                    defaultFontScaled,
                    rect,
                    Color.Black,
                    TextFormatFlags.Right |
                    TextFormatFlags.Bottom);
            }

            ControlPaint.DrawBorder3D(g, bounds,
                base.MouseIsPressed ? Border3DStyle.SunkenOuter : Border3DStyle.RaisedInner);

            if (!ReferenceEquals(centerFontScaled, defaultFontScaled))
                centerFontScaled?.Dispose();
            defaultFontScaled?.Dispose();
        }
    }
}
