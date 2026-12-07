namespace TPV.Diseinua
{
    /// <summary>
    /// Kikara-ren estilo-gidako (V2) kolore-paleta · 60-30-10 araua.
    /// Izenak gidakoak dira: taldean eta kodean izen berak erabiltzen ditugu.
    /// Kolorea ez doa inoiz bakarrik: arrakastak eta erroreak beti ikonoa eta testua daramate.
    /// </summary>
    internal static class Koloreak
    {
        // 60 % · Nagusia: hondoak
        /// <summary>#FAF4EA · Orriaren hondoa.</summary>
        public static readonly Color Krema = Color.FromArgb(0xFA, 0xF4, 0xEA);
        /// <summary>#F1E6D3 · Txartelak eta txandakako atalak.</summary>
        public static readonly Color Oloa = Color.FromArgb(0xF1, 0xE6, 0xD3);
        /// <summary>#E9D9BF · Bereizleak eta txipak (apaingarria). EZ erabili eremu baten ertzerako (ez da 3:1era iristen).</summary>
        public static readonly Color Harea = Color.FromArgb(0xE9, 0xD9, 0xBF);
        /// <summary>Formulario-eremuen eta teklen barrualdea.</summary>
        public static readonly Color Zuria = Color.White;

        // 30 % · Bigarren mailakoa: testua eta egitura
        /// <summary>#2B1A10 · Izenburuak, testua eta orri-oina · 15,3:1.</summary>
        public static readonly Color Espresso = Color.FromArgb(0x2B, 0x1A, 0x10);
        /// <summary>#6B5848 · Oharrak eta deskribapenak · 6,2:1. Testua ez da inoiz hau baino argiagoa.</summary>
        public static readonly Color Txigortua = Color.FromArgb(0x6B, 0x58, 0x48);
        /// <summary>#8C7765 · Formulario-eremuen (eta teklen) ertza · 3,9:1.</summary>
        public static readonly Color Ingerada = Color.FromArgb(0x8C, 0x77, 0x65);

        // 10 % · Azentua eta egoerak
        /// <summary>#9A4F1E · Botoi nagusia eta estekak · 6,0:1.</summary>
        public static readonly Color Kanela = Color.FromArgb(0x9A, 0x4F, 0x1E);
        /// <summary>#7A3E17 · Gainean eta sakatuta · 8,3:1.</summary>
        public static readonly Color KanelaIluna = Color.FromArgb(0x7A, 0x3E, 0x17);
        /// <summary>#4F6B4C · Arrakasta eta berrespenak · 5,9:1.</summary>
        public static readonly Color Salbia = Color.FromArgb(0x4F, 0x6B, 0x4C);
        /// <summary>#B3261E · Erroreak eta abisuak · 6,5:1.</summary>
        public static readonly Color Granada = Color.FromArgb(0xB3, 0x26, 0x1E);

        // Eratorria (gidan ez dago): Salbia botoiaren "sakatuta" egoera, Kanela iluna bezala ilunduta.
        public static readonly Color SalbiaIluna = Color.FromArgb(0x3E, 0x57, 0x3C);
    }
}
