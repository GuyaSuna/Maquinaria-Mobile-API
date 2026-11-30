using System.Text.Json.Serialization;

namespace Api_Maquinaria.DTOs
{
    public class MensajeDto
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Contenido { get; set; } = string.Empty;
    }
}
