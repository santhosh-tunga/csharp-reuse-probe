using Probe.Core;

namespace Probe.Data;

public sealed class Repository6
{
    private readonly List<Model6> _items = new();

    public void Add(Model6 item) => _items.Add(item);

    public Model6? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(6.5m, qty);
}
