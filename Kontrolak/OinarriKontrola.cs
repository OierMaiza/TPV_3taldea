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
            BackColor = Koloreak.Krema;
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
            var (familia, estiloa) = Letrak.Aukeratu(mota, lodia);
            if (letra == null || Math.Abs(letra.Size - pixelak) > 0.05f || letra.Style != estiloa ||
                !string.Equals(letra.OriginalFontName ?? letra.Name, familia, StringComparison.OrdinalIgnoreCase))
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

        /// <summary>
        /// Teklatuarekin aukeratuta dagoenean foku-eraztuna (estilo-gida · "Fokua (teklatua)"):
        /// 3 px-eko Espresso eraztuna, kontrolarekiko 2 px-eko tartearekin (tartea BackColor-ez margotzen da).
        /// </summary>
        protected void FokuaMarraztu(Graphics g, float erradioa)
        {
            if (!Focused || !ShowFocusCues) return;
            const float eraztuna = 3f, tartea = 2f;

            var barrua = new RectangleF(eraztuna + tartea / 2f, eraztuna + tartea / 2f,
                Width - 2f * eraztuna - tartea, Height - 2f * eraztuna - tartea);
            using (var bidea = Marrazkia.Borobildua(barrua, Math.Max(0f, erradioa - eraztuna - tartea / 2f)))
            using (var arkatza = new Pen(BackColor, tartea))
                g.DrawPath(arkatza, bidea);

            var kanpoa = new RectangleF(eraztuna / 2f, eraztuna / 2f, Width - eraztuna, Height - eraztuna);
            using (var bidea = Marrazkia.Borobildua(kanpoa, Math.Max(0f, erradioa - eraztuna / 2f)))
            using (var arkatza = new Pen(Koloreak.Espresso, eraztuna))
                g.DrawPath(arkatza, bidea);
        }
    }
}
