using System;
using static LegacySymbolKeyboard.Native.NativeMethods;
using static LegacySymbolKeyboard.Native.Win32Consts;

namespace LegacySymbolKeyboard.Native.Utils
{
    /// <summary>
    /// 用於監聽輸入法變化事件的類別
    /// </summary>
    internal class IMENotify
    {
        private IntPtr winEventHook = IntPtr.Zero;
        private WinEventDelegate winEventProc;
        public event EventHandler IMEStatusChanged;

        /// <summary>
        /// CicMarshalWnd 的事件，只在 Windows 8 以上觸發
        /// <para>相關說明:</para>
        /// <para>事件常數從 SetWinEventHook 中發現</para>
        /// <para>無法從 Spy++ 視窗列表中找到，但可以從搜尋視窗功能查詢 hWnd 找到相關資訊</para>
        /// <para>事件常數為 0x7FFFFF30，當輸入法狀態改變（輸入法啟用、輸入法語言、輸入模式等）時會觸發</para>
        /// <para>目前只知道有發生變化，不確定具體的變化內容</para>
        /// </summary>
        private const uint EVENT_CICMARSHAL = 0x7FFFFF30;

        public void StartWatching()
        {
            if (winEventHook != IntPtr.Zero) return;
            winEventProc = new WinEventDelegate(WinEventProc);
            winEventHook = SetWinEventHook(
                EVENT_CICMARSHAL,
                EVENT_CICMARSHAL,
                IntPtr.Zero,
                winEventProc,
                0, 0,
                WINEVENT_OUTOFCONTEXT);
        }

        public void StopWatching()
        {
            if (winEventHook == IntPtr.Zero) return;
            UnhookWinEvent(winEventHook);
            winEventHook = IntPtr.Zero;
            winEventProc = null;
        }

        private void WinEventProc(IntPtr hWinEventHook, uint eventType, IntPtr hWnd, int idObject,
            int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            IMEStatusChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
