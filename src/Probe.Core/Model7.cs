namespace Probe.Core;

public sealed class Model7
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model7:{Id}:{Name}";
}
