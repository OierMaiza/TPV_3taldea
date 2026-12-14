using TPV.DTO;

namespace TPV.Modeloak
{
    public enum LoginEgoera
    {
        Zuzena,
        PinOkerra,
        Blokeatuta,
        Errorea
    }

    public sealed record LoginEmaitza(LoginEgoera Egoera, LangileaDto? Langilea, string Mezua)
    {
        public static LoginEmaitza Ondo(LangileaDto langilea) => new(LoginEgoera.Zuzena, langilea, "Login zuzena");
        public static LoginEmaitza PinOkerra(string? mezua) => new(LoginEgoera.PinOkerra, null, mezua ?? "PIN okerra");
        public static LoginEmaitza Blokeatuta(string? mezua) => new(LoginEgoera.Blokeatuta, null, mezua ?? "Langilea blokeatuta dago");
        public static LoginEmaitza Akatsa(string mezua) => new(LoginEgoera.Errorea, null, mezua);
    }
}
