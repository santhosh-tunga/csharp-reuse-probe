using Probe.Core;

namespace Probe.Data;

public sealed class Repository4
{
    private readonly List<Model4> _items = new();

    public void Add(Model4 item) => _items.Add(item);

    public Model4? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(4.5m, qty);
}
