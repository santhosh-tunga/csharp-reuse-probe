using Probe.Core;
using Probe.Data;

namespace Probe.App;

public sealed class Service3
{
    private readonly Repository3 _repo = new();

    public string Run(int id)
    {
        _repo.Add(new Model3 { Id = id, Name = "item" });
        return _repo.Find(id)?.Describe() ?? "missing";
    }
}
