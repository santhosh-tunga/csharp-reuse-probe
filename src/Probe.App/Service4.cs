using Probe.Core;
using Probe.Data;

namespace Probe.App;

public sealed class Service4
{
    private readonly Repository4 _repo = new();

    public string Run(int id)
    {
        _repo.Add(new Model4 { Id = id, Name = "item" });
        return _repo.Find(id)?.Describe() ?? "missing";
    }
}
