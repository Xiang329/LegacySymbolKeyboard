using LegacySymbolKeyboard.Utils;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using static LegacySymbolKeyboard.Native.NativeMethods;
using static LegacySymbolKeyboard.Native.Win32Consts;

namespace LegacySymbolKeyboard.Native.Utils
{
    /// <summary>
    /// 用於管理輸入法相關功能的類別
    /// </summary>
    internal class IMEManager
    {
        /// <summary>
        /// 判斷前景視窗的鍵盤是否為繁體中文鍵盤
        /// <para>使用 IMEWnd 來取得鍵盤語言，應避免使用前景視窗句柄來呼叫 GetKeyboardLayout()</para>
        /// </summary>
        /// <returns>如果前景視窗的鍵盤為繁體中文鍵盤，則返回 true；否則返回 false</returns>
        public static bool IsChineseTraditionalKeyboardActive()
        {
            IntPtr imeWnd = GetForegroundWindowIMEWnd();
            if (imeWnd == IntPtr.Zero) return false;
            return GetKeyboardLanguageId(imeWnd) == 0x0404;
        }

        /// <summary>
        /// 取得前景視窗的鍵盤語言
        /// </summary>
        /// <param name="hWnd">前景視窗的句柄</param>
        /// <returns>前景視窗的鍵盤語言 ID</returns>
        private static int GetKeyboardLanguageId(IntPtr hWnd)
        {
            uint threadId = GetWindowThreadProcessId(hWnd, out _);
            IntPtr hkl = GetKeyboardLayout(threadId);
            return hkl.ToInt32() & 0xFFFF;
        }

        /// <summary>
        /// 判斷當前輸入法的原生模式是否已啟用
        /// </summary>
        /// <returns>如果當前輸入法的原生模式已啟用，則返回 true；否則返回 false</returns>
        public static bool IsIMENativeModeActive()
        {
            return CheckIMEMode(IsNativeMode);
        }

        /// <summary>
        /// 判斷當前輸入法的符號模式是否已啟用
        /// </summary>
        /// <returns>如果當前輸入法的符號模式已啟用，則返回 true；否則返回 false</returns>
        public static bool IsIMESymbolModeActive()
        {
            return CheckIMEMode(IsSymbolMode);
        }

        /// <summary>
        /// 判斷輸入法的是否為原生模式
        /// </summary>
        /// <param name="openStatus">輸入法的開啟狀態</param>
        /// <param name="conversionMode">輸入法的轉換模式</param>
        /// <returns>如果輸入法的為原生模式，則返回 true；否則返回 false</returns>
        private static bool IsNativeMode(IntPtr openStatus, IntPtr conversionMode)
        {
            return openStatus.ToInt32() == 1 &&
                // 避免異常值(0xFFFF、0xFFBB)，已知在切換視窗或於其他視窗操作時，可能會觸發
                (conversionMode.ToInt32() & IME_CMODE_NOCONVERSION) == 0 &&
                (conversionMode.ToInt32() & IME_CMODE_NATIVE) != 0;
        }

        /// <summary>
        /// 判斷輸入法的是否為符號模式
        /// </summary>
        /// <param name="openStatus">輸入法的開啟狀態</param>
        /// <param name="conversionMode">輸入法的轉換模式</param>
        /// <returns>如果輸入法的為符號模式，則返回 true；否則返回 false</returns>
        private static bool IsSymbolMode(IntPtr openStatus, IntPtr conversionMode)
        {
            return IsNativeMode(openStatus, conversionMode) &&
                   (conversionMode.ToInt32() & IME_CMODE_SYMBOL) != 0;
        }

        /// <summary>
        /// 檢查當前輸入法的模式是否符合指定的模式檢查函數
        /// </summary>
        /// <param name="modeChecker">模式檢查函數</param>
        /// <returns>如果當前輸入法的模式符合指定的模式檢查函數，則返回 true；否則返回 false</returns>
        private static bool CheckIMEMode(Func<IntPtr, IntPtr, bool> modeChecker)
        {
            IntPtr imeWnd = GetForegroundWindowIMEWnd();
            if (imeWnd == IntPtr.Zero) return false;

            IntPtr openStatus = GetOpenStatus(imeWnd);
            if (openStatus == IntPtr.Zero) return false;

            IntPtr conversionMode = GetConversionMode(imeWnd);
            return modeChecker(openStatus, conversionMode);
        }

        /// <summary>
        /// 將前景視窗從符號模式退出，並恢復到原本的模式
        /// <para>相關說明:</para>
        /// <para>如果原本是原生模式，則將模式恢復為原生模式</para>
        /// <para>如果原本是英文模式，則先切換原生模式，再切換回英文模式</para>
        /// <para>手動切換為英文模式下，再切換到英文模式無法退出符號模式</para>
        /// <para>因此需要先切換到原生模式再切換回英文模式</para>
        /// </summary>
        public static void ExitIMESymbolMode()
        {
            IntPtr imeWnd = GetForegroundWindowIMEWnd();
            if (imeWnd == IntPtr.Zero) return;

            IntPtr openStatus = GetOpenStatus(imeWnd);
            if (openStatus == IntPtr.Zero) return;

            IntPtr conversionMode = GetConversionMode(imeWnd);
            SetConversionMode(imeWnd, IME_CMODE_NATIVE);

            // 如果不是原生模式，則再切換回英文模式
            if (!IsNativeMode(openStatus, conversionMode))
            {
                SetConversionMode(imeWnd, IME_CMODE_ALPHANUMERIC);
            }
        }

        /// <summary>
        /// 設定前景視窗的輸入法模式
        /// <para>相關說明:</para>
        /// <para>Windows 8 以下系統，設定 IME_CMODE_SYMBOL 會顯示符號鍵盤</para>
        /// <para>Windows 10 微軟注音，設定 IME_CMODE_SYMBOL 會顯示輸入法整合器</para>
        /// <para>Windows 11 舊版微軟注音，設定 IME_CMODE_SYMBOL 會顯示輸入法整合器</para>
        /// <para>Windows 11 新版微軟注音，設定 IME_CMODE_SYMBOL 不會顯示任何視窗</para>
        /// </summary>
        public static void SetIMEConversionMode(int conversionMode)
        {
            IntPtr imeWnd = GetForegroundWindowIMEWnd();
            if (imeWnd == IntPtr.Zero) return;

            if (conversionMode == IME_CMODE_ALPHANUMERIC || conversionMode == IME_CMODE_NATIVE)
            {
                SetConversionMode(imeWnd, conversionMode);
            }
            else
            {
                IntPtr currentMode = GetConversionMode(imeWnd);
                if (currentMode == IntPtr.Zero) return;

                // Windows 10 以下的系統，如果要切換到符號模式，需加上 IME_CMODE_SOFTKBD
                if (conversionMode == IME_CMODE_SYMBOL &&
                    WinVersion.IsWindows10OrEarlier())
                {
                    conversionMode |= IME_CMODE_SOFTKBD;
                    DebugLog.WriteLine("Added IME_CMODE_SOFTKBD flag");
                }

                SetConversionMode(imeWnd, currentMode.ToInt32() | conversionMode);
            }
        }

        /// <summary>
        /// 取得前景視窗的輸入法開啟狀態
        /// </summary>
        /// <param name="imeWnd">輸入法視窗的句柄</param>
        /// <returns>輸入法的開啟狀態</returns>
        private static IntPtr GetOpenStatus(IntPtr imeWnd)
        {
            return SendMessage(
                imeWnd,
                WM_IME_CONTROL,
                (IntPtr)IMC_GETOPENSTATUS,
                IntPtr.Zero);
        }

        /// <summary>
        /// 取得前景視窗的輸入法轉換模式
        /// </summary>
        /// <param name="imeWnd">輸入法視窗的句柄</param>
        /// <returns>輸入法的轉換模式</returns>
        private static IntPtr GetConversionMode(IntPtr imeWnd)
        {
            return SendMessage(
                imeWnd,
                WM_IME_CONTROL,
                (IntPtr)IMC_GETCONVERSIONMODE,
                IntPtr.Zero);
        }

        /// <summary>
        /// 設定前景視窗的輸入法轉換模式
        /// </summary>
        /// <param name="imeWnd">輸入法視窗的句柄</param>
        /// <param name="conversionMode">輸入法的轉換模式</param>
        /// <returns>設定結果</returns>
        private static IntPtr SetConversionMode(IntPtr imeWnd, int conversionMode)
        {
            DebugLog.WriteLine($"Set IME conversion mode to 0x{conversionMode:X}");
            return SendMessage(
                imeWnd,
                WM_IME_CONTROL,
                (IntPtr)IMC_SETCONVERSIONMODE,
                (IntPtr)conversionMode);
        }

        /// <summary>
        /// 取得前景視窗的所有 IME 視窗句柄(包含非桌面視窗)
        /// <para>相關說明:</para>
        /// <para>1.關於 EnumWindows() 搭配 GetWindow()</para>
        /// <para>EnumWindows() 只能列舉桌面視窗，因此無法列舉所有 IMEWnd</para>
        /// <para>GetWindow() 無法對非桌面視窗的 IMEWnd 使用，回傳結果為 0</para>
        /// <para>2.關於 FindWindowEx() 搭配 GetParent()</para>
        /// <para>FindWindowEx() 可以透過迴圈列舉所有 IMEWnd</para>
        /// <para>GetParent() 可以對所有 IMEWnd 使用，因此可取得擁有者視窗句柄</para>
        /// <para>參考:</para>
        /// <para><see href="https://stackoverflow.com/a/38208764"></see></para>
        /// </summary>
        /// <param name="rootHwnd">前景視窗的視窗句柄</param>
        /// <returns>前景視窗的所有 IME 視窗句柄列表</returns>
        private static List<IntPtr> GetForegroundWindowIMEWndList(IntPtr rootHwnd)
        {
            List<IntPtr> result = new List<IntPtr>();
            IntPtr hWndChild = IntPtr.Zero;

            while (true)
            {
                hWndChild = FindWindowEx(IntPtr.Zero, hWndChild, "IME", null);
                if (hWndChild == IntPtr.Zero) break;
                IntPtr ownerHwnd = GetParent(hWndChild);
                if (ownerHwnd == rootHwnd)
                {
                    result.Add(hWndChild);
                }
            }
            return result;
        }

        /// <summary>
        /// 取得前景視窗的 IME 視窗句柄，此方法用來取代 ImmGetDefaultIMEWnd()
        /// <para>如果只有一個 IMEWnd，則直接使用該 IMEWnd</para>
        /// <para>否則使用與焦點視窗相同執行緒的 IMEWnd</para>
        /// </summary>
        /// <returns>前景視窗的 IME 視窗句柄</returns>
        public static IntPtr GetForegroundWindowIMEWnd()
        {
            DebugLog.WriteLine($"Call GetForegroundWindowIMEWnd <- {new System.Diagnostics.StackTrace().GetFrame(1).GetMethod().Name} <- {new System.Diagnostics.StackTrace().GetFrame(2).GetMethod().Name}");

            IntPtr result = IntPtr.Zero;
            IntPtr rootHwnd = GetForegroundWindow();
            if (rootHwnd == IntPtr.Zero) return result;

            // 取得前景視窗的所有 IMEWnd
            List<IntPtr> imeWnds = GetForegroundWindowIMEWndList(rootHwnd);
            if (imeWnds.Count == 0) return result;

            // 如果有多個 IMEWnd，則取與焦點視窗相同執行緒的 IMEWnd
            if (imeWnds.Count > 1)
            {
                var rootThread = GetWindowThreadProcessId(rootHwnd, out _);

                // 延遲重試，避免切換視窗或其他操作導致 guiThreadInfo.hwndFocus 回傳 0 的情況
                for (int i = 0; i < 3; i++)
                {
                    GUITHREADINFO guiThreadInfo = new GUITHREADINFO();
                    guiThreadInfo.cbSize = Marshal.SizeOf<GUITHREADINFO>();
                    if (!GetGUIThreadInfo(rootThread, ref guiThreadInfo)) continue;

                    if (guiThreadInfo.hwndFocus == IntPtr.Zero)
                    {
                        Thread.Sleep(10);
                        DebugLog.WriteLine($"GetGUIThreadInfo reTry {i + 1}...");
                        continue;
                    }

                    var guiThread = GetWindowThreadProcessId(guiThreadInfo.hwndFocus, out _);
                    foreach (var imeWnd in imeWnds)
                    {
                        var imeThread = GetWindowThreadProcessId(imeWnd, out _);

                        if (guiThread == imeThread)
                        {
                            result = imeWnd;
                            break;
                        }
                    }
                    if (result != IntPtr.Zero) break;
                }
            }
            else
            {
                // 如果只有一個 IMEWnd，則直接使用該 IMEWnd
                result = imeWnds[0];
            }
            return result;
        }
    }
}
