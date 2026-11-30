using System.Drawing.Text;

namespace TPV.Diseinua
{
    public enum LetraMota
    {
        Titulua,   // Fraunces (edo Georgia)
        Testua,    // Inter (edo Segoe UI)
        Ikonoa     // Segoe MDL2 Assets
    }

    /// <summary>
    /// Estilo-gidako letrak. Fraunces edo Inter instalatuta ez badaude, Georgia eta Segoe UI erabiltzen dira.
    /// Tamainak pixeletan ematen dira, pantailaren tamainaren arabera kalkulatzeko.
    /// </summary>
    internal static class Letrak
    {
        private static readonly HashSet<string> Instalatuak = LortuInstalatuak();

        public static readonly string TituluFamilia = Instalatuak.Contains("Fraunces") ? "Fraunces" : "Georgia";
        public static readonly string TestuFamilia = Instalatuak.Contains("Inter") ? "Inter" : "Segoe UI";
        public static readonly string IkonoFamilia = Instalatuak.Contains("Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

        // Segoe MDL2 / Fluent ikonoak
        public const string IkAtzera = "";
        public const string IkAurrera = "";
        public const string IkEzabatu = "";
        public const string IkOndo = "";
        public const string IkGiltza = "";
        public const string IkAbisua = "";
        public const string IkErlojua = "";

        public static Font Sortu(LetraMota mota, float pixelak, bool lodia)
        {
            pixelak = Math.Max(6f, pixelak);
            string familia = mota switch
            {
                LetraMota.Titulua => TituluFamilia,
                LetraMota.Ikonoa => IkonoFamilia,
                _ => TestuFamilia
            };
            var estiloa = lodia && mota != LetraMota.Ikonoa ? FontStyle.Bold : FontStyle.Regular;
            return new Font(familia, pixelak, estiloa, GraphicsUnit.Pixel);
        }

        private static HashSet<string> LortuInstalatuak()
        {
            using var bilduma = new InstalledFontCollection();
            return new HashSet<string>(bilduma.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
        }
    }
}
