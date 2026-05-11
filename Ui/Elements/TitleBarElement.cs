using LegacySymbolKeyboard.UI.Core;
using System.Drawing;
using System.Windows.Forms;

namespace LegacySymbolKeyboard.UI.Elements
{
    internal class TitleBarElement : UIElement
    {
        public override void Draw(Graphics g)
        {
            Rectangle bounds = base.Bounds;
            var titleBarRect = new Rectangle(bounds.X, bounds.Height / 2 - 3, bounds.Width, 3);
            ControlPaint.DrawBorder3D(g, titleBarRect, Border3DStyle.RaisedInner);
        }
    }
}
