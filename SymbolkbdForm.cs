using LegacySymbolKeyboard.Layouts;
using LegacySymbolKeyboard.Native;
using LegacySymbolKeyboard.Native.Utils;
using LegacySymbolKeyboard.UI.Core;
using LegacySymbolKeyboard.UI.Elements;
using LegacySymbolKeyboard.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static LegacySymbolKeyboard.Native.NativeMethods;
using static LegacySymbolKeyboard.Native.Win32Consts;

namespace LegacySymbolKeyboard
{
    internal partial class SymbolkbdForm : Form
    {
        #region UI 相關
        private readonly KeyboardLayout keyboard = new KeyboardLayout(); // 鍵盤佈局
        private readonly UIContainer ui = new UIContainer(); // 管理所有 UI 元素的容器
        private UIElement pressedElement;

        private readonly Rectangle iconRc = new Rectangle(1, 0, 16, 16);
        private readonly Rectangle titleBarRc = new Rectangle(22, 0, 390, 16);
        private readonly Rectangle closeBtnRc = new Rectangle(417, 0, 18, 16);
        #endregion

        #region 鍵盤、視窗狀態管理
        // 拖曳視窗
        private Point origMouseLoc;
        private bool isWindowMoving = false;

        // 監聽前景視窗變化事件
        private IntPtr targetHwnd = IntPtr.Zero;
        private IntPtr winEventHookForeground = IntPtr.Zero;
        private WinEventDelegate winEventProcForeground;

        // 監聽視窗關閉事件
        private IntPtr winEventHookDestroy = IntPtr.Zero;
        private WinEventDelegate winEventProcDestroy;

        // 監聽全局鍵盤事件
        private HookProc hookProc;
        private IntPtr hookId = IntPtr.Zero;

        // 監聽 IME 狀態變化
        private IMENotify imeNotify = new IMENotify();

        // 選單開啟的符號鍵盤實例
        private static SymbolkbdForm menuKeyboardInstance = null;

        // 紀錄視窗最後位置
        private static readonly Dictionary<IntPtr, Point> lastLocation = new Dictionary<IntPtr, Point>();
        #endregion

        public SymbolkbdForm()
        {
            InitializeForm();
            menuKeyboardInstance = this;
            this.FormClosed += (sender, e) => menuKeyboardInstance = null;
        }

        public SymbolkbdForm(IntPtr hWnd)
        {
            InitializeForm();
            InstallKeyHook();
            InstallWinEventHook();
            targetHwnd = hWnd;
            IMEManager.SetIMEConversionMode(IME_CMODE_SYMBOL);
        }

        private void InitializeForm()
        {
            InitializeComponent();
            InitializeElements();
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            RemoveInvalidHwnd();
            this.Load += SymbolkbdForm_Load;
            this.FormClosing += SymbolkbdForm_FormClosing;
        }

        private void InitializeComponent()
        {
            this.Text = "Symbol Keyboard";
            this.FormBorderStyle = FormBorderStyle.None;
            this.Font = new Font(Font.FontFamily, 9F, FontStyle.Regular);
            this.Size = new Size(444, 168);
            this.MaximumSize = new Size(444, 168);
            this.MinimumSize = new Size(444, 168);
            this.BackColor = SystemColors.Control;
            this.Icon = Properties.Resources.kdb_icon;
        }

        private void InitializeElements()
        {
            keyboard.CreateKeyboardLayout();
            BuildCaptionElements();
            BuildKeyboardElements();
        }

        /// <summary>
        /// 移除 lastLocation 中已不存在的視窗句柄
        /// </summary>
        private void RemoveInvalidHwnd()
        {
            if (lastLocation.Count == 0) return;

            var keys = new List<IntPtr>(lastLocation.Keys);
            foreach (var hWnd in keys)
            {
                if (!IsWindow(hWnd))
                {
                    lastLocation.Remove(hWnd);
                }
            }
        }

        private static bool IsTypingKey(int vkCode)
        {
            if ((vkCode >= VKCodes.VK_0 && vkCode <= VKCodes.VK_9) ||
                (vkCode >= VKCodes.VK_A && vkCode <= VKCodes.VK_Z))
                return true;
            switch ((ushort)vkCode)
            {
                case VKCodes.VK_OEM_1:
                case VKCodes.VK_OEM_PLUS:
                case VKCodes.VK_OEM_COMMA:
                case VKCodes.VK_OEM_MINUS:
                case VKCodes.VK_OEM_PERIOD:
                case VKCodes.VK_OEM_2:
                case VKCodes.VK_OEM_3:
                case VKCodes.VK_OEM_4:
                case VKCodes.VK_OEM_5:
                case VKCodes.VK_OEM_6:
                case VKCodes.VK_OEM_7:
                    return true;
                default:
                    return false;
            }
        }

        private static bool IsFuncKey(int vkCode)
        {
            switch ((ushort)vkCode)
            {
                case VKCodes.VK_BACK:
                case VKCodes.VK_TAB:
                case VKCodes.VK_ESCAPE:
                case VKCodes.VK_RETURN:
                case VKCodes.VK_SPACE:
                case VKCodes.VK_CAPITAL:
                case VKCodes.VK_LSHIFT:
                case VKCodes.VK_RSHIFT:
                case VKCodes.VK_LCONTROL:
                case VKCodes.VK_RCONTROL:
                case VKCodes.VK_LMENU:
                case VKCodes.VK_RMENU:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 關閉選單開啟的符號鍵盤視窗
        /// </summary>
        public static void CloseMenuKeyboard()
        {
            if (menuKeyboardInstance == null || menuKeyboardInstance.IsDisposed) return;

            if (menuKeyboardInstance.InvokeRequired)
            {
                menuKeyboardInstance.BeginInvoke((Action)(() => menuKeyboardInstance.Close()));
                return;
            }
            menuKeyboardInstance.Close();
        }

        /// <summary>
        /// 建立標題列元素，包括圖示、標題和關閉按鈕
        /// </summary>
        private void BuildCaptionElements()
        {
            var iconElement = new IconElement
            {
                Bounds = iconRc,
                Icon = this.Icon,
            };

            var titleBarElement = new TitleBarElement
            {
                Bounds = titleBarRc,
            };
            titleBarElement.MouseDown += TitleBarElement_MouseDown;
            titleBarElement.MouseMove += TitleBarElement_MouseMove;
            titleBarElement.MouseUp += TitleBarElement_MouseUp;

            var closeButton = new ButtonElement
            {
                Bounds = closeBtnRc,
                CenterText = "✕",
                CenterFont = new Font(Font.FontFamily, 12F, FontStyle.Bold),
            };
            closeButton.MouseClick += (s, e) => this.Close();

            ui.Elements.AddRange(new UIElement[] { iconElement, titleBarElement, closeButton });
        }

        /// <summary>
        /// 建立鍵盤按鍵元素，並為每個按鍵註冊點擊事件
        /// </summary>
        private void BuildKeyboardElements()
        {
            foreach (var keyDef in keyboard.KeyDefs)
            {
                if (!keyDef.CanDraw) continue;
                var btn = new ButtonElement
                {
                    Bounds = keyDef.Rect,
                    TopLeftText = keyDef.TopLeftText,
                    CenterText = keyDef.CenterText,
                    BottomRightText = keyDef.BottomRightText,
                    VirtualKeyCode = keyDef.VirtualKeyCode,
                };
                if (btn.VirtualKeyCode == VKCodes.VK_BACK)
                {
                    btn.CenterFont = new Font(Font.FontFamily, 16F, FontStyle.Bold);
                }
                btn.MouseClick += KeyButtonElement_MouseClick;

                ui.Elements.Add(btn);
            }
        }

        private void KeyButtonElement_MouseClick(object sender, MouseEventArgs e)
        {
            var btn = sender as ButtonElement;

            DebugLog.WriteLine($"Button clicked: VK={btn.VirtualKeyCode}");
            if (!IMEManager.IsChineseTraditionalKeyboardActive())
            {
                DebugLog.WriteLine("SymbolKeyboard is closing due to the keyboard being not Chinese Traditional.");
                this.Close();
                return;
            }

            if (IsTypingKey(btn.VirtualKeyCode))
            {
                IMEManager.SetIMEConversionMode(IME_CMODE_SYMBOL);
            }

            InputSender.SendKeyPress(btn.VirtualKeyCode);

            if (!IsFuncKey(btn.VirtualKeyCode) && targetHwnd != IntPtr.Zero)
            {
                DebugLog.WriteLine("SymbolKeyboard is closing due to a non-function key press.");
                this.Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ui.Draw(e.Graphics);
            //ui.Draw(e.Graphics, true);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            pressedElement = ui.HitTest(e.Location);
            if (pressedElement != null)
            {
                pressedElement.MouseIsPressed = true;
                Invalidate(pressedElement.Bounds);
                pressedElement.OnMouseDown(e);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;

            if (pressedElement != null)
            {
                pressedElement.MouseIsPressed = false;
                Invalidate(pressedElement.Bounds);

                pressedElement.OnMouseUp(e);
                bool inside = pressedElement.HitTest(e.Location);
                if (inside)
                    pressedElement.OnMouseClick(e);

                pressedElement = null;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // 游標懸停效果
            var hoverElement = ui.HitTest(e.Location);
            if (hoverElement != null && !isWindowMoving)
            {
                var newCursor = hoverElement is TitleBarElement ? Cursors.SizeAll : Cursors.Default;
                if (Cursor != newCursor)
                    Cursor = newCursor;
            }

            if (pressedElement != null)
            {
                bool inside = pressedElement.HitTest(e.Location);
                if (pressedElement.MouseIsPressed != inside)
                {
                    pressedElement.MouseIsPressed = inside;
                    Invalidate(pressedElement.Bounds);
                }
                pressedElement.OnMouseMove(e);
            }
        }

        private void InstallKeyHook()
        {
            if (hookId != IntPtr.Zero) return;
            hookProc = KeyboardHookCallback;
            hookId = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, IntPtr.Zero, 0);
        }

        private void UninstallKeyHook()
        {
            if (hookId == IntPtr.Zero) return;
            UnhookWindowsHookEx(hookId);
            hookId = IntPtr.Zero;
            hookProc = null;
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);

                // 如果按下的是 OEM 鍵、數字鍵或字母鍵，則關閉符號鍵盤
                if (IsTypingKey(vkCode))
                {
                    if (Visible && !IsDisposed)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            DebugLog.WriteLine("SymbolKeyboard is closing due to a key press.");
                            this.Close();
                        }));
                    }
                }
            }
            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        private void InstallWinEventHook()
        {
            // 監聽前景視窗變化事件
            if (winEventHookForeground != IntPtr.Zero) return;
            winEventProcForeground = new WinEventDelegate(WinEventProcForeground);
            winEventHookForeground = SetWinEventHook(
                EVENT_SYSTEM_FOREGROUND,
                EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero,
                winEventProcForeground,
                0, 0,
                WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);

            // 監聽視窗關閉事件
            if (winEventHookDestroy != IntPtr.Zero) return;
            winEventProcDestroy = new WinEventDelegate(WinEventProcDestroy);
            winEventHookDestroy = SetWinEventHook(
                EVENT_OBJECT_DESTROY,
                EVENT_OBJECT_DESTROY,
                IntPtr.Zero,
                winEventProcDestroy,
                0, 0,
                WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);

            // 監聽 IME 狀態變化事件
            imeNotify.StartWatching();
            imeNotify.IMEStatusChanged += (s, e) =>
            {
                if (targetHwnd == IntPtr.Zero) return;
                IntPtr rootHwnd = GetForegroundWindow();

                if (targetHwnd != rootHwnd) return;
                if (IMEManager.IsChineseTraditionalKeyboardActive())
                {
                    if (IMEManager.IsIMENativeModeActive())
                    {
                        if (IMEManager.IsIMESymbolModeActive())
                        {
                            this.Show();
                        }
                        else
                        {
                            DebugLog.WriteLine("SymbolKeyboard is closing due to IME symbol mode deactivation.");
                            this.Close();
                        }
                    }
                    else
                    {
                        this.Hide();
                    }
                }
                else
                {
                    DebugLog.WriteLine("SymbolKeyboard is closing due to the keyboard being not Chinese Traditional.");
                    this.Close();
                }
            };
        }

        private void UninstallWinEventHook()
        {
            if (winEventHookForeground == IntPtr.Zero) return;
            UnhookWinEvent(winEventHookForeground);
            winEventHookForeground = IntPtr.Zero;
            winEventProcForeground = null;

            if (winEventHookDestroy == IntPtr.Zero) return;
            UnhookWinEvent(winEventHookDestroy);
            winEventHookDestroy = IntPtr.Zero;
            winEventProcDestroy = null;

            imeNotify.StopWatching();
        }

        private void WinEventProcForeground(IntPtr hWinEventHook, uint eventType, IntPtr hWnd, int idObject,
            int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (hWnd == IntPtr.Zero || targetHwnd == IntPtr.Zero || idObject != OBJID_WINDOW) return;
            IntPtr rootHwnd = GetForegroundWindow();
            DebugLog.WriteLine($"Foreground window changed: {rootHwnd}, target: {targetHwnd}");

            // 如果前景視窗是目標視窗，則根據 IME 狀態決定是否顯示符號鍵盤
            if (rootHwnd == targetHwnd)
            {
                if (IMEManager.IsChineseTraditionalKeyboardActive())
                {
                    if (IMEManager.IsIMESymbolModeActive())
                    {
                        this.Show();
                    }
                    else
                    {
                        DebugLog.WriteLine("SymbolKeyboard is closing due to IME symbol mode deactivation.");
                        this.Close();
                    }
                }
                else
                {
                    DebugLog.WriteLine("SymbolKeyboard is closing due to the keyboard being not Chinese Traditional.");
                    this.Close();
                }
            }
            else
            {
                this.Hide();
            }
        }

        private void WinEventProcDestroy(IntPtr hWinEventHook, uint eventType, IntPtr hWnd, int idObject,
            int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (hWnd == IntPtr.Zero || targetHwnd == IntPtr.Zero || idObject != OBJID_WINDOW) return;

            // 如果目標視窗已經不存在，則關閉符號鍵盤
            if (hWnd == targetHwnd)
            {
                DebugLog.WriteLine("SymbolKeyboard is closing due to target window destruction.");
                this.Close();
            }
        }

        private void SymbolkbdForm_Load(object sender, EventArgs e)
        {
            // 視窗預設開啟位置
            if (lastLocation.TryGetValue(targetHwnd, out var location))
            {
                this.Location = location;
            }
            else
            {
                Rectangle workingArea = Screen.GetWorkingArea(this);
                this.Location = new Point(
                    workingArea.Right - this.Width,
                    workingArea.Bottom - this.Height
                );
            }
        }

        private void SymbolkbdForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (targetHwnd != IntPtr.Zero)
            {
                lastLocation[targetHwnd] = this.Location;
                UninstallKeyHook();
                UninstallWinEventHook();
                IMEManager.ExitIMESymbolMode();
            }
            DebugLog.WriteLine($"SymbolKeyboard is closing.");
        }

        private void TitleBarElement_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                origMouseLoc = e.Location;
                isWindowMoving = true;
            }
        }

        private void TitleBarElement_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isWindowMoving = false;
            }
        }

        private void TitleBarElement_MouseMove(object sender, MouseEventArgs e)
        {
            if (isWindowMoving)
            {
                Rectangle screenArea = Screen.FromControl(this).WorkingArea;
                int newLeft = Left + e.Location.X - origMouseLoc.X;
                int newTop = Top + e.Location.Y - origMouseLoc.Y;

                // 防止視窗超出螢幕 X 軸
                if (newLeft < screenArea.Left)
                    newLeft = screenArea.Left;

                if (newLeft + Width > screenArea.Right)
                    newLeft = screenArea.Right - Width;

                // 防止視窗超出螢幕 Y 軸
                if (newTop < screenArea.Top)
                    newTop = screenArea.Top;

                if (newTop + Height > screenArea.Bottom)
                    newTop = screenArea.Bottom - Height;

                Left = newLeft;
                Top = newTop;
            }
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.Style = WS_DLGFRAME | WS_VISIBLE | WS_POPUP;
                cp.ExStyle = WS_EX_NOACTIVATE | WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            // 防止無邊框視窗最大化、最小化
            if (m.Msg == WM_WINDOWPOSCHANGING)
            {
                WINDOWPOS pos = Marshal.PtrToStructure<WINDOWPOS>(m.LParam);
                if (pos.cx != this.MaximumSize.Width || pos.cy != this.MaximumSize.Height)
                {
                    pos.flags |= SWP_NOMOVE | SWP_NOSIZE;
                    Marshal.StructureToPtr(pos, m.LParam, true);

                    // 防止視窗被最大化、最小化、凍結
                    if (this.WindowState != FormWindowState.Normal)
                    {
                        this.WindowState = FormWindowState.Normal;
                    }
                    return;
                }
            }
            base.WndProc(ref m);
        }
    }
}
