using Probe.Core;
using Probe.Data;

namespace Probe.App;

public sealed class Service2
{
    private readonly Repository2 _repo = new();

    public string Run(int id)
    {
        _repo.Add(new Model2 { Id = id, Name = "item" });
        return _repo.Find(id)?.Describe() ?? "missing";
    }
}
