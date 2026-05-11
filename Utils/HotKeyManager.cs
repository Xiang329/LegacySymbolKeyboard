using LegacySymbolKeyboard.Native;
using LegacySymbolKeyboard.Native.Utils;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static LegacySymbolKeyboard.Native.NativeMethods;
using static LegacySymbolKeyboard.Native.Win32Consts;

namespace LegacySymbolKeyboard.Utils
{
    internal class HotKeyManager
    {
        // 紀錄已建立的符號鍵盤實例，key 是目標視窗的句柄，value 是符號鍵盤視窗的實例
        private static readonly Dictionary<IntPtr, SymbolkbdForm> activeKeyboards = new Dictionary<IntPtr, SymbolkbdForm>();

        // 監聽全局鍵盤事件
        private static IntPtr hookId = IntPtr.Zero;
        private static HookProc hookProc;
        private static bool isHotKeyHandled = false;

        public static void InstallHotKeyHook()
        {
            if (hookId != IntPtr.Zero) return;
            hookProc = HookCallback;
            hookId = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, IntPtr.Zero, 0);
        }

        public static void UninstallHotKeyHook()
        {
            if (hookId == IntPtr.Zero) return;
            UnhookWindowsHookEx(hookId);
            hookId = IntPtr.Zero;
            hookProc = null;
        }

        public static bool IsHotKeyHookInstalled()
        {
            return hookId != IntPtr.Zero;
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                if (wParam == (IntPtr)WM_KEYDOWN && vkCode == VKCodes.VK_OEM_COMMA)
                {
                    // 檢查是否同時按下 Ctrl 和 Alt 鍵
                    if ((GetAsyncKeyState(VKCodes.VK_CONTROL) & 0x8000) != 0 &&
                        (GetAsyncKeyState(VKCodes.VK_MENU) & 0x8000) != 0)
                    {
                        DebugLog.WriteLine("Hotkey Ctrl + Alt + , detected");
                        if (isHotKeyHandled ||
                            !IMEManager.IsChineseTraditionalKeyboardActive() ||
                            !IMEManager.IsIMENativeModeActive())
                            return (IntPtr)1;

                        ToggleForForegroundWindow();
                        isHotKeyHandled = true;
                        return (IntPtr)1; // 攔截按鍵事件，不傳遞給其他應用程式
                    }
                }
                else if (wParam == (IntPtr)WM_KEYUP && vkCode == VKCodes.VK_OEM_COMMA)
                {
                    isHotKeyHandled = false;
                }
            }
            return CallNextHookEx(hookId, nCode, wParam, lParam); // 允許按鍵事件繼續傳遞給其他應用程式
        }

        /// <summary>
        /// 切換前景視窗的符號鍵盤顯示狀態，如果已經存在則關閉，否則創建並顯示
        /// </summary>
        private static void ToggleForForegroundWindow()
        {
            SymbolkbdForm.CloseMenuKeyboard();

            IntPtr rootHwnd = GetForegroundWindow();
            if (rootHwnd == IntPtr.Zero) return;

            if (!activeKeyboards.TryGetValue(rootHwnd, out SymbolkbdForm form) || form.IsDisposed)
            {
                form = new SymbolkbdForm(rootHwnd);
                form.FormClosed += (sender, e) =>
                {
                    if (activeKeyboards.TryGetValue(rootHwnd, out var cached) && ReferenceEquals(cached, sender))
                    {
                        activeKeyboards.Remove(rootHwnd);
                    }
                };
                activeKeyboards[rootHwnd] = form;
            }

            if (form.Visible)
            {
                form.Close();
            }
            else
            {
                form.Show();
            }
        }


        /// <summary>
        /// 關閉所有已開啟的符號鍵盤視窗
        /// </summary>
        public static void CloseAllHotKeyKeyboards()
        {
            if (activeKeyboards.Count == 0) return;

            var forms = new List<SymbolkbdForm>(activeKeyboards.Values);
            foreach (var form in forms)
            {
                if (form == null || form.IsDisposed) continue;
                form.Close();
            }
        }
    }
}
