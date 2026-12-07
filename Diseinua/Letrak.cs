using System.Drawing.Text;

namespace TPV.Diseinua
{
    public enum LetraMota
    {
        Titulua,      // H1 · Fraunces Bold 700 (edo Georgia Bold)
        Azpititulua,  // H2 · Fraunces SemiBold 600 (edo Georgia Bold)
        Testua,       // Inter: Regular 400 edo, "lodia" bada, SemiBold 600 (edo Segoe UI / Segoe UI Semibold)
        Ikonoa        // Segoe Fluent Icons / Segoe MDL2 Assets
    }

    /// <summary>
    /// Estilo-gidako (V2) letrak: Fraunces izenburuetarako, Inter beste guztirako.
    /// Kargatzen ez badira: Georgia eta system-ui (Windowsen, Segoe UI).
    /// Gidak ez du letra lodi "Bold"-ik Interrentzat: botoiak, etiketak eta H3 SemiBold 600 dira.
    /// Tamainak pixeletan ematen dira, pantailaren tamainaren arabera kalkulatzeko.
    /// </summary>
    internal static class Letrak
    {
        /// <summary>Gidako gutxieneko testu-tamaina (oharrak · 14 px).</summary>
        public const float GutxienekoTamaina = 14f;

        private static readonly HashSet<string> Instalatuak = LortuInstalatuak();

        public static readonly string TituluFamilia = Instalatuak.Contains("Fraunces") ? "Fraunces" : "Georgia";
        public static readonly string TestuFamilia = Instalatuak.Contains("Inter") ? "Inter" : "Segoe UI";
        public static readonly string IkonoFamilia = Instalatuak.Contains("Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

        // SemiBold 600: Windowsek letra-tipo estatikoak familia bereizi gisa instalatzen ditu ("Inter SemiBold"...).
        private static readonly string? TituluErdiLodia = Lehena("Fraunces SemiBold", "Fraunces 72pt SemiBold");
        private static readonly string? TestuErdiLodia = TestuFamilia == "Inter"
            ? Lehena("Inter SemiBold", "Inter Semi Bold")
            : Lehena("Segoe UI Semibold");

        // Segoe MDL2 / Fluent ikonoak (gidak Lucide eskatzen du; WinForms-en oraingoz Segoe erabiltzen da)
        public const string IkAtzera = "";
        public const string IkAurrera = "";
        public const string IkEzabatu = "";
        public const string IkOndo = "";
        public const string IkGiltza = "";
        public const string IkAbisua = "";
        public const string IkErlojua = "";

        /// <summary>Mota eta lodiera bakoitzari dagokion familia eta estiloa.</summary>
        public static (string Familia, FontStyle Estiloa) Aukeratu(LetraMota mota, bool lodia)
        {
            return mota switch
            {
                LetraMota.Ikonoa => (IkonoFamilia, FontStyle.Regular),
                LetraMota.Titulua => (TituluFamilia, FontStyle.Bold),
                LetraMota.Azpititulua when TituluErdiLodia is { } f => (f, FontStyle.Regular),
                LetraMota.Azpititulua => (TituluFamilia, FontStyle.Bold),
                _ when !lodia => (TestuFamilia, FontStyle.Regular),
                _ when TestuErdiLodia is { } f => (f, FontStyle.Regular),
                _ => (TestuFamilia, FontStyle.Bold)
            };
        }

        public static Font Sortu(LetraMota mota, float pixelak, bool lodia)
        {
            pixelak = Math.Max(6f, pixelak);
            var (familia, estiloa) = Aukeratu(mota, lodia);
            return new Font(familia, pixelak, estiloa, GraphicsUnit.Pixel);
        }

        private static string? Lehena(params string[] izenak) => izenak.FirstOrDefault(Instalatuak.Contains);

        private static HashSet<string> LortuInstalatuak()
        {
            using var bilduma = new InstalledFontCollection();
            return new HashSet<string>(bilduma.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
        }
    }
}
