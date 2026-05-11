namespace LegacySymbolKeyboard.Native
{
    internal static class Win32Consts
    {
        // Window styles
        public const int WS_VISIBLE = 0x10000000;
        public const int WS_DLGFRAME = 0x00400000; // 邊框
        public const int WS_POPUP = unchecked((int)0x80000000);
        public const int WS_EX_TOPMOST = 0x00000008; // 置頂
        public const int WS_EX_NOACTIVATE = 0x08000000; // 視窗無法獲得焦點

        // Window messages
        public const int WM_WINDOWPOSCHANGING = 0x0046; // 視窗即將變更
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;

        // WindowPos flags
        public const int SWP_NOSIZE = 0x0001;
        public const int SWP_NOMOVE = 0x0002;

        // IME messages
        public const int WM_IME_CONTROL = 0x0283;

        // IME control commands
        public const int IMC_GETCONVERSIONMODE = 0x0001;
        public const int IMC_SETCONVERSIONMODE = 0x0002;
        public const int IMC_GETOPENSTATUS = 0x0005;

        // IME conversion modes
        public const int IME_CMODE_ALPHANUMERIC = 0x0000;
        public const int IME_CMODE_NATIVE = 0x0001; // 中日韓模式
        public const int IME_CMODE_SOFTKBD = 0x0080; // Windows 10 以下的系統需要額外加上這個 flag 才能切換 IME_CMODE_SYMBOL
        public const int IME_CMODE_NOCONVERSION = 0x0100;
        public const int IME_CMODE_SYMBOL = 0x0400;

        // Input types
        public const int INPUT_KEYBOARD = 1;
        public const int KEYEVENTF_KEYDOWN = 0x0000;
        public const int KEYEVENTF_KEYUP = 0x0002;

        // Windows events
        public const uint EVENT_OBJECT_DESTROY = 0x8001;
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;

        // Windows event hook flags
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002; // 忽略自身處理序的事件

        // Windows event object Id
        public const int OBJID_WINDOW = 0x00000000;

        // Hook types
        public const int WH_KEYBOARD_LL = 13;
    }
}
