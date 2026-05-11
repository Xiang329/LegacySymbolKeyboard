using System.Runtime.InteropServices;
using static LegacySymbolKeyboard.Native.NativeMethods;
using static LegacySymbolKeyboard.Native.Win32Consts;

namespace LegacySymbolKeyboard.Native.Utils
{
    /// <summary>
    /// 用於模擬鍵盤輸入的類別
    /// </summary>
    internal class InputSender
    {
        public static void SendKeyPress(int virtualKey)
        {
            INPUT[] inputs = new INPUT[2]; // 每個字元需要按下和釋放

            // Key Down
            inputs[0] = new INPUT
            {
                type = INPUT_KEYBOARD,
                union = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = (ushort)virtualKey,
                        dwFlags = KEYEVENTF_KEYDOWN
                    }
                }
            };

            // Key Up
            inputs[1] = new INPUT
            {
                type = INPUT_KEYBOARD,
                union = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = (ushort)virtualKey,
                        dwFlags = KEYEVENTF_KEYUP
                    }
                }
            };

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
        }
    }
}
