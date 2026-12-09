using Probe.Core;
using Probe.Data;

namespace Probe.App;

public sealed class Service1
{
    private readonly Repository1 _repo = new();

    public string Run(int id)
    {
        _repo.Add(new Model1 { Id = id, Name = "item" });
        return _repo.Find(id)?.Describe() ?? "missing";
    }
}
