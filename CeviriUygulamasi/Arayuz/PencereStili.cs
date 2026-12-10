using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace CeviriUygulamasi.Arayuz
{
    internal static class PencereStili
    {
        private const int BaslikRengiOzelligi = 35;
        private const int KoseOzelligi = 33;
        private const int YuvarlakKose = 2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);

        public static void Uygula(IntPtr pencere, Color baslikRengi)
        {
            try
            {
                int renk = baslikRengi.R | (baslikRengi.G << 8) | (baslikRengi.B << 16);
                DwmSetWindowAttribute(pencere, BaslikRengiOzelligi, ref renk, sizeof(int));

                int kose = YuvarlakKose;
                DwmSetWindowAttribute(pencere, KoseOzelligi, ref kose, sizeof(int));
            }
            catch (DllNotFoundException)
            {
            }
            catch (EntryPointNotFoundException)
            {
            }
        }
    }
}
