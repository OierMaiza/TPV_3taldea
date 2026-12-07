using System.Diagnostics;
using System.Media;
using TPV.Diseinua;
using TPV.Kontrolak;
using TPV.Modeloak;
using TPV.Zerbitzuak;
using Timer = System.Windows.Forms.Timer;

namespace TPV.Formak
{
    /// <summary>
    /// "Saioa hasi" pantaila (Figmako diseinua). Responsive:
    ///  - Diseinu zabala (pantaila osoa): langileak ezkerrean, PIN panela eskuinean.
    ///  - Diseinu estua (pantaila erdia, pantaila txikiak): dena zutabe bakarrean.
    /// Neurri guztiak erreferentziazko diseinutik (1920×1080 edo 1000×N) eskalatzen dira.
    /// </summary>
    public class LoginForm : Form
    {
        private enum Egoera { Hutsik, Pin, Blokeatuta, Ondo }
        private enum Modua { Saioa, Sarrera, Irteera }

        private static readonly string[] Egunak = { "Igandea", "Astelehena", "Asteartea", "Asteazkena", "Osteguna", "Ostirala", "Larunbata" };
        private static readonly string[] Hilabeteak = { "urtarrilak", "otsailak", "martxoak", "apirilak", "maiatzak", "ekainak", "uztailak", "abuztuak", "irailak", "urriak", "azaroak", "abenduak" };

        private static readonly TimeSpan GeldirikMuga = TimeSpan.FromSeconds(60);

        private readonly ApiBezeroa _api = new();
        private readonly List<LangileTxartela> _txartelak = new();

        // Egoera
        private LangileaDto? _hautatua;
        private string _pin = string.Empty;
        private Egoera _egoera = Egoera.Hutsik;
        private Modua _modua = Modua.Saioa;
        private bool _pinOkerra;
        private bool _mezuaIkusgai;
        private bool _kargatzen;

        // Diseinua
        private bool _estua;
        private float _s = 1f, _ox, _oy;
        private float _panelW, _panelH;
        private int _puntuBaseX, _mezuBaseX;

        // Tenporizadoreak
        private readonly Timer _erlojua = new() { Interval = 1000 };
        private readonly Timer _dardara = new() { Interval = 15 };
        private readonly Timer _itzuli = new() { Interval = 6000 };
        private readonly Stopwatch _dardaraKronoa = new();

        // Goiburua
        private readonly LogoKontrola _logo = new();
        private readonly TestuKontrola _data = new() { Ikonoa = Letrak.IkErlojua, Kolorea = Koloreak.Txigortua, Lodia = true, Lerrokatzea = StringAlignment.Far };
        private readonly TestuKontrola _izenburua = new() { Mota = LetraMota.Titulua, Lodia = true, Testua = "Kaixo! Nor zara?" };
        private readonly TestuKontrola _azpititulua = new() { Kolorea = Koloreak.Txigortua, Testua = "Ukitu zure izena saioa hasteko." };

        // Langileak ezin badira kargatu (APIa itzalita, endpoint-ik ez...)
        private readonly TestuKontrola _kargaErrorea = new() { Kolorea = Koloreak.Granada, Lodia = true, LerroAnitz = true, Visible = false };
        private readonly BotoiBorobildua _berrizBotoia = new() { Testua = "Saiatu berriro", Ikonoa = Letrak.IkAurrera, Visible = false };
        private bool _kargatzenLangileak;

        // PIN panela
        private readonly BorobilduPanela _pinPanela = new() { Betegarria = Koloreak.Oloa, ErtzKolorea = Koloreak.Harea, BackColor = Koloreak.Oloa };
        private readonly IkonoBiribila _hutsikIkonoa = new() { Betegarria = Koloreak.Harea, BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _hutsikTitulua = new() { Mota = LetraMota.Azpititulua, Lodia = true, Lerrokatzea = StringAlignment.Center, BackColor = Koloreak.Oloa, Testua = "Aukeratu zure izena" };
        private readonly TestuKontrola _hutsikTestua = new() { Kolorea = Koloreak.Txigortua, Lerrokatzea = StringAlignment.Center, LerroAnitz = true, BackColor = Koloreak.Oloa };
        private readonly LangileGoiburua _goiburua = new() { BackColor = Koloreak.Oloa };
        private readonly PinPuntuak _puntuak = new() { BackColor = Koloreak.Oloa };
        private readonly MezuKutxa _mezua = new() { BackColor = Koloreak.Oloa };
        private readonly List<Tekla> _teklak = new();
        private readonly IkonoBiribila _ondoIkonoa = new() { Ikonoa = Letrak.IkOndo, Betegarria = Koloreak.Salbia, IkonoKolorea = Koloreak.Zuria, BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _ondoTitulua = new() { Mota = LetraMota.Azpititulua, Lodia = true, Lerrokatzea = StringAlignment.Center, BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _ondoTestua = new() { Kolorea = Koloreak.Txigortua, Lerrokatzea = StringAlignment.Center, BackColor = Koloreak.Oloa };
        private readonly BotoiBorobildua _adosBotoia = new() { Testua = "Ados", BackColor = Koloreak.Oloa };

        // Fitxaketa
        private readonly BorobilduPanela _fitxPanela = new() { Betegarria = Koloreak.Oloa, ErtzLodiera = 0f, BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _fitxTitulua = new() { Mota = LetraMota.Azpititulua, Lodia = true, Testua = "Fitxaketa", BackColor = Koloreak.Oloa };
        private readonly TestuKontrola _fitxTestua = new() { Kolorea = Koloreak.Txigortua, BackColor = Koloreak.Oloa };
        private readonly BotoiBorobildua _sarreraBotoia = new()
        {
            Testua = "Sarrera", Ikonoa = Letrak.IkAurrera, Estiloa = BotoiEstiloa.Arrakasta, BackColor = Koloreak.Oloa
        };
        private readonly BotoiBorobildua _irteeraBotoia = new()
        {
            Testua = "Irteera", Ikonoa = Letrak.IkAtzera, Estiloa = BotoiEstiloa.Bigarrena, BackColor = Koloreak.Oloa
        };

        public LoginForm()
        {
            Text = "Kikara TPV · Saioa hasi";
            BackColor = Koloreak.Krema;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            KeyPreview = true;
            MinimumSize = new Size(480, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1280, 760);
            WindowState = FormWindowState.Maximized;

            Controls.AddRange(new Control[] { _logo, _data, _izenburua, _azpititulua, _kargaErrorea, _berrizBotoia, _pinPanela, _fitxPanela });
            _berrizBotoia.Click += async (_, _) => await LangileakKargatuAsync();

            _pinPanela.Controls.AddRange(new Control[] { _hutsikIkonoa, _hutsikTitulua, _hutsikTestua, _goiburua, _puntuak, _mezua, _ondoIkonoa, _ondoTitulua, _ondoTestua, _adosBotoia });
            foreach (var balioa in new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9" })
                _teklak.Add(new Tekla(TeklaMota.Zenbakia, balioa));
            _teklak.Add(new Tekla(TeklaMota.Ezabatu));
            _teklak.Add(new Tekla(TeklaMota.Zenbakia, "0"));
            _teklak.Add(new Tekla(TeklaMota.Ok));
            foreach (var tekla in _teklak)
            {
                tekla.BackColor = Koloreak.Oloa;
                tekla.Click += Tekla_Click;
                _pinPanela.Controls.Add(tekla);
            }

            _fitxPanela.Controls.AddRange(new Control[] { _fitxTitulua, _fitxTestua, _sarreraBotoia, _irteeraBotoia });

            _adosBotoia.Click += (_, _) => Berrezarri();
            _sarreraBotoia.Click += (_, _) => FitxaketaAukeratu(Modua.Sarrera);
            _irteeraBotoia.Click += (_, _) => FitxaketaAukeratu(Modua.Irteera);

            _erlojua.Tick += (_, _) => ErlojuaEguneratu();
            _dardara.Tick += Dardara_Tick;
            _itzuli.Tick += (_, _) => Berrezarri();

            ErlojuaEguneratu();
            EgoeraEguneratu();
        }

        // ───────────────────────── Bizi-zikloa ─────────────────────────

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _erlojua.Start();
            await LangileakKargatuAsync();
        }

        /// <summary>Langileak datu-basetik (APIaren bidez) kargatzen ditu eta txartelak sortzen ditu.</summary>
        private async Task LangileakKargatuAsync()
        {
            if (_kargatzenLangileak) return;
            _kargatzenLangileak = true;
            _berrizBotoia.Enabled = false;
            _azpititulua.Testua = "Langileak kargatzen…";

            var emaitza = await _api.LangileakLortuAsync();

            Berrezarri();
            TxartelakSortu(emaitza.Langileak);
            _kargaErrorea.Testua = emaitza.Errorea ?? string.Empty;
            _kargaErrorea.Visible = _berrizBotoia.Visible = !emaitza.Ondo;
            _berrizBotoia.Enabled = true;
            _azpititulua.Testua = emaitza.Ondo ? "Ukitu zure izena saioa hasteko." : "Ezin izan dira langileak kargatu.";
            _kargatzenLangileak = false;
            Diseinatu();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Diseinatu();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _erlojua.Stop();
            _dardara.Stop();
            _itzuli.Stop();
            _api.Dispose();
            base.OnFormClosed(e);
        }

        private void TxartelakSortu(List<LangileaDto> langileak)
        {
            SuspendLayout();
            foreach (var t in _txartelak)
            {
                Controls.Remove(t);
                t.Dispose();
            }
            _txartelak.Clear();

            foreach (var langilea in langileak)
            {
                var txartela = new LangileTxartela(langilea) { BackColor = Koloreak.Krema };
                txartela.Click += (_, _) => LangileaAukeratu(langilea);
                _txartelak.Add(txartela);
                Controls.Add(txartela);
            }
            ResumeLayout(false);
        }

        // ───────────────────────── Logika ─────────────────────────

        private void LangileaAukeratu(LangileaDto langilea)
        {
            if (_kargatzen) return;
            _itzuli.Stop();
            _hautatua = langilea;
            _pin = string.Empty;
            _pinOkerra = false;
            _mezuaIkusgai = false;
            _egoera = Egoera.Pin;
            EgoeraEguneratu();
        }

        private void FitxaketaAukeratu(Modua modua)
        {
            if (_kargatzen) return;
            _itzuli.Stop();
            _modua = _modua == modua ? Modua.Saioa : modua;
            if (_egoera == Egoera.Ondo) _egoera = _hautatua == null ? Egoera.Hutsik : Egoera.Pin;
            _pin = string.Empty;
            _pinOkerra = false;
            _mezuaIkusgai = false;
            EgoeraEguneratu();
        }

        private void Tekla_Click(object? sender, EventArgs e)
        {
            if (sender is not Tekla tekla) return;
            switch (tekla.Mota)
            {
                case TeklaMota.Zenbakia: DigituaGehitu(tekla.Balioa); break;
                case TeklaMota.Ezabatu: DigituaEzabatu(); break;
                case TeklaMota.Ok: _ = PinaBidaliAsync(); break;
            }
        }

        private void DigituaGehitu(string digitua)
        {
            if (_egoera != Egoera.Pin || _kargatzen) return;
            if (_pinOkerra || _mezuaIkusgai)
            {
                _pinOkerra = false;
                _mezuaIkusgai = false;
                _pin = string.Empty;
            }
            if (_pin.Length < PinPuntuak.Luzera)
                _pin += digitua;
            EgoeraEguneratu();
        }

        private void DigituaEzabatu()
        {
            if (_egoera != Egoera.Pin || _kargatzen) return;
            if (_pinOkerra)
            {
                _pinOkerra = false;
                _mezuaIkusgai = false;
                _pin = string.Empty;
            }
            else if (_pin.Length > 0)
            {
                _pin = _pin[..^1];
            }
            EgoeraEguneratu();
        }

        private async Task PinaBidaliAsync()
        {
            if (_egoera != Egoera.Pin || _kargatzen || _hautatua == null) return;

            if (_pin.Length < PinPuntuak.Luzera)
            {
                MezuaErakutsi(Letrak.IkAbisua, "PIN-a osatu gabe dago.", "Sartu 4 digitu eta sakatu OK.");
                Dardaratu();
                return;
            }

            _kargatzen = true;
            UseWaitCursor = true;
            EgoeraEguneratu();

            LoginEmaitza emaitza;
            try
            {
                emaitza = await _api.SaioaHasiAsync(_hautatua.Izena, _pin);
            }
            finally
            {
                _kargatzen = false;
                UseWaitCursor = false;
            }

            switch (emaitza.Egoera)
            {
                case LoginEgoera.Zuzena:
                    if (_modua == Modua.Saioa)
                        HasieraIreki(emaitza.Langilea!);
                    else
                        FitxaketaZuzena(emaitza.Langilea!);
                    break;

                case LoginEgoera.PinOkerra:
                    _pinOkerra = true;
                    MezuaErakutsi(Letrak.IkAbisua, "PIN okerra. Saiatu berriro.");
                    Dardaratu();
                    break;

                case LoginEgoera.Blokeatuta:
                    _egoera = Egoera.Blokeatuta;
                    _pin = string.Empty;
                    MezuaErakutsi(Letrak.IkGiltza, "Kontua blokeatuta dago.", "Jarri harremanetan administratzailearekin.");
                    SystemSounds.Hand.Play();
                    break;

                default:
                    _pin = string.Empty;
                    var (lehena, bigarrena) = MezuaZatitu(emaitza.Mezua);
                    MezuaErakutsi(Letrak.IkAbisua, lehena, bigarrena);
                    Dardaratu();
                    break;
            }
            EgoeraEguneratu();
        }

        private void HasieraIreki(LangileaDto langilea)
        {
            Saioa.Hasi(langilea);
            var mugak = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            var leihoEgoera = WindowState == FormWindowState.Minimized ? FormWindowState.Normal : WindowState;
            var hasiera = new HasieraForm
            {
                StartPosition = FormStartPosition.Manual,
                Bounds = mugak,
                WindowState = leihoEgoera
            };
            hasiera.FormClosed += (_, _) =>
            {
                Saioa.Itxi();
                Berrezarri();
                Show();
                Activate();
            };
            hasiera.Show();
            Hide();
        }

        // OHARRA: APIak oraindik ez du fitxaketa gordetzeko endpoint-ik.
        // Orain langilearen izena + PIN-a APIarekin egiaztatzen dira eta berrespena erakusten da.
        private void FitxaketaZuzena(LangileaDto langilea)
        {
            string ordua = DateTime.Now.ToString("H:mm");
            _ondoTitulua.Testua = _modua == Modua.Sarrera
                ? $"Sarrera erregistratuta — {ordua}"
                : $"Irteera erregistratuta — {ordua}";
            _ondoTestua.Testua = _modua == Modua.Sarrera
                ? $"Egun on, {langilea.Izena}! Ondo pasa lanaldia."
                : $"Eskerrik asko, {langilea.Izena}! Ondo atseden hartu.";
            _egoera = Egoera.Ondo;
            _itzuli.Stop();
            _itzuli.Start();
        }

        private void Berrezarri()
        {
            _itzuli.Stop();
            _hautatua = null;
            _pin = string.Empty;
            _pinOkerra = false;
            _mezuaIkusgai = false;
            _modua = Modua.Saioa;
            _egoera = Egoera.Hutsik;
            EgoeraEguneratu();
        }

        private void MezuaErakutsi(string ikonoa, string lerroa1, string? lerroa2 = null)
        {
            _mezua.Ezarri(ikonoa, lerroa1, lerroa2);
            _mezuaIkusgai = true;
            EgoeraEguneratu();
        }

        private static (string, string?) MezuaZatitu(string mezua)
        {
            int puntua = mezua.IndexOf(". ", StringComparison.Ordinal);
            return puntua > 0 ? (mezua[..(puntua + 1)], mezua[(puntua + 2)..]) : (mezua, null);
        }

        // ───────────────────────── Ikuspegia ─────────────────────────

        private void EgoeraEguneratu()
        {
            foreach (var t in _txartelak)
                t.Hautatua = ReferenceEquals(t.Langilea, _hautatua);

            bool pinIkuspegia = _egoera is Egoera.Pin or Egoera.Blokeatuta;

            _hutsikIkonoa.Visible = _hutsikTitulua.Visible = _hutsikTestua.Visible = _egoera == Egoera.Hutsik;
            _ondoIkonoa.Visible = _ondoTitulua.Visible = _ondoTestua.Visible = _adosBotoia.Visible = _egoera == Egoera.Ondo;
            _goiburua.Visible = _puntuak.Visible = pinIkuspegia;
            _mezua.Visible = pinIkuspegia && (_mezuaIkusgai || _egoera == Egoera.Blokeatuta);
            foreach (var t in _teklak)
            {
                t.Visible = pinIkuspegia;
                t.Enabled = _egoera == Egoera.Pin && !_kargatzen;
                if (t.Mota == TeklaMota.Ok) t.Kargatzen = _kargatzen;
            }

            _hutsikTestua.Testua = _modua switch
            {
                Modua.Sarrera => "Sarrera erregistratzeko, aukeratu zure izena eta sartu zure PIN-a.",
                Modua.Irteera => "Irteera erregistratzeko, aukeratu zure izena eta sartu zure PIN-a.",
                _ => "Zure izena aukeratu ondoren, sartu zure PIN-a."
            };

            if (_hautatua != null)
            {
                _goiburua.Ezarri(_hautatua.Izena, _modua switch
                {
                    Modua.Sarrera => "Sartu zure PIN-a sarrera erregistratzeko",
                    Modua.Irteera => "Sartu zure PIN-a irteera erregistratzeko",
                    _ => "Sartu zure 4 digituko PIN-a"
                });
            }

            _puntuak.Beteak = _pin.Length;
            _puntuak.Modua = _egoera == Egoera.Blokeatuta ? PuntuModua.Desgaitua : _pinOkerra ? PuntuModua.Errorea : PuntuModua.Normala;

            _sarreraBotoia.Aktibo = _modua == Modua.Sarrera;
            _irteeraBotoia.Aktibo = _modua == Modua.Irteera;
            _sarreraBotoia.Invalidate();
            _irteeraBotoia.Invalidate();

            Diseinatu();
        }

        private void ErlojuaEguneratu()
        {
            var orain = DateTime.Now;
            string testua = $"{Egunak[(int)orain.DayOfWeek]}, {Hilabeteak[orain.Month - 1]} {orain.Day} · {orain:H:mm}";
            if (_data.Testua != testua) _data.Testua = testua;

            // Inork ezer ukitzen ez badu, hautaketa garbitzen da (beste langile batek ez dezan aurrekoaren saioa erabili)
            if (Visible && _egoera is Egoera.Pin or Egoera.Blokeatuta && !_kargatzen && Jarduera.GeldirikDenbora() > GeldirikMuga)
                Berrezarri();
        }

        // ───────────────────────── Responsive diseinua ─────────────────────────

        private Rectangle R(float x, float y, float w, float h) => new(
            (int)MathF.Round(_ox + x * _s), (int)MathF.Round(_oy + y * _s),
            (int)MathF.Round(w * _s), (int)MathF.Round(h * _s));

        private Rectangle RL(float x, float y, float w, float h) => new(
            (int)MathF.Round(x * _s), (int)MathF.Round(y * _s),
            (int)MathF.Round(w * _s), (int)MathF.Round(h * _s));

        private void Diseinatu()
        {
            int W = ClientSize.Width, H = ClientSize.Height;
            if (W < 50 || H < 50) return;

            // Pantaila erdia (adib. 960×1040) edo estua → zutabe bakarra
            _estua = W < 1100 || W / (float)H < 1.25f;

            SuspendLayout();
            _pinPanela.SuspendLayout();
            _fitxPanela.SuspendLayout();

            if (_estua) DiseinuEstua(W, H);
            else DiseinuZabala(W, H);

            PinPanelaAntolatu();

            _fitxPanela.ResumeLayout(false);
            _pinPanela.ResumeLayout(false);
            ResumeLayout(false);
            Invalidate(true);
        }

        /// <summary>Figmako 1920×1080 diseinua, pantailara eskalatuta eta zentratuta.</summary>
        private void DiseinuZabala(int W, int H)
        {
            const float CW = 1920f, CH = 1080f;
            _s = Math.Clamp(Math.Min(W / CW, H / CH), 0.4f, 2.5f);
            _ox = (W - CW * _s) / 2f;
            _oy = (H - CH * _s) / 2f;

            _logo.Bounds = R(64, 20, 480, 100);
            _data.Bounds = R(1856 - 700, 52, 700, 44);
            _data.Tamaina = 22f * _s;
            _izenburua.Bounds = R(120, 170, 880, 74);
            _izenburua.Tamaina = 52f * _s;
            _azpititulua.Bounds = R(120, 244, 880, 36);
            _azpititulua.Tamaina = 22f * _s;

            // Langile txartelak: 2 zutabe; asko badira, txartelak txikiagotzen dira
            const int zutabeak = 2;
            const float tartea = 32f, goian = 308f, behean = 896f, zabalera = 300f;
            int errenkadak = Math.Max(1, (_txartelak.Count + zutabeak - 1) / zutabeak);
            float altuera = Math.Min(212f, (behean - goian - (errenkadak - 1) * tartea) / errenkadak);
            for (int i = 0; i < _txartelak.Count; i++)
                _txartelak[i].Bounds = R(120 + (i % zutabeak) * (zabalera + tartea), goian + (i / zutabeak) * (altuera + tartea), zabalera, altuera);

            _kargaErrorea.Bounds = R(120, goian, 880, 90);
            _kargaErrorea.Tamaina = 20f * _s;
            _kargaErrorea.LerroAnitz = true;
            _berrizBotoia.Bounds = R(120, goian + 110, 320, 72);

            _panelW = 760f; _panelH = 772f;
            _pinPanela.Bounds = R(1040, 124, _panelW, _panelH);
            _pinPanela.Erradioa = 12f * _s; // gida: txartelak 12 px

            const float fw = 1680f;
            _fitxPanela.Bounds = R(120, 920, fw, 128);
            _fitxPanela.Erradioa = 12f * _s;
            _fitxTitulua.Bounds = RL(32, 22, 700, 46);
            _fitxTitulua.Tamaina = 30f * _s;
            _fitxTestua.Bounds = RL(32, 70, 820, 34);
            _fitxTestua.Tamaina = 18f * _s;
            _fitxTestua.Testua = "Erregistratu zure sarrera edo irteera (izena + PIN-a)";
            _irteeraBotoia.Bounds = RL(fw - 32 - 380, 24, 380, 80);
            _sarreraBotoia.Bounds = RL(fw - 32 - 380 - 24 - 380, 24, 380, 80);
        }

        /// <summary>Zutabe bakarreko diseinua (1000 px zabal), pantaila erdirako eta pantaila txikietarako.</summary>
        private void DiseinuEstua(int W, int H)
        {
            const float CW = 1000f, eduki = 920f, ezker = 40f;
            int n = Math.Max(1, _txartelak.Count);
            int zutabeak = Math.Min(n, 4);
            int errenkadak = (n + zutabeak - 1) / zutabeak;
            const float tartea = 20f, goian = 222f;
            float zabalera = (eduki - (zutabeak - 1) * tartea) / zutabeak;
            float altuera = zutabeak == 4 ? 170f : 190f;
            float saretaAltuera = errenkadak * altuera + (errenkadak - 1) * tartea;

            _panelW = eduki; _panelH = 660f;
            float panelGoian = goian + saretaAltuera + 28f;
            float fitxGoian = panelGoian + _panelH + 24f;
            const float fitxAltuera = 120f;
            float CH = fitxGoian + fitxAltuera + 32f;

            _s = Math.Clamp(Math.Min(W / CW, H / CH), 0.4f, 2f);
            _ox = (W - CW * _s) / 2f;
            _oy = Math.Max(0f, (H - CH * _s) / 2f);

            _logo.Bounds = R(ezker, 16, 400, 80);
            _data.Bounds = R(440, 36, 520, 40);
            _data.Tamaina = 19f * _s;
            _izenburua.Bounds = R(ezker, 102, eduki, 66);
            _izenburua.Tamaina = 46f * _s;
            _azpititulua.Bounds = R(ezker, 168, eduki, 34);
            _azpititulua.Tamaina = 20f * _s;

            for (int i = 0; i < _txartelak.Count; i++)
                _txartelak[i].Bounds = R(ezker + (i % zutabeak) * (zabalera + tartea), goian + (i / zutabeak) * (altuera + tartea), zabalera, altuera);

            _kargaErrorea.Bounds = R(ezker, goian, eduki, 80);
            _kargaErrorea.Tamaina = 18f * _s;
            _kargaErrorea.LerroAnitz = true;
            _berrizBotoia.Bounds = R(ezker, goian + 92, 300, 64);

            _pinPanela.Bounds = R(ezker, panelGoian, _panelW, _panelH);
            _pinPanela.Erradioa = 12f * _s;

            _fitxPanela.Bounds = R(ezker, fitxGoian, eduki, fitxAltuera);
            _fitxPanela.Erradioa = 12f * _s;
            _fitxTitulua.Bounds = RL(28, 20, 360, 44);
            _fitxTitulua.Tamaina = 28f * _s;
            _fitxTestua.Bounds = RL(28, 64, 360, 32);
            _fitxTestua.Tamaina = 17f * _s;
            _fitxTestua.Testua = "Izena + PIN-a";
            _irteeraBotoia.Bounds = RL(eduki - 28 - 240, 24, 240, 72);
            _sarreraBotoia.Bounds = RL(eduki - 28 - 240 - 16 - 240, 24, 240, 72);
        }

        /// <summary>PIN panelaren barrualdea, egoeraren arabera, bertikalki zentratuta.</summary>
        private void PinPanelaAntolatu()
        {
            float pw = _panelW, ph = _panelH, pad = 40f;

            if (_egoera == Egoera.Hutsik)
            {
                float guztira = 128 + 32 + 56 + 12 + 64;
                float y = (ph - guztira) / 2f;
                _hutsikIkonoa.Bounds = RL((pw - 128) / 2f, y, 128, 128);
                _hutsikTitulua.Bounds = RL(pad, y + 160, pw - 2 * pad, 56);
                _hutsikTitulua.Tamaina = 40f * _s;
                _hutsikTestua.Bounds = RL(pad + 40, y + 228, pw - 2 * pad - 80, 64);
                _hutsikTestua.Tamaina = 20f * _s;
                return;
            }

            if (_egoera == Egoera.Ondo)
            {
                float guztira = 136 + 32 + 56 + 12 + 34 + 40 + 72;
                float y = (ph - guztira) / 2f;
                _ondoIkonoa.Bounds = RL((pw - 136) / 2f, y, 136, 136);
                _ondoTitulua.Bounds = RL(pad, y + 168, pw - 2 * pad, 56);
                _ondoTitulua.Tamaina = (_estua ? 36f : 40f) * _s;
                _ondoTestua.Bounds = RL(pad, y + 236, pw - 2 * pad, 34);
                _ondoTestua.Tamaina = 22f * _s;
                _adosBotoia.Bounds = RL((pw - 280) / 2f, y + 310, 280, 72);
                return;
            }

            // PIN ikuspegia
            float teklaW = 168f, teklaH = _estua ? 76f : 80f, tTartea = _estua ? 14f : 16f;
            float teklatuW = 3 * teklaW + 2 * tTartea;
            float teklatuH = 4 * teklaH + 3 * tTartea;
            const float goiburuH = 80f, puntuH = 34f, tartea = 24f;
            _mezua.Eskala = _s;
            bool mezuaBai = _mezuaIkusgai || _egoera == Egoera.Blokeatuta;
            float mezuH = mezuaBai ? (_mezua.Lerroa2 == null ? 60f : 84f) : 0f;

            float guztiraPin = goiburuH + tartea + puntuH + tartea + (mezuH > 0 ? mezuH + tartea : 0) + teklatuH;
            float py = (ph - guztiraPin) / 2f;

            _goiburua.Bounds = RL(pad, py, pw - 2 * pad, goiburuH);
            py += goiburuH + tartea;

            _puntuak.Bounds = RL((pw - 340) / 2f, py, 340, puntuH);
            _puntuBaseX = _puntuak.Left;
            py += puntuH + tartea;

            if (mezuH > 0)
            {
                float mezuW = Math.Min(pw - 2 * pad, 620f);
                _mezua.Bounds = RL((pw - mezuW) / 2f, py, mezuW, mezuH);
                _mezuBaseX = _mezua.Left;
                py += mezuH + tartea;
            }

            float x0 = (pw - teklatuW) / 2f;
            for (int i = 0; i < _teklak.Count; i++)
                _teklak[i].Bounds = RL(x0 + (i % 3) * (teklaW + tTartea), py + (i / 3) * (teklaH + tTartea), teklaW, teklaH);
        }

        // ───────────────────────── "PIN okerra" dardara ─────────────────────────

        private void Dardaratu()
        {
            SystemSounds.Hand.Play();
            _dardaraKronoa.Restart();
            _dardara.Start();
        }

        private void Dardara_Tick(object? sender, EventArgs e)
        {
            const double iraupena = 320.0;
            double t = _dardaraKronoa.Elapsed.TotalMilliseconds / iraupena;
            int desplazamendua = 0;
            if (t >= 1.0)
            {
                _dardara.Stop();
            }
            else
            {
                desplazamendua = (int)(Math.Sin(t * Math.PI * 6) * 14 * _s * (1 - t));
            }
            _puntuak.Left = _puntuBaseX + desplazamendua;
            if (_mezua.Visible) _mezua.Left = _mezuBaseX + desplazamendua;
        }

        // ───────────────────────── Teklatu fisikoa ─────────────────────────

        /// <summary>Teklatu fisikoa ere onartzen da: 0-9, Atzera (ezabatu), Enter (OK) eta Esc (utzi).</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_egoera == Egoera.Pin)
            {
                Keys tekla = keyData & Keys.KeyCode;
                bool aldatzailerik = (keyData & Keys.Modifiers) != Keys.None;

                if (!aldatzailerik && tekla >= Keys.D0 && tekla <= Keys.D9)
                {
                    DigituaGehitu(((int)(tekla - Keys.D0)).ToString());
                    return true;
                }
                if (!aldatzailerik && tekla >= Keys.NumPad0 && tekla <= Keys.NumPad9)
                {
                    DigituaGehitu(((int)(tekla - Keys.NumPad0)).ToString());
                    return true;
                }
                switch (keyData)
                {
                    case Keys.Back:
                        DigituaEzabatu();
                        return true;
                    case Keys.Enter:
                        _ = PinaBidaliAsync();
                        return true;
                }
            }
            if (keyData == Keys.Escape && _egoera != Egoera.Hutsik && !_kargatzen)
            {
                Berrezarri();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _erlojua.Dispose();
                _dardara.Dispose();
                _itzuli.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
