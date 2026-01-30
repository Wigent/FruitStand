using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IFruitCatalogue
    {
        Fruit Get(string name);
    }
}
