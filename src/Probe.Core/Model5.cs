namespace Probe.Core;

public sealed class Model5
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model5:{Id}:{Name}";
}
