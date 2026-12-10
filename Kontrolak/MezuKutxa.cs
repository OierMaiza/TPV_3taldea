using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>
    /// Errore-mezua ("PIN okerra", "Kontua blokeatuta dago"...). Gidaren arabera: Granada ertza, ikonoa + testua
    /// (kolorea ez doa bakarrik), erradioa 8 px eta zer gertatu den + nola konpondu azaltzen du. Letra-tamaina Eskala-ren araberakoa.
    /// </summary>
    public class MezuKutxa : OinarriKontrola
    {
        private Font? _lodia, _arrunta, _ikonoa;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Ikonoa { get; set; } = Letrak.IkAbisua;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Lerroa1 { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? Lerroa2 { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Eskala { get; set; } = 1f;

        public void Ezarri(string ikonoa, string lerroa1, string? lerroa2 = null)
        {
            Ikonoa = ikonoa;
            Lerroa1 = lerroa1;
            Lerroa2 = lerroa2;
            AccessibleName = lerroa2 == null ? lerroa1 : $"{lerroa1} {lerroa2}";
            Invalidate();
        }

        /// <summary>Behar duen altuera, uneko eskalarekin.</summary>
        public int AltueraBehar => (int)((Lerroa2 == null ? 60f : 84f) * Eskala);

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float s = Eskala;
            Marrazkia.Laukia(g, new RectangleF(0, 0, Width, Height), 8f * s, Koloreak.Zuria, Koloreak.Granada, Math.Max(2f, 2f * s));

            float ik = 28f * s;
            float barrua = 22f * s;
            Marrazkia.Testua(g, Ikonoa, LetraEguneratu(ref _ikonoa, LetraMota.Ikonoa, 24f * s, false), Koloreak.Granada,
                new RectangleF(barrua, 0, ik, Height));

            float x = barrua + ik + 14f * s;
            var testuRect = new RectangleF(x, 0, Width - x - barrua, Height);
            var lodia = LetraEguneratu(ref _lodia, LetraMota.Testua, 20f * s, true);
            if (Lerroa2 == null)
            {
                Marrazkia.Testua(g, Lerroa1, lodia, Koloreak.Granada, testuRect, StringAlignment.Near);
                return;
            }
            var arrunta = LetraEguneratu(ref _arrunta, LetraMota.Testua, 19f * s, false);
            float lerroa = Height / 2f;
            Marrazkia.Testua(g, Lerroa1, lodia, Koloreak.Granada, new RectangleF(x, lerroa - 30f * s, testuRect.Width, 30f * s), StringAlignment.Near, StringAlignment.Far);
            Marrazkia.Testua(g, Lerroa2, arrunta, Koloreak.Granada, new RectangleF(x, lerroa + 2f * s, testuRect.Width, 30f * s), StringAlignment.Near, StringAlignment.Near);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _lodia?.Dispose(); _arrunta?.Dispose(); _ikonoa?.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
