using TPV.DTO;

namespace TPV.Modeloak
{
    /// <summary>GET api/langileak deiaren emaitza: zerrenda edo errore-mezua.</summary>
    public sealed record LangileakEmaitza(List<LangileaDto> Langileak, string? Errorea)
    {
        public bool Ondo => Errorea == null;

        public static LangileakEmaitza Zuzena(List<LangileaDto> langileak) => new(langileak, null);
        public static LangileakEmaitza Akatsa(string mezua) => new(new List<LangileaDto>(), mezua);
    }
}
