namespace DelegateEvent;
using System.Collections.Generic;


record CartItem(string Product, decimal UnitPrice, int Quantity);
record Coupon(string Code, decimal PercentOff);

class Shop
{
    private readonly List<CartItem> _items=new();

    public void Add(CartItem item) => _items.Add(item);

    public decimal CalculateTotal(Func<CartItem, decimal> linetotal)
    {
        decimal sum=0m;
        
        foreach(var item in _items)
        {
            sum+=linetotal(item);

        }
        return sum;

    }


    public decimal CaluclateWithDiscount(Coupon coupon, Func<CartItem, Coupon, decimal> price)
    {
        decimal sum=0m;

        foreach(var item in _items)
        {
            sum+=price(item,coupon);
        }
        return sum;

    }
}