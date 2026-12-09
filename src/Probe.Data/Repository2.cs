using Probe.Core;

namespace Probe.Data;

public sealed class Repository2
{
    private readonly List<Model2> _items = new();

    public void Add(Model2 item) => _items.Add(item);

    public Model2? Find(int id) => _items.FirstOrDefault(x => x.Id == id);

    public decimal Cost(int qty) => PriceCalculator.Total(2.5m, qty);
}
