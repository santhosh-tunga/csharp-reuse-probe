namespace Probe.Core;

public sealed class Model6
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model6:{Id}:{Name}";
}
