using System.Text.Json.Serialization;

namespace PostService.WinClient.Dtos
{
    /// <summary>
    /// Модель даних поштового відправлення для обміну з REST API.
    /// </summary>
    public class ShipmentDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("from")]
        public string SenderName { get; set; } = string.Empty;

        [JsonPropertyName("to")]
        public string RecipientName { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("deliveryType")]
        public int DeliveryMode { get; set; }   // 0 — стандартна, 1 — експрес

        [JsonPropertyName("weight")]
        public decimal WeightKg { get; set; }

        [JsonPropertyName("width")]
        public decimal WidthCm { get; set; }

        [JsonPropertyName("height")]
        public decimal HeightCm { get; set; }

        [JsonPropertyName("depth")]
        public decimal DepthCm { get; set; }

        [JsonPropertyName("value")]
        public decimal DeclaredValue { get; set; }

        [JsonPropertyName("price")]
        public decimal ShippingCost { get; set; }

        // ── Допоміжні обчислювані поля для DataGridView ───────────────
        [JsonIgnore]
        public string DeliveryLabel => DeliveryMode switch
        {
            0 => "Стандартна",
            1 => "Експрес-доставка",
            _ => $"Невідомий ({DeliveryMode})"
        };

        [JsonIgnore]
        public string SizeText => $"{DepthCm:0.#}×{WidthCm:0.#}×{HeightCm:0.#} см";
    }
}
