using TPV.DTO;
using TPV.Modeloak;

namespace TPV.Zerbitzuak
{
    /// <summary>Saioa hasi duen langilea gordetzen du aplikazio osoan zehar.</summary>
    public static class Saioa
    {
        public static LangileaDto? UnekoLangilea { get; private set; }

        public static DateTime? HasieraOrdua { get; private set; }

        public static void Hasi(LangileaDto langilea)
        {
            UnekoLangilea = langilea;
            HasieraOrdua = DateTime.Now;
        }

        public static void Itxi()
        {
            UnekoLangilea = null;
            HasieraOrdua = null;
        }
    }
}
