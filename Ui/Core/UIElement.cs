using System.Drawing;
using System.Windows.Forms;

namespace LegacySymbolKeyboard.UI.Core
{
    internal abstract class UIElement
    {
        public Rectangle Bounds { get; set; }
        public bool MouseIsPressed { get; set; }

        public event MouseEventHandler MouseMove;

        public event MouseEventHandler MouseDown;

        public event MouseEventHandler MouseUp;

        public event MouseEventHandler MouseClick;

        public virtual void OnMouseMove(MouseEventArgs e) => MouseMove?.Invoke(this, e);

        public virtual void OnMouseDown(MouseEventArgs e) => MouseDown?.Invoke(this, e);

        public virtual void OnMouseUp(MouseEventArgs e) => MouseUp?.Invoke(this, e);

        public virtual void OnMouseClick(MouseEventArgs e) => MouseClick?.Invoke(this, e);

        public virtual bool HitTest(Point p) => Bounds.Contains(p);

        public abstract void Draw(Graphics g);
    }
}
