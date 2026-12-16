using System.Runtime.CompilerServices;
using EVENT;


class OrderEventArgs : EventArgs
{
    public int OrderId {get;}

    public OrderEventArgs(int orderId)
    {
        OrderId=orderId;
    }
}
class Orderr
{
   public event EventHandler<OrderEventArgs>? OrderPlaced;

   public void PlaceOrder(int orderId)
    {
        
       Console.WriteLine("Order placed!");

       OrderPlaced?.Invoke(this,new OrderEventArgs(orderId));
       

    }   
}