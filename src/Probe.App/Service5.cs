using Probe.Core;
using Probe.Data;

namespace Probe.App;

public sealed class Service5
{
    private readonly Repository5 _repo = new();

    public string Run(int id)
    {
        _repo.Add(new Model5 { Id = id, Name = "item" });
        return _repo.Find(id)?.Describe() ?? "missing";
    }
}
