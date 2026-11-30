using System.Text.Json.Serialization;

namespace TPV.Modeloak
{
    /// <summary>APIaren Dtos/LoginDto.cs-ren ispilua. TPVan pasahitza langilearen PIN-a da.</summary>
    public class LoginDto
    {
        [JsonPropertyName("izena")]
        public string Izena { get; set; } = string.Empty;

        [JsonPropertyName("pasahitza")]
        public string Pasahitza { get; set; } = string.Empty;
    }
}
