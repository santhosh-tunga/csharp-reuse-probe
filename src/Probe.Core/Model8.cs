namespace Probe.Core;

public sealed class Model8
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model8:{Id}:{Name}";
}
