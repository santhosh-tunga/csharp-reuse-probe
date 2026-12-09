using Probe.Core;

namespace Probe.Data;

public sealed class Repository1
{
    private readonly List<Model1> _items = new();

    public void Add(Model1 item) => _items.Add(item);

    public Model1? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(1.5m, qty);
}
