using LegacySymbolKeyboard.Utils;
using System;
using System.Windows.Forms;

namespace LegacySymbolKeyboard
{
    internal static class Program
    {
        private static readonly NotifyIcon trayIcon = new NotifyIcon();

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ApplicationExit += (sender, e) => HotKeyManager.UninstallHotKeyHook();
            HotKeyManager.InstallHotKeyHook();
            SetupTrayIcon();
            Application.Run();
        }

        private static void SetupTrayIcon()
        {
            var showSymbolkbdItem = new MenuItem("標點符號(&Y)", (sender, e) => ShowSymbolkbd())
            {
                DefaultItem = true
            };

            var toggleHotKeyItem = new MenuItem("快捷鍵(&H)", (sender, e) => ToggleSymbolkbdHotKey());
            var normalStartupItem = new MenuItem("一般使用者權限", (s, e) => EnableStartup(admin: false));
            var adminStartupItem = new MenuItem("系統管理員權限", (s, e) => EnableStartup(admin: true));
            var disableStartupItem = new MenuItem("停用", (s, e) => StartupManager.DisableStartup());

            var startupMenuItem = new MenuItem("開機啟動(&S)")
            {
                MenuItems = { normalStartupItem, adminStartupItem, disableStartupItem }
            };
            startupMenuItem.Popup += (s, e) => UpdateStartupMenuChecks();

            ContextMenu contextMenu = new ContextMenu();
            contextMenu.MenuItems.Add(showSymbolkbdItem);
            contextMenu.MenuItems.Add(toggleHotKeyItem);
            contextMenu.MenuItems.Add(startupMenuItem);
            contextMenu.MenuItems.Add("重新啟動(&R)", (sender, e) => Application.Restart());
            contextMenu.MenuItems.Add("-");
            contextMenu.MenuItems.Add("退出(&E)", (sender, e) => Application.Exit());
            contextMenu.Popup += (s, e) => UpdateContextMenuChecks();

            trayIcon.ContextMenu = contextMenu;
            trayIcon.Text = "標點符號鍵盤";
            trayIcon.Icon = Properties.Resources.kdb_icon;
            trayIcon.Visible = true;
        }

        private static void ShowSymbolkbd()
        {
            SymbolkbdForm.CloseMenuKeyboard();
            HotKeyManager.CloseAllHotKeyKeyboards();
            new SymbolkbdForm().Show();
        }

        private static void ToggleSymbolkbdHotKey()
        {
            if (HotKeyManager.IsHotKeyHookInstalled())
                HotKeyManager.UninstallHotKeyHook();
            else
                HotKeyManager.InstallHotKeyHook();

            trayIcon.ContextMenu.MenuItems[1].Checked = HotKeyManager.IsHotKeyHookInstalled();
        }

        private static void EnableStartup(bool admin)
        {
            bool result = StartupManager.EnableStartup(admin);
            if (!result)
            {
                MessageBox.Show(
                    "此操作需要系統管理員權限。\n\n請以系統管理員身分重新執行後再試。",
                    "操作失敗",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static void UpdateContextMenuChecks()
        {
            trayIcon.ContextMenu.MenuItems[1].Checked = HotKeyManager.IsHotKeyHookInstalled();
        }

        private static void UpdateStartupMenuChecks()
        {
            bool isStartupEnabled = StartupManager.IsStartupEnabled();
            bool isAdminEnabled = StartupManager.IsAdminEnabled();
            trayIcon.ContextMenu.MenuItems[2].MenuItems[0].Checked = isStartupEnabled && !isAdminEnabled;
            trayIcon.ContextMenu.MenuItems[2].MenuItems[1].Checked = isStartupEnabled && isAdminEnabled;
            trayIcon.ContextMenu.MenuItems[2].MenuItems[2].Checked = !isStartupEnabled;
        }
    }
}
