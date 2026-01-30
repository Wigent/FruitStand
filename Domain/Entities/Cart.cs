using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Cart
    {
        public IReadOnlyList<CartItem> Items { get; }

        public Cart(IEnumerable<CartItem> items)
        {
            Items = items.ToList();
        }
    }
}
