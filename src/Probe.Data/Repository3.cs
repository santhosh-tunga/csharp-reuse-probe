using Probe.Core;

namespace Probe.Data;

public sealed class Repository3
{
    private readonly List<Model3> _items = new();

    public void Add(Model3 item) => _items.Add(item);

    public Model3? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(3.5m, qty) + 3m;
}
