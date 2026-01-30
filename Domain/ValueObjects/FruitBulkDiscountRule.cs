namespace Domain.ValueObjects
{
    public record FruitBulkDiscountRule(
        string FruitName,
        decimal MinQuantity,
        decimal DiscountPercent
    );
}
