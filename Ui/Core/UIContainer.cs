using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace LegacySymbolKeyboard.UI.Core
{
    internal class UIContainer
    {
        public List<UIElement> Elements { get; } = new List<UIElement>();

        public UIElement HitTest(Point p)
        {
            foreach (var e in Elements)
            {
                if (e.HitTest(p)) return e;
            }
            return null;
        }

        public void Draw(Graphics g, bool debug = false)
        {
            // 取得剪裁矩形，避免元素過多而造成不必要的繪製，以提升效能
            Rectangle clipRect = Rectangle.Ceiling(g.ClipBounds);
            Draw(g, clipRect, debug);
        }

        public void Draw(Graphics g, Rectangle clipRect, bool debug = false)
        {
            foreach (var e in Elements)
            {
                // 如果元素邊界與剪裁矩形不相交，則跳過繪製該元素
                if (!e.Bounds.IntersectsWith(clipRect)) continue;

                e.Draw(g);

                if (!debug) continue;
                using (var pen = new Pen(Color.Red, 1) { DashStyle = DashStyle.Dash })
                {
                    var rect = e.Bounds;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    g.DrawRectangle(pen, rect);
                }
            }
        }
    }
}
