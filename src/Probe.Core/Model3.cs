namespace Probe.Core;

public sealed class Model3
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model3:{Id}:{Name}";
}
