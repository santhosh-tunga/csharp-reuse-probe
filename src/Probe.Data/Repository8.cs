using Probe.Core;

namespace Probe.Data;

public sealed class Repository8
{
    private readonly List<Model8> _items = new();

    public void Add(Model8 item) => _items.Add(item);

    public Model8? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(8.5m, qty);
}
