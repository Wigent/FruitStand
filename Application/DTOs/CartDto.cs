using System.Text.Json.Serialization;

namespace Application.DTOs
{
    public class CartDto
    {
        [JsonPropertyName("items")]
        public required List<CartItemDto> Items { get; init; }
    }
}
