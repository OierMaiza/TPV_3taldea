using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    public enum TeklaMota
    {
        Zenbakia,
        Ezabatu,
        Ok
    }

    /// <summary>
    /// Figmako "Tekla" osagaia (PIN teklatua). Gidaren arabera botoiak pilula formakoak dira (erradioa 999)
    /// eta zenbaki-teklen ertza Ingerada da (Harea ez da 3:1era iristen). Letra-tamaina teklaren altueraren araberakoa da.
    /// </summary>
    public class Tekla : BotoiKontrola
    {
        private Font? _letra;
        private bool _kargatzen;

        public Tekla(TeklaMota mota, string balioa = "")
        {
            Mota = mota;
            Balioa = balioa;
            AccessibleName = mota switch
            {
                TeklaMota.Ezabatu => "Ezabatu",
                TeklaMota.Ok => "OK",
                _ => balioa
            };
        }

        public TeklaMota Mota { get; }
        public string Balioa { get; }

        /// <summary>OK teklan: APIaren erantzunaren zain.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Kargatzen
        {
            get => _kargatzen;
            set { _kargatzen = value; Invalidate(); }
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float erradioa = Height / 2f; // pilula
            var r = new RectangleF(0, 0, Width, Height);

            Color fondoa, testua;
            Color? ertza = null;
            if (!Enabled)
            {
                fondoa = Koloreak.Harea;
                testua = Koloreak.Txigortua;
            }
            else if (Mota == TeklaMota.Ok)
            {
                fondoa = Sakatuta ? Koloreak.KanelaIluna : Koloreak.Kanela;
                testua = Koloreak.Zuria;
            }
            else if (Mota == TeklaMota.Ezabatu)
            {
                // Bigarren mailako botoia: Kanela ertza eta ikonoa
                fondoa = Sakatuta ? Koloreak.Harea : Koloreak.Krema;
                testua = Sakatuta ? Koloreak.KanelaIluna : Koloreak.Kanela;
                ertza = testua;
            }
            else
            {
                fondoa = Sakatuta ? Koloreak.Harea : Koloreak.Zuria;
                testua = Koloreak.Espresso;
                ertza = Koloreak.Ingerada;
            }

            Marrazkia.Laukia(g, r, erradioa, fondoa, ertza, 2f);

            if (Mota == TeklaMota.Ezabatu)
                Marrazkia.Testua(g, Letrak.IkEzabatu, LetraEguneratu(ref _letra, LetraMota.Ikonoa, Height * 0.36f, false), testua, r);
            else
                Marrazkia.Testua(g, Mota == TeklaMota.Ok ? (_kargatzen ? "…" : "OK") : Balioa,
                    LetraEguneratu(ref _letra, LetraMota.Testua, Height * 0.42f, true), testua, r);

            FokuaMarraztu(g, erradioa);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _letra?.Dispose();
            base.Dispose(disposing);
        }
    }
}
