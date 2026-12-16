using System.Runtime;
using System.Security.Cryptography;

namespace Polymorphism;
abstract class Payment
{
    public decimal Amount {get;init;}
    public abstract void Process();
}

class CardPayment : Payment
{
    public override void Process() => Console.WriteLine($"Charging card for ${Amount}");
    
}

class GiftCardPayment : Payment
{
    public override void Process() => Console.WriteLine($"Redeeming gift card for ${Amount}");
 
}

class StoreCreditPayment : Payment
{
    public override void Process() => Console.WriteLine($"Applying store credit for ${Amount}");
}

class OrderProcessor
{
    public void Process(Payment payment) => payment.Process();
}

class CartItem
{
    public string Name  {get;init;}="";
    public virtual decimal CalculateTotal() => 0m;
}

class Product : CartItem
{
    public decimal Price {get;init;}
    public int Quantity {get;init;}
    public override decimal CalculateTotal() => Price * Quantity;
}

class DiscountedProduct : CartItem
{
    public decimal Price {get;init;}
    public int Quantity {get;init;}

    public decimal DiscountPercent { get; init; }

    public override decimal CalculateTotal()
    {
        decimal subtotal = Price * Quantity;
        return subtotal - (subtotal * DiscountPercent / 100m);
    }

}

class GiftWrap : CartItem
{
    public decimal Fee { get; init; }
    public override decimal CalculateTotal() => Fee;
}


class Cartt
{
    public void Add(string product) =>
        Console.WriteLine($"Added product: {product}");

    public void Add(string product, int quantity) =>
        Console.WriteLine($"Added {quantity} of {product}");
}


class Productt
{   
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; }
    public string Category { get; }

    public Productt(string name) : this(name, 0m, 0, "Uncategorized"){}

    public Productt(string name, decimal price)
        : this(name, price, 0, "Uncategorized") { }

    public Productt(string name, decimal price, int stock)
        : this(name, price, stock, "Uncategorized") { }
    public Productt(string name, decimal price, int stock, string category)
    {
        Name = name;
        Price = price;
        Stock = stock;
        Category = category;
    }


}

class Car
{
    public void Add(params string[] products)
    {
        Console.WriteLine($"Added {products.Length} items");
    }
}
class Program
{
    static void Main(string[] args)
    {
        //  var processor=new OrderProcessor();

        // processor.Process(new CardPayment { Amount = 49.99m });
        // processor.Process(new GiftCardPayment { Amount = 25m });
        // processor.Process(new StoreCreditPayment { Amount = 10m });

        
        // Product product=new Product(roll:101)
        // {
        //     age=24
        // };
        // product.Name="Ram ji";

        // product.School="DAV";

        // product.ChangeEmial("test@gmail.com");
    

        

       // Console.WriteLine($"{product.Name} {product.age}");

    //   var cart = new List<CartItem>
    //     {
    //         new Product { Name = "Mug", Price = 12.50m, Quantity = 2 },
    //         new DiscountedProduct { Name = "Notebook", Price = 8m, Quantity = 3, DiscountPercent = 20 },
    //         new GiftWrap { Name = "Gift wrap", Fee = 2.50m }
    //     };

    //     decimal grandTotal = 0m;
    //     foreach (var item in cart)
    //     {
    //         decimal lineTotal = item.CalculateTotal();
    //         Console.WriteLine($"{item.Name}: ${lineTotal}");
    //         grandTotal += lineTotal;
    //     }

    //     Console.WriteLine($"Cart total: ${grandTotal}");

    var cartt=new Cartt();
    cartt.Add("HeadPhones");
    cartt.Add("HeadPhones",3);

    }
}
