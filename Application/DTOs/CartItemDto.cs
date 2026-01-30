using System.Text.Json.Serialization;

namespace Application.DTOs
{
    public class CartItemDto
    {
        [JsonPropertyName("fruit")]
        public required string Fruit { get; init; }
        [JsonPropertyName("quantity")]
        public required decimal Quantity { get; init; }
    }
}