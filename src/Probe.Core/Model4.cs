namespace Probe.Core;

public sealed class Model4
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model4:{Id}:{Name}";
}
