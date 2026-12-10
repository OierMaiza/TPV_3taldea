using System.Text.Json.Serialization;

namespace TPV.Modeloak
{
    /// <summary>APIaren Dtos/LangileaDto.cs-ren ispilua.</summary>
    public class LangileaDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("izena")]
        public string Izena { get; set; } = string.Empty;

        [JsonPropertyName("abizenak")]
        public string Abizenak { get; set; } = string.Empty;

        [JsonPropertyName("rola")]
        public string Rola { get; set; } = string.Empty;

        [JsonIgnore]
        public bool Admin => Rola.Contains("admin", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public string Iniziala => string.IsNullOrWhiteSpace(Izena) ? "?" : Izena.Trim()[0].ToString().ToUpperInvariant();
    }
}
