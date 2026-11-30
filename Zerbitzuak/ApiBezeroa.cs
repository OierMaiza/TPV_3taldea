using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TPV.Konfigurazioa;
using TPV.Modeloak;

namespace TPV.Zerbitzuak
{
    /// <summary>
    /// Api3Taldea APIarekin HTTP bidez hitz egiten duen bezeroa.
    /// Datu-basea (NHibernate) APIaren barruan dago; TPVak APIari bakarrik deitzen dio.
    /// </summary>
    public sealed class ApiBezeroa : IDisposable
    {
        private static readonly JsonSerializerOptions JsonAukerak = new(JsonSerializerDefaults.Web);
        private readonly HttpClient _http;

        public ApiBezeroa(string oinarriHelbidea = ApiKonfigurazioa.OinarriHelbidea)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(oinarriHelbidea),
                Timeout = TimeSpan.FromSeconds(10)
            };
        }

        /// <summary>POST api/auth/login → izena + PIN-a egiaztatzen ditu.</summary>
        public async Task<LoginEmaitza> SaioaHasiAsync(string izena, string pin, CancellationToken ct = default)
        {
            var dto = new LoginDto { Izena = izena, Pasahitza = pin };

            try
            {
                using var erantzuna = await _http.PostAsJsonAsync(ApiKonfigurazioa.LoginBidea, dto, JsonAukerak, ct);

                if (erantzuna.IsSuccessStatusCode)
                {
                    var datuak = await erantzuna.Content.ReadFromJsonAsync<ApiResponse<LangileaDto>>(JsonAukerak, ct);
                    return datuak?.Data != null
                        ? LoginEmaitza.Ondo(datuak.Data)
                        : LoginEmaitza.Akatsa("Zerbitzariaren erantzuna ez da ulertu.");
                }

                var errorea = await ErroreaIrakurriAsync(erantzuna, ct);
                return erantzuna.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => LoginEmaitza.PinOkerra(errorea?.Message),
                    HttpStatusCode.Forbidden => LoginEmaitza.Blokeatuta(errorea?.Message),
                    HttpStatusCode.BadRequest => LoginEmaitza.Akatsa(errorea?.Message ?? "Datuak ez dira egokiak."),
                    _ => LoginEmaitza.Akatsa(errorea?.Message ?? $"Zerbitzariko errorea ({(int)erantzuna.StatusCode}).")
                };
            }
            catch (HttpRequestException)
            {
                return LoginEmaitza.Akatsa("Ezin da zerbitzariarekin konektatu. Egiaztatu APIa martxan dagoela.");
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)
            {
                return LoginEmaitza.Akatsa("Zerbitzariak ez du garaiz erantzun. Saiatu berriro.");
            }
            catch (JsonException)
            {
                return LoginEmaitza.Akatsa("Zerbitzariaren erantzuna ez da ulertu.");
            }
        }

        /// <summary>
        /// GET api/langileak → langile aktiboen zerrenda.
        /// APIak endpoint hori ez badu oraindik, behin-behineko zerrenda itzultzen du.
        /// </summary>
        public async Task<List<LangileaDto>> LangileakLortuAsync(CancellationToken ct = default)
        {
            try
            {
                using var erantzuna = await _http.GetAsync(ApiKonfigurazioa.LangileakBidea, ct);
                if (erantzuna.IsSuccessStatusCode)
                {
                    var datuak = await erantzuna.Content.ReadFromJsonAsync<ApiResponse<LangileaDto>>(JsonAukerak, ct);
                    if (datuak?.DataList is { Count: > 0 } zerrenda)
                        return zerrenda;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested) { }
            catch (JsonException) { }

            return ApiKonfigurazioa.BehinBehinekoLangileak
                .Select((l, i) => new LangileaDto
                {
                    Id = i + 1,
                    Izena = l.Izena,
                    Rola = l.Admin ? "Administratzailea" : "Langilea"
                })
                .ToList();
        }

        private static async Task<ApiError?> ErroreaIrakurriAsync(HttpResponseMessage erantzuna, CancellationToken ct)
        {
            try
            {
                return await erantzuna.Content.ReadFromJsonAsync<ApiError>(JsonAukerak, ct);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                return null;
            }
        }

        public void Dispose() => _http.Dispose();
    }
}
