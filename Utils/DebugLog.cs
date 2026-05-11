using System;
using System.Diagnostics;

namespace LegacySymbolKeyboard.Utils
{
    internal class DebugLog
    {
        [Conditional("DEBUG")]
        public static void WriteLine(string msg)
        {
            Console.WriteLine(msg);
        }
    }
}
