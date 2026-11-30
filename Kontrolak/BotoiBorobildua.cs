using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Pilula formako botoia (Sarrera, Irteera, Ados...). Letra-tamaina altueraren araberakoa da.</summary>
    public class BotoiBorobildua : BotoiKontrola
    {
        private Font? _letra, _ikLetra;
        private string _testua = string.Empty;

        public string Testua
        {
            get => _testua;
            set { _testua = value ?? string.Empty; AccessibleName = _testua; Invalidate(); }
        }

        public string? Ikonoa { get; set; }
        public Color Betegarria { get; set; } = Koloreak.Azentua;
        public Color BetegarriSakatua { get; set; } = Koloreak.AzentuSakatua;
        public Color TestuKolorea { get; set; } = Koloreak.Zuria;
        public Color? ErtzKolorea { get; set; }

        /// <summary>Aukeratutako egoera (adib. fitxaketa modua aktibo dagoenean).</summary>
        public bool Aktibo { get; set; }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            var r = new RectangleF(0, 0, Width, Height);
            float erradioa = Height / 2f;

            Color fondoa = !Enabled ? Koloreak.Ertza : (Sakatuta || Aktibo ? BetegarriSakatua : Betegarria);
            Color testua = !Enabled ? Koloreak.TestuBigarrena : TestuKolorea;
            Color? ertza = !Enabled ? null : ErtzKolorea;
            Marrazkia.Laukia(g, r, erradioa, fondoa, ertza, Math.Max(2f, Height * 0.035f));

            var letra = LetraEguneratu(ref _letra, LetraMota.Testua, Height * 0.3f, true);
            float testuZabalera = g.MeasureString(_testua, letra).Width;
            float ikZabalera = string.IsNullOrEmpty(Ikonoa) ? 0f : Height * 0.5f;
            float guztira = testuZabalera + ikZabalera;
            float x = (Width - guztira) / 2f;

            if (ikZabalera > 0f)
                Marrazkia.Testua(g, Ikonoa!, LetraEguneratu(ref _ikLetra, LetraMota.Ikonoa, Height * 0.3f, false), testua,
                    new RectangleF(x, 0, ikZabalera, Height), StringAlignment.Near);
            Marrazkia.Testua(g, _testua, letra, testua, new RectangleF(x + ikZabalera, 0, testuZabalera + 4, Height), StringAlignment.Near);

            if (Aktibo && Enabled)
            {
                var kanpoa = new RectangleF(2f, 2f, Width - 4f, Height - 4f);
                using var bidea = Marrazkia.Borobildua(kanpoa, kanpoa.Height / 2f);
                using var p = new Pen(Koloreak.TestuNagusia, 3f);
                g.DrawPath(p, bidea);
            }

            FokuaMarraztu(g, erradioa);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _letra?.Dispose(); _ikLetra?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
