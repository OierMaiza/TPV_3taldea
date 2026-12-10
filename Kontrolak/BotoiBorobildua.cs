using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Estilo-gidako botoi motak.</summary>
    public enum BotoiEstiloa
    {
        /// <summary>Botoi nagusia: Kanela betegarria eta testu zuria; sakatuta Kanela iluna.</summary>
        Nagusia,
        /// <summary>Bigarren mailako botoia: Krema betegarria, Kanela ertza eta testua; sakatuta Harea eta Kanela iluna.</summary>
        Bigarrena,
        /// <summary>Berrespen-botoia (adib. Sarrera): Salbia betegarria eta testu zuria.</summary>
        Arrakasta
    }

    /// <summary>
    /// Pilula formako botoia (Sarrera, Irteera, Ados...). Gidaren arabera: erradioa 999 (pilula),
    /// Inter SemiBold testua eta gutxienez 48 px-eko altuera. Letra-tamaina altueraren araberakoa da.
    /// </summary>
    public class BotoiBorobildua : BotoiKontrola
    {
        private Font? _letra, _ikLetra;
        private string _testua = string.Empty;
        private BotoiEstiloa _estiloa = BotoiEstiloa.Nagusia;
        private bool _aktibo;

        public BotoiBorobildua()
        {
            Estiloa = BotoiEstiloa.Nagusia;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Testua
        {
            get => _testua;
            set { _testua = value ?? string.Empty; AccessibleName = _testua; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? Ikonoa { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Betegarria { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BetegarriSakatua { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TestuKolorea { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TestuSakatua { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? ErtzKolorea { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? ErtzSakatua { get; set; }

        /// <summary>Gidako mota bat aplikatzen du (koloreak). Ondoren kolore bakoitza eskuz alda daiteke.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BotoiEstiloa Estiloa
        {
            get => _estiloa;
            set
            {
                _estiloa = value;
                switch (value)
                {
                    case BotoiEstiloa.Bigarrena:
                        Betegarria = Koloreak.Krema; BetegarriSakatua = Koloreak.Harea;
                        TestuKolorea = Koloreak.Kanela; TestuSakatua = Koloreak.KanelaIluna;
                        ErtzKolorea = Koloreak.Kanela; ErtzSakatua = Koloreak.KanelaIluna;
                        break;
                    case BotoiEstiloa.Arrakasta:
                        Betegarria = Koloreak.Salbia; BetegarriSakatua = Koloreak.SalbiaIluna;
                        TestuKolorea = TestuSakatua = Koloreak.Zuria;
                        ErtzKolorea = ErtzSakatua = null;
                        break;
                    default:
                        Betegarria = Koloreak.Kanela; BetegarriSakatua = Koloreak.KanelaIluna;
                        TestuKolorea = TestuSakatua = Koloreak.Zuria;
                        ErtzKolorea = ErtzSakatua = null;
                        break;
                }
                Invalidate();
            }
        }

        /// <summary>
        /// Aukeratutako egoera (adib. fitxaketa modua aktibo dagoenean). Gidaren arabera kolorea ez doa bakarrik:
        /// sakatutako koloreaz gain, ✓ ikonoa erakusten da botoiaren ikonoaren ordez.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Aktibo
        {
            get => _aktibo;
            set { _aktibo = value; Invalidate(); }
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            var r = new RectangleF(0, 0, Width, Height);
            float erradioa = Height / 2f; // gidako 999 px → pilula

            bool sakatua = Enabled && (Sakatuta || _aktibo);
            Color fondoa, testua;
            Color? ertza;
            if (!Enabled)
            {
                // Desgaituta: Harea (botoi nagusia) edo Krema ertz leunarekin (bigarren mailakoa)
                fondoa = _estiloa == BotoiEstiloa.Bigarrena ? Koloreak.Krema : Koloreak.Harea;
                testua = Koloreak.Txigortua;
                ertza = _estiloa == BotoiEstiloa.Bigarrena ? Koloreak.Harea : null;
            }
            else
            {
                fondoa = sakatua ? BetegarriSakatua : Betegarria;
                testua = sakatua ? TestuSakatua : TestuKolorea;
                ertza = sakatua ? ErtzSakatua ?? ErtzKolorea : ErtzKolorea;
            }
            Marrazkia.Laukia(g, r, erradioa, fondoa, ertza, Math.Max(2f, Height * 0.03f));

            string? ikonoa = _aktibo && Enabled ? Letrak.IkOndo : Ikonoa;
            var letra = LetraEguneratu(ref _letra, LetraMota.Testua, Height * 0.3f, true);
            float testuZabalera = g.MeasureString(_testua, letra).Width;
            float ikZabalera = string.IsNullOrEmpty(ikonoa) ? 0f : Height * 0.5f;
            float guztira = testuZabalera + ikZabalera;
            float x = (Width - guztira) / 2f;

            if (ikZabalera > 0f)
                Marrazkia.Testua(g, ikonoa!, LetraEguneratu(ref _ikLetra, LetraMota.Ikonoa, Height * 0.3f, false), testua,
                    new RectangleF(x, 0, ikZabalera, Height), StringAlignment.Near);
            Marrazkia.Testua(g, _testua, letra, testua, new RectangleF(x + ikZabalera, 0, testuZabalera + 4, Height), StringAlignment.Near);

            FokuaMarraztu(g, erradioa);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _letra?.Dispose(); _ikLetra?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
