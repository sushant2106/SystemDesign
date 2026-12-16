namespace EVENT;


delegate void Notify();
class Program
{   
    static void SendEmail()
    {
       Console.WriteLine("Email Sent...");
    }

    static void SendEmail(object? sender,OrderEventArgs e)
    {
        Console.WriteLine($"Email sent for Order: {e.OrderId}");
    }

    static void SendMsg()
    {
        Console.WriteLine("Message ...");
    }
    static void Main(string[] args)
    {

        Notify notify=SendEmail;

        notify+=SendMsg;

        notify();

        Order order=new Order();

        order.OrderPlaced+=SendEmail;
        order.OrderPlaced+=SendMsg;

        order.PlaceOrder();

       
         Orderr orderr=new Orderr();

         orderr.OrderPlaced+=SendEmail;

         orderr.PlaceOrder(101);



         Cart cart=new Cart("Ram");

         cart.ItemAdded+=(name,price) => Console.WriteLine($"[log] {name} added at {price:C}");

        cart.AddItem("Headphones", 79.99m);
        cart.AddItem("Keyboard", 49.99m);

        Console.WriteLine($"Total: {cart.Total:C}");




      
    }
}
