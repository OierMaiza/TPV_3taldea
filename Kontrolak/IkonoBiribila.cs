using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Zirkulua ikono batekin (hutsik egoerako gezia, fitxaketa zuzeneko "ondo" ikurra).</summary>
    public class IkonoBiribila : OinarriKontrola
    {
        private Font? _letra;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Ikonoa { get; set; } = Letrak.IkAtzera;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Betegarria { get; set; } = Koloreak.Oloa;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color IkonoKolorea { get; set; } = Koloreak.Kanela;

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float d = Math.Min(Width, Height);
            var r = new RectangleF((Width - d) / 2f, (Height - d) / 2f, d, d);
            using (var b = new SolidBrush(Betegarria)) g.FillEllipse(b, r);
            Marrazkia.Testua(g, Ikonoa, LetraEguneratu(ref _letra, LetraMota.Ikonoa, d * 0.4f, false), IkonoKolorea, r);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _letra?.Dispose();
            base.Dispose(disposing);
        }
    }
}
