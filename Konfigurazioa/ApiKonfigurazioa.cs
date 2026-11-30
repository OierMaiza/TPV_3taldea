namespace TPV.Konfigurazioa
{
    /// <summary>
    /// APIaren konfigurazioa. Api3Taldea proiektuaren launchSettings.json-eko helbide bera.
    /// </summary>
    internal static class ApiKonfigurazioa
    {
        public const string OinarriHelbidea = "http://localhost:5299/";

        public const string LoginBidea = "api/auth/login";

        // OHARRA: APIak oraindik ez du langileen zerrenda ematen duen endpoint-ik.
        // Sortzen denean (GET api/langileak), TPVak automatikoki erabiliko du.
        public const string LangileakBidea = "api/langileak";

        // Behin-behinekoa: APIak langileen zerrenda eman arte erabiltzen dena.
        // Izenek datu-baseko "langileak.izena" zutabearekin bat etorri behar dute.
        public static readonly (string Izena, bool Admin)[] BehinBehinekoLangileak =
        {
            ("Ane", false),
            ("Mikel", false),
            ("Leire", false),
            ("Jon", true)
        };
    }
}
