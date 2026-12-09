namespace Probe.Core;

public sealed class Model1
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model1:{Id}:{Name}";
}
