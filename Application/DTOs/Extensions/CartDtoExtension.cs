using Domain.Entities;
using Domain.ValueObjects;

namespace Application.DTOs.Extensions
{
    public static class CartDtoExtension
    {
        public static Cart ToCart(this CartDto dto)
        {
            return new Cart(
                dto.Items.Select(i =>
                    new CartItem(
                        FruitName: i.Fruit,
                        Quantity: i.Quantity
                    )
                ).ToList()
            );
        }
    }
}
