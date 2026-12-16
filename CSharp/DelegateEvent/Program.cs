using System.Data;
using System.Globalization;

namespace DelegateEvent;


public delegate void TestDelegate();

delegate decimal PriceAdjuster(decimal subtotal);

delegate void CartObserver(string itemName, decimal itemPrice);

public delegate void Notify();

delegate int Calculator();

record Productt(string Name, decimal Price, int Stock);

class Cart
{
    public CartObserver? OnItemAdded;

    public void AddItem(string name,decimal price)
    {
        OnItemAdded?.Invoke(name,price);
    }
}

class DiscountPolicy
{
    public decimal Percent {get;}
    
    public DiscountPolicy(decimal percent)
    {
        Percent=percent;
    }

    public decimal Apply(decimal subtotal) => subtotal * (1- Percent/100m);

}
class Program
{    
    delegate void MyDelegate(string message);


    public static void SayHello(string message)
    {
        Console.WriteLine(message);
    }

    public static void test()
    {
        Console.WriteLine("I am testing Delegate ..");
    }
    
    static void LogAdded(string itemName,decimal itemPrice)
    {
            Console.WriteLine($"Added {itemName} at {itemPrice:C}");
    }

       static void SendEmail()
    {
        Console.WriteLine("Email sent");
    }

    static void SendSMS()
    {
        Console.WriteLine("SMS sent");
    }

    static void SendPushNotification()
    {
        Console.WriteLine("Push notification sent");
    }

    static int Add()
    {
        Console.WriteLine("Add executed");
        return 10;
    }

    static int Multiply()
    {
        Console.WriteLine("Multiply executed");
        return 20;
    }

    static void Main(string[] args)
    {
        

        MyDelegate obj=SayHello;

        obj("Hi I am Delegate");
        Console.WriteLine(typeof(MyDelegate).BaseType);
      

        //one way
       TestDelegate obj2=new TestDelegate(test);

       obj2();
       
       //another way
       TestDelegate test1=test;

       test1();

       var tenOff=new DiscountPolicy(10m);
       var twentyOff=new DiscountPolicy(20m);

       PriceAdjuster lightDiscount=tenOff.Apply;
       PriceAdjuster heavyDiscount=twentyOff.Apply;


        Console.WriteLine($"10% off 50: {lightDiscount(50m):C}");
        Console.WriteLine($"20% off 50: {heavyDiscount(50m):C}");


        PriceAdjuster adjuster=tenOff.Apply;

        decimal a=adjuster.Invoke(50m);  //equivalent to decimal a=adjuster(50m);

        Console.WriteLine($"a is :{a}");

        CartObserver observer=LogAdded;
        observer.Invoke("HardCover Novel",24.99m);
        observer("Wireless Mouse",19.99m);


       var cart=new Cart();
       Console.WriteLine("----------------------");
       cart.OnItemAdded=LogAdded;

       cart.AddItem("HardCover Novel",24.99m);

       

       cart.AddItem("Wireless Mouse",19.99m);

       Notify notification=SendEmail;

      notification+=SendSMS;
       notification+=SendPushNotification;

       

       notification();


       Calculator calculator=Add;

       calculator+=Multiply;

       Console.WriteLine($"Multi Delegate : {calculator()}");


       var processor=new OrderProcessor(msg => Console.WriteLine($"[LOG] {msg}"));

       processor.Process(1001,79.99m);
       processor.Process(1002,0m);


       var cartt = new Cartt((name, count) => Console.WriteLine($"Cart now has {count} x {name}"));

        cartt.Add("Headphones", 1);
        cartt.Add("Keyboard", 2);
        cartt.Add("Headphones", 1);


        var cache = new ProductCache(() => Console.WriteLine("Reloading product list..."));
        cache.Invalidate();

        var shop=new Shop();

        shop.Add(new CartItem("Headphones", 79.99m, 1));
        shop.Add(new CartItem("Keyboard",   49.99m, 2));

        decimal subtotal=shop.CalculateTotal(item => item.UnitPrice * item.Quantity);
        decimal taxed=shop.CalculateTotal(item => item.UnitPrice * item.Quantity *1.08m);

        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"With tax: {taxed:C}");


        var coupon=new Coupon("SAVE10",10m);

        decimal total=shop.CaluclateWithDiscount(coupon,(item,c)=>
          item.UnitPrice * item.Quantity * (1 - c.PercentOff/100m)
        );

        Console.WriteLine("Total: {total:C}");


        var products = new List<Productt>
        {
            new("Headphones", 79.99m, 12),
            new("Keyboard",   49.99m,  0),
            new("Mouse",      19.99m,  5),
            new("Monitor",   299.99m,  2),
        };

        Predicate<Productt> inStock= p => p.Stock >0;
        Predicate<Productt> isAffordable = p => p.Price < 50m;

       //lambda expression


       Func<int,int> add= x => x*2;
       Func<int,int,int>sub=(a,b) => a-b;

       Console.WriteLine(add(2));

       Console.WriteLine(sub(4,2));

       Action<string> greet=(name) => Console.WriteLine($"Hello {name}");

       greet("Sachin");

       Predicate<int> isBook= a => a>2;

       Console.WriteLine(isBook(3));

       //Lambda with Linq 

       List<int>prices=new(){100, 200, 300, 400, 500 };

       var result=prices.Where(price=>price>250);

       foreach(var price in result)
        {
            Console.WriteLine(price);
        }

        List<CartItem> flipakrt = new()
        {
            new CartItem("Laptop", 50000m, 1),
            new CartItem("Mouse", 1000m, 2),
            new CartItem("Keyboard", 2000m, 1)
        };

        Func<CartItem,decimal>calculateLineTotal=item =>item.UnitPrice * item.Quantity;

        decimal totall=0;

        foreach(var item in flipakrt)
        {
            totall+=calculateLineTotal(item);
        } 


        Console.WriteLine(totall);






        

    }
}
