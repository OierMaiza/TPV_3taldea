using System.Runtime.InteropServices;

namespace TPV.Zerbitzuak
{
    /// <summary>Erabiltzailea zenbat denbora daraman ezer ukitu gabe (sagua, ukimena edo teklatua).</summary>
    internal static class Jarduera
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        public static TimeSpan GeldirikDenbora()
        {
            var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() };
            if (!GetLastInputInfo(ref info))
                return TimeSpan.Zero;
            uint orain = unchecked((uint)Environment.TickCount);
            return TimeSpan.FromMilliseconds(unchecked(orain - info.dwTime));
        }
    }
}
