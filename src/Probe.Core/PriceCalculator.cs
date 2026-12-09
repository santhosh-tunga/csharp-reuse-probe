namespace Probe.Core;

public static class PriceCalculator
{
    public static decimal Total(decimal unitPrice, int quantity)
    {
        return unitPrice * quantity;
    }
}
