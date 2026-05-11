using System.Drawing;

namespace LegacySymbolKeyboard.Models
{
    internal struct KeyDefinition
    {
        public string TopLeftText;
        public string CenterText;
        public string BottomRightText;
        public ushort VirtualKeyCode;
        public KeyType Type;
        public Rectangle Rect;

        public bool CanDraw => Type != KeyType.Placeholder;

        public KeyDefinition(string topLeftText, string centerText, string bottomRightText, ushort virtualKeyCode, KeyType type = KeyType.Normal)
        {
            TopLeftText = topLeftText;
            CenterText = centerText;
            BottomRightText = bottomRightText;
            VirtualKeyCode = virtualKeyCode;
            Type = type;
            Rect = Rectangle.Empty;
        }
    }

    internal enum KeyType
    {
        Normal,
        Tab,
        Ctrl,
        Alt,
        Esc,
        Caps,
        Enter,
        Shift,
        Space,
        Placeholder
    }
}
