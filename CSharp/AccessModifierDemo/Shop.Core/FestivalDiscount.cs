using Shop.Core;

public class FestivalDiscount: Discount
{
    public void Test()
    {
        Console.WriteLine(MaxStackable);

        Console.WriteLine($"InternalRate {InternalRate}");
    }
}