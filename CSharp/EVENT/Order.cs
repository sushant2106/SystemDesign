using System.Diagnostics;
using EVENT;

class Order
{
    public event Action? OrderPlaced;

    public void PlaceOrder()
    {
        Console.WriteLine("Order Placed!");

        OrderPlaced?.Invoke();
    }


}