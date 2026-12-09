using Probe.Core;

namespace Probe.Data;

public sealed class Repository5
{
    private readonly List<Model5> _items = new();

    public void Add(Model5 item) => _items.Add(item);

    public Model5? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(5.5m, qty);
}
