namespace Probe.Core;

public sealed class Model2
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    public string Describe() => $"Model2:{Id}:{Name}";
}
