using TPV.Diseinua;

namespace TPV.Kontrolak
{
    public enum PuntuModua
    {
        Normala,
        Errorea,
        Desgaitua
    }

    /// <summary>PIN-eko 4 puntuak. Diametroa kontrolaren altueraren araberakoa da.</summary>
    public class PinPuntuak : OinarriKontrola
    {
        private int _beteak;
        private PuntuModua _modua;

        public const int Luzera = 4;

        public int Beteak
        {
            get => _beteak;
            set { _beteak = Math.Clamp(value, 0, Luzera); Invalidate(); }
        }

        public PuntuModua Modua
        {
            get => _modua;
            set { _modua = value; Invalidate(); }
        }

        protected override void Marraztu(Graphics g)
        {
            g.Clear(BackColor);
            float d = Math.Min(Height * 0.85f, Width / (Luzera * 2f));
            float tartea = d;
            float guztira = Luzera * d + (Luzera - 1) * tartea;
            float x = (Width - guztira) / 2f;
            float y = (Height - d) / 2f;
            float lodiera = Math.Max(2f, d * 0.1f);

            for (int i = 0; i < Luzera; i++)
            {
                var r = new RectangleF(x + i * (d + tartea), y, d, d);
                if (_modua == PuntuModua.Errorea)
                {
                    using var b = new SolidBrush(Koloreak.Errorea);
                    g.FillEllipse(b, r);
                }
                else if (_modua == PuntuModua.Normala && i < _beteak)
                {
                    using var b = new SolidBrush(Koloreak.TestuNagusia);
                    g.FillEllipse(b, r);
                }
                else
                {
                    r.Inflate(-lodiera / 2f, -lodiera / 2f);
                    using var p = new Pen(_modua == PuntuModua.Desgaitua ? Koloreak.Ertza : Koloreak.TestuBigarrena, lodiera);
                    g.DrawEllipse(p, r);
                }
            }
        }
    }
}
