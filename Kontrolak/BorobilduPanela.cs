using System.ComponentModel;
using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>Ertz borobilduko panela (txartelak eta PIN panela).</summary>
    public class BorobilduPanela : Panel
    {
        private Color _betegarria = Koloreak.Zuria;
        private Color _ertzKolorea = Koloreak.Harea;
        private float _ertzLodiera = 2f;
        private float _erradioa = 24f;

        public BorobilduPanela()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Betegarria { get => _betegarria; set { _betegarria = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ErtzKolorea { get => _ertzKolorea; set { _ertzKolorea = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ErtzLodiera { get => _ertzLodiera; set { _ertzLodiera = value; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Erradioa { get => _erradioa; set { _erradioa = value; Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Koloreak.Krema);
            Marrazkia.Prestatu(e.Graphics);
            Marrazkia.Laukia(e.Graphics, new RectangleF(0, 0, Width, Height), _erradioa, _betegarria, _ertzKolorea, _ertzLodiera);
        }
    }
}
