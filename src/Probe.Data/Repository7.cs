using Probe.Core;

namespace Probe.Data;

public sealed class Repository7
{
    private readonly List<Model7> _items = new();

    public void Add(Model7 item) => _items.Add(item);

    public Model7? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(7.5m, qty);
}
