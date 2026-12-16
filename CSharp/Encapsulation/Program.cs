using System.Diagnostics;
using System.Net.ServerSentEvents;

namespace Encapsulation;
class Cart
{
    public string Owner {get;}
    public decimal Total {get;private set;}

    public int ItemCount {get; private set;}

    public Cart(string owner)
    {
        Owner=owner;
    }

    public void AddItem(decimal price)
    {
        if(price <0m ) throw new ArgumentOutOfRangeException(nameof(price));

        Total+=price;
        ItemCount++;
    }


}

class Product
{
    private decimal _price;

    public decimal Price
    {
        get
        {
            return _price;
        }

        set
        {   
            if(value <0m ) throw new ArgumentOutOfRangeException(nameof(value));
            _price=value;
        }
    }


    private int _stockCount;
    
    public int StockCount
    {
        get
        {
            return _stockCount;
        }

        set
        {
            _stockCount=value;
        }
    }
    public string Name {get;init;}="";



}

class Productt
{
    public required string  Name {get; init;}="";

    public Productt(string name)
    {
        Name=name;
    }
}

class Customer
{
    private string _email="";

    public required string Email
    {
        get => _email;
        init
        {
            _email=(value ?? "").Trim().ToLowerInvariant();
            if (_email.Length == 0)
            {
                throw new ArgumentException("Email is required.", nameof(value));
            }

        }
    }
}


public class Money
{
    private readonly decimal _amount;
    private readonly string _currencyCode;

    public Money(decimal amount,string currencyCode)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        _amount = amount;
        _currencyCode = currencyCode;
    }

    public decimal Amount => _amount;
    public string currencyCode => _currencyCode;

    public override string ToString() => $"{_amount:F2} {_currencyCode}";
    

}

class Program
{
    static void Main(string[] args)
    {
         var cart=new Cart("Sachin");

         cart.AddItem(19.99m);
         cart.AddItem(29.99m);

        Console.WriteLine($"{cart.Owner}: {cart.ItemCount} items, total {cart.Total:C}");
        
        Product product=new Product();
        
        product.Price=1000;

        var p=new Product{Name="HeadPhones",Price=79.99m,StockCount=10};

      //  p.StockCount=1000;

      Productt product1=new Productt("Shaym")
      {
          Name="Shaym"
      };

      Console.WriteLine(product1.Name);

    //   product1.Name="Ram"

    Customer c=new Customer{ Email="Alice@Store.COM"};

    var price=new Money(29.99m,"USD");

    Console.WriteLine(price);


   
        
    }
}
