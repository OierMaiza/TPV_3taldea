using TPV.Diseinua;
using TPV.Kontrolak;
using TPV.Zerbitzuak;
using Timer = System.Windows.Forms.Timer;

namespace TPV.Formak
{
    /// <summary>
    /// BEHIN-BEHINEKOA: loginaren ondoren irekitzen den pantaila, logina probatzeko.
    /// Hurrengo pausoan Figmako "Hasiera" (mahaien planoa) hemen egingo da.
    /// 2,5 minutu ezer ukitu gabe → saioa automatikoki ixten da eta logina itzultzen da.
    /// </summary>
    public class HasieraForm : Form
    {
        private static readonly TimeSpan BlokeoDenbora = TimeSpan.FromSeconds(150);

        private readonly Timer _jarduera = new() { Interval = 5000 };

        private readonly Panel _goikoBarra = new() { BackColor = Koloreak.Espresso };
        private readonly LogoKontrola _logo = new()
        {
            // Hondo ilunean logoa alderantziz: zirkulua Krema, testua Espresso
            BackColor = Koloreak.Espresso, Kolorea = Koloreak.Krema,
            IkonoKolorea = Koloreak.Espresso, AzpiKolorea = Koloreak.Krema
        };
        private readonly TestuKontrola _langilea = new() { BackColor = Koloreak.Espresso, Kolorea = Koloreak.Krema, Lodia = true, Lerrokatzea = StringAlignment.Far };
        private readonly BotoiBorobildua _saioaItxi = new()
        {
            Testua = "Saioa itxi", Ikonoa = Letrak.IkAtzera, BackColor = Koloreak.Espresso,
            Betegarria = Koloreak.Espresso, BetegarriSakatua = Koloreak.Txigortua,
            TestuKolorea = Koloreak.Krema, TestuSakatua = Koloreak.Krema, ErtzKolorea = Koloreak.Krema
        };
        private readonly TestuKontrola _ongiEtorri = new() { Mota = LetraMota.Titulua, Lodia = true, Lerrokatzea = StringAlignment.Center, BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _oharra = new()
        {
            Kolorea = Koloreak.Txigortua, Lerrokatzea = StringAlignment.Center, LerroAnitz = true, BackColor = Koloreak.Oloa,
            Testua = "Login zuzena. Hasiera pantaila (mahaien planoa) hurrengo pausoan egingo da."
        };

        public HasieraForm()
        {
            Text = "Kikara TPV · Hasiera";
            BackColor = Koloreak.Oloa; // Figma: Hasiera pantailaren hondoa
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            MinimumSize = new Size(480, 560);

            var langilea = Saioa.UnekoLangilea;
            _langilea.Testua = langilea == null ? string.Empty : $"{langilea.Izena} · {langilea.Rola}";
            _ongiEtorri.Testua = langilea == null ? "Kaixo!" : $"Kaixo, {langilea.Izena}!";

            _goikoBarra.Controls.AddRange(new Control[] { _logo, _langilea, _saioaItxi });
            Controls.AddRange(new Control[] { _goikoBarra, _ongiEtorri, _oharra });

            _saioaItxi.Click += (_, _) => Close();
            _jarduera.Tick += (_, _) =>
            {
                if (Jarduera.GeldirikDenbora() > BlokeoDenbora) Close();
            };
            _jarduera.Start();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Diseinatu();
        }

        private void Diseinatu()
        {
            int W = ClientSize.Width, H = ClientSize.Height;
            if (W < 50 || H < 50) return;
            float s = Math.Clamp(Math.Min(W / 1920f, H / 1080f), 0.5f, 2f);
            bool estua = W < 1100;
            if (estua) s = Math.Clamp(W / 1000f, 0.5f, 1.4f);

            int barraH = (int)(142 * s); // Figma: Goiko barra 142 px
            int pad = (int)(24 * s);
            _goikoBarra.Bounds = new Rectangle(0, 0, W, barraH);
            _logo.Bounds = new Rectangle(pad, (barraH - (int)(72 * s)) / 2, (int)(260 * s), (int)(72 * s));
            int botoiW = (int)(165 * s), botoiH = (int)(64 * s);
            _saioaItxi.Bounds = new Rectangle(W - pad - botoiW, (barraH - botoiH) / 2, botoiW, botoiH);
            _langilea.Bounds = new Rectangle(_logo.Right + pad, 0, Math.Max(0, _saioaItxi.Left - _logo.Right - 2 * pad), barraH);
            _langilea.Tamaina = 20f * s;

            _ongiEtorri.Bounds = new Rectangle(pad, H / 2 - (int)(90 * s), W - 2 * pad, (int)(80 * s));
            _ongiEtorri.Tamaina = 56f * s;
            _oharra.Bounds = new Rectangle(pad * 2, H / 2 + (int)(10 * s), W - 4 * pad, (int)(80 * s));
            _oharra.Tamaina = 22f * s;
            Invalidate(true);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _jarduera.Stop();
            base.OnFormClosed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _jarduera.Dispose();
            base.Dispose(disposing);
        }
    }
}
