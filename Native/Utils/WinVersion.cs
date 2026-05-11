using System.Runtime.InteropServices;
using static LegacySymbolKeyboard.Native.NativeMethods;

namespace LegacySymbolKeyboard.Native.Utils
{
    /// <summary>
    /// 用於取得 Windows 版本的類別
    /// <para>使用 RtlGetVersion API 來取得 Windows 版本，不需要 app.manifest</para>
    /// <para>參考:</para>
    /// <para><see href="https://stackoverflow.com/a/39173324"/></para>
    /// </summary>
    internal class WinVersion
    {
        /// <summary>
        /// 取得 Windows 的組建版本
        /// </summary>
        /// <returns>Windows 的組建版本</returns>
        private static int GetBuildNumber()
        {
            OSVERSIONINFO osVersionInfo = new OSVERSIONINFO { dwOSVersionInfoSize = (uint)Marshal.SizeOf<OSVERSIONINFO>() };
            RtlGetVersion(ref osVersionInfo);
            return (int)osVersionInfo.dwBuildNumber;
        }

        /// <summary>
        /// 判斷 Windows 是否為 Windows 10 或更早版本
        /// </summary>
        /// <returns>如果是 Windows 10 或更早版本，則返回 true；否則返回 false</returns>
        public static bool IsWindows10OrEarlier()
        {
            return 19045 >= GetBuildNumber();
        }
    }
}
