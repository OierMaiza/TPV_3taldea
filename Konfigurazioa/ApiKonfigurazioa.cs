namespace TPV.Konfigurazioa
{
    /// <summary>
    /// APIaren konfigurazioa. Api3Taldea proiektuaren launchSettings.json-eko helbide bera.
    /// </summary>
    internal static class ApiKonfigurazioa
    {
        public const string OinarriHelbidea = "http://localhost:5299/";

        // POST → izena + PIN-a egiaztatu (langileak.password_hash, BCrypt)
        public const string LoginBidea = "api/auth/login";

        // GET → langile aktiboen zerrenda (langileak taula, aktibo = 1)
        public const string LangileakBidea = "api/langileak";
    }
}
