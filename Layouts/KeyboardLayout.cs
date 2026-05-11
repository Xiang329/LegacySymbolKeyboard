using LegacySymbolKeyboard.Models;
using LegacySymbolKeyboard.Native;
using System.Collections.Generic;
using System.Drawing;

namespace LegacySymbolKeyboard.Layouts
{
    internal class KeyboardLayout
    {
        public List<KeyDefinition> KeyDefs { get; } = new List<KeyDefinition>();
        private const int defaultKeyWidth = 28;
        private const int defaultKeyHeight = 27;
        private const int defaultKeyMargin = 1;
        private const int startX = 1;
        private const int startY = 18;

        #region 鍵位定義
        private static readonly KeyDefinition[] KeyRow1 = new KeyDefinition[]
        {
            new KeyDefinition("`", null, "€", VKCodes.VK_OEM_3),
            new KeyDefinition("1", null, "┌", VKCodes.VK_1),
            new KeyDefinition("2", null, "┬", VKCodes.VK_2),
            new KeyDefinition("3", null, "┐", VKCodes.VK_3),
            new KeyDefinition("4", null, "〝", VKCodes.VK_4),
            new KeyDefinition("5", null, "〞", VKCodes.VK_5),
            new KeyDefinition("6", null, "‘", VKCodes.VK_6),
            new KeyDefinition("7", null, "’", VKCodes.VK_7),
            new KeyDefinition("8", null, "“", VKCodes.VK_8),
            new KeyDefinition("9", null, "”", VKCodes.VK_9),
            new KeyDefinition("0", null, "『", VKCodes.VK_0),
            new KeyDefinition("-", null, "』", VKCodes.VK_OEM_MINUS),
            new KeyDefinition("=", null, "「", VKCodes.VK_OEM_PLUS),
            new KeyDefinition("\\", null, "」", VKCodes.VK_OEM_5),
            new KeyDefinition(null, "⟵", null, VKCodes.VK_BACK)
        };

        private static readonly KeyDefinition[] KeyRow2 = new KeyDefinition[]
        {
            new KeyDefinition(null, "Tab", null, VKCodes.VK_TAB, KeyType.Tab),
            new KeyDefinition("Q", null, "├", VKCodes.VK_Q),
            new KeyDefinition("W", null, "┼", VKCodes.VK_W),
            new KeyDefinition("E", null, "┤", VKCodes.VK_E),
            new KeyDefinition("R", null, "※", VKCodes.VK_R),
            new KeyDefinition("T", null, "〈", VKCodes.VK_T),
            new KeyDefinition("Y", null, "〉", VKCodes.VK_Y),
            new KeyDefinition("U", null, "《", VKCodes.VK_U),
            new KeyDefinition("I", null, "》", VKCodes.VK_I),
            new KeyDefinition("O", null, "【", VKCodes.VK_O),
            new KeyDefinition("P", null, "】", VKCodes.VK_P),
            new KeyDefinition("[", null, "﹝", VKCodes.VK_OEM_4),
            new KeyDefinition("]", null, "﹞", VKCodes.VK_OEM_6),
            new KeyDefinition(null, "Enter", null, VKCodes.VK_RETURN, KeyType.Enter)
        };

        private static readonly KeyDefinition[] KeyRow3 = new KeyDefinition[]
        {
            new KeyDefinition(null, "Caps", null, VKCodes.VK_CAPITAL, KeyType.Caps),
            new KeyDefinition("A", null, "└", VKCodes.VK_A),
            new KeyDefinition("S", null, "┴", VKCodes.VK_S),
            new KeyDefinition("D", null, "┘", VKCodes.VK_D),
            new KeyDefinition("F", null, "○", VKCodes.VK_F),
            new KeyDefinition("G", null, "●", VKCodes.VK_G),
            new KeyDefinition("H", null, "↑", VKCodes.VK_H),
            new KeyDefinition("J", null, "↓", VKCodes.VK_J),
            new KeyDefinition("K", null, "！", VKCodes.VK_K),
            new KeyDefinition("L", null, "：", VKCodes.VK_L),
            new KeyDefinition(";", null, "；", VKCodes.VK_OEM_1),
            new KeyDefinition("'", null, "、", VKCodes.VK_OEM_7)
        };

        private static readonly KeyDefinition[] KeyRow4 = new KeyDefinition[]
        {
            new KeyDefinition(null, "Shift", null, VKCodes.VK_LSHIFT, KeyType.Shift),
            new KeyDefinition("Z", null, "─", VKCodes.VK_Z),
            new KeyDefinition("X", null, "│", VKCodes.VK_X),
            new KeyDefinition("C", null, "◎", VKCodes.VK_C),
            new KeyDefinition("V", null, "§", VKCodes.VK_V),
            new KeyDefinition("B", null, "←", VKCodes.VK_B),
            new KeyDefinition("N", null, "→", VKCodes.VK_N),
            new KeyDefinition("M", null, "。", VKCodes.VK_M),
            new KeyDefinition(",", null, "，", VKCodes.VK_OEM_COMMA),
            new KeyDefinition(".", null, "‧", VKCodes.VK_OEM_PERIOD),
            new KeyDefinition("/", null, "？", VKCodes.VK_OEM_2),
            new KeyDefinition(null, "Shift", null, VKCodes.VK_RSHIFT, KeyType.Shift)
        };

        private static readonly KeyDefinition[] KeyRow5 = new KeyDefinition[]
        {
            new KeyDefinition(null, "Ctrl", null, VKCodes.VK_LCONTROL, KeyType.Ctrl),
            new KeyDefinition(null, "Esc", null, VKCodes.VK_ESCAPE, KeyType.Esc),
            new KeyDefinition(null, "Alt", null, VKCodes.VK_LMENU, KeyType.Alt),
            new KeyDefinition(null, "Space", null, VKCodes.VK_SPACE, KeyType.Space),
            new KeyDefinition(null, "Alt", null, VKCodes.VK_RMENU, KeyType.Alt),
            new KeyDefinition(null, null, null, 0, KeyType.Placeholder),
            new KeyDefinition(null, "Ctrl", null, VKCodes.VK_RCONTROL, KeyType.Ctrl)
        };

        private static readonly KeyDefinition[][] AllRows = new KeyDefinition[][]
        {
            KeyRow1,
            KeyRow2,
            KeyRow3,
            KeyRow4,
            KeyRow5
        };
        #endregion

        /// <summary>
        /// 建立鍵盤佈局
        /// </summary>
        public void CreateKeyboardLayout()
        {
            KeyDefs.Clear();
            int currentY = startY;

            foreach (var row in AllRows)
            {
                currentY = CreateKeyRow(row, startX, currentY);
            }
        }

        /// <summary>
        /// 建立每一行的鍵位，根據鍵位定義陣列計算每個鍵位的位置和大小，並將其加入鍵位列表中
        /// </summary>
        /// <param name="row">鍵位定義陣列</param>
        /// <param name="x">起始X座標</param>
        /// <param name="y">起始Y座標</param>
        /// <returns>下一行的Y座標</returns>
        private int CreateKeyRow(KeyDefinition[] row, int x, int y)
        {
            int currentX = x;

            foreach (var key in row)
            {
                Size size = GetKeySize(key.Type);
                var k = key;
                k.Rect = new Rectangle(currentX, y, size.Width, size.Height);
                KeyDefs.Add(k);
                currentX += size.Width + defaultKeyMargin;
            }
            return y + defaultKeyHeight + defaultKeyMargin;
        }

        /// <summary>
        /// 取得鍵位尺寸，根據鍵位類型返回對應的尺寸
        /// </summary>
        /// <param name="type">鍵位類型</param>
        /// <returns>鍵位尺寸</returns>
        private Size GetKeySize(KeyType type)
        {
            switch (type)
            {
                case KeyType.Tab:
                case KeyType.Ctrl:
                case KeyType.Alt:
                case KeyType.Esc:
                    return new Size((int)(defaultKeyWidth * 1.5) + 1, defaultKeyHeight);
                case KeyType.Caps:
                    return new Size(defaultKeyWidth * 2 + 1, defaultKeyHeight);
                case KeyType.Enter:
                    return new Size((int)(defaultKeyWidth * 1.5), defaultKeyHeight * 2 + 1);
                case KeyType.Shift:
                    return new Size((int)(defaultKeyWidth * 2.5) + 1, defaultKeyHeight);
                case KeyType.Space:
                    return new Size(defaultKeyWidth * 6 + 5, defaultKeyHeight);
                case KeyType.Placeholder:
                    return new Size((int)(defaultKeyWidth * 1.5) - 3, defaultKeyHeight);
                default:
                    return new Size(defaultKeyWidth, defaultKeyHeight);
            }
        }
    }
}
