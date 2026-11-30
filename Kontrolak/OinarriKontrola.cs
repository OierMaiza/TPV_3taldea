using TPV.Diseinua;

namespace TPV.Kontrolak
{
    /// <summary>
    /// Kontrol pertsonalizatu guztien oinarria: buffer bikoitza eta marrazki leuna.
    /// BackColor = kontrolaren atzean dagoen kolorea (ertz borobilduetarako).
    /// </summary>
    public abstract class OinarriKontrola : Control
    {
        protected OinarriKontrola()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Koloreak.Fondoa;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Marrazkia.Prestatu(e.Graphics);
            Marraztu(e.Graphics);
        }

        protected abstract void Marraztu(Graphics g);

        protected static Font LetraEguneratu(ref Font? letra, LetraMota mota, float pixelak, bool lodia)
        {
            pixelak = MathF.Round(Math.Max(6f, pixelak), 1);
            if (letra == null || Math.Abs(letra.Size - pixelak) > 0.05f || letra.Bold != lodia)
            {
                letra?.Dispose();
                letra = Letrak.Sortu(mota, pixelak, lodia);
            }
            return letra!;
        }
    }

    /// <summary>Botoi gisa jokatzen duen kontrola: sagua, ukimena eta teklatua (Enter / Zuriunea).</summary>
    public abstract class BotoiKontrola : OinarriKontrola
    {
        protected bool Sakatuta { get; private set; }

        protected BotoiKontrola()
        {
            SetStyle(ControlStyles.Selectable | ControlStyles.StandardClick, true);
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled) { Sakatuta = true; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (Sakatuta) { Sakatuta = false; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (Sakatuta) { Sakatuta = false; Invalidate(); }
        }

        protected override bool IsInputKey(Keys keyData)
            => keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        /// <summary>Teklatuarekin aukeratuta dagoenean foku-marra (estilo-gidako "Foco").</summary>
        protected void FokuaMarraztu(Graphics g, float erradioa)
        {
            if (!Focused || !ShowFocusCues) return;
            var r = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
            using var bidea = Marrazkia.Borobildua(r, erradioa);
            using var arkatza = new Pen(Koloreak.TestuNagusia, 3f);
            g.DrawPath(arkatza, bidea);
        }
    }
}
