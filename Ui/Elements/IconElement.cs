using LegacySymbolKeyboard.UI.Core;
using System.Drawing;

namespace LegacySymbolKeyboard.UI.Elements
{
    internal class IconElement : UIElement
    {
        public Icon Icon { get; set; }
        public int IconSize { get; set; } = 16;

        public override void Draw(Graphics g)
        {
            Rectangle bounds = base.Bounds;
            int centerX = bounds.X + (bounds.Width - IconSize) / 2;
            int centerY = bounds.Y + (bounds.Height - IconSize) / 2;
            using (Icon newIcon = new Icon(Icon, IconSize, IconSize))
            {
                g.DrawIcon(newIcon, centerX, centerY);
            }
        }
    }
}
