namespace INTERFACES;

interface IDiscountable
{
    decimal CalculateDiscount(decimal subtotal);

  
}

class PercentageDiscount : IDiscountable
{
    public decimal Percent {get;}


    public PercentageDiscount(decimal percent)
    {
        Percent=percent;
    }

    public decimal CalculateDiscount(decimal subtotal) => subtotal * Percent;
}

interface IProduct
{
    string Name {get;}

    decimal Price {get;set;}

    void ApplyDiscount(decimal percent);

    // string this[int reviewIndex] {get;}

    // event EventHandler PriceChanged;


}

class Product : IProduct
{
     public string Name {get;}
     public decimal Price {get;set;}

     public Product(string name,decimal price)
    {
        Name=name;
        Price=price;
    }

    public void ApplyDiscount(decimal percent)
    {
        Console.WriteLine($"{percent} is Product");
    }
}

// interface IShippable
// {
//     static readonly decimal MinShippingWeight=0.1m;

//     static decimal CalculateBaseFee(decimal weight) => Math.Max(weight,MinShippingWeight) * 0.50m;

//     void Ship(string address);
// }

// interface IShippable
// {
//     string Lable {get;}
//     void Ship(string address);
// }

// class Order : IShippable
// {
//     public string OrderId {get; init;}="";

//     public string Lable => $"Order {OrderId}";

//     public void Ship(string address) => Console.WriteLine($"Order {OrderId} shipping to {address}");
// }

// class GiftBox : IShippable
// {
//     public string Recipient { get; init; } = "";
//     public string Label => $"Gift for {Recipient}";
//     public void Ship(string address) =>
//         Console.WriteLine($"Gift box for {Recipient} shipping to {address}, with bow");
// }


// class Subscription : IShippable
// {
//     public string PlanName { get; init; } = "";
//     public string Label => $"Subscription: {PlanName}";
//     public void Ship(string address) =>
//         Console.WriteLine($"Subscription welcome kit for '{PlanName}' shipping to {address}");
// }


interface IMovie
{
      void ApplyDiscount(decimal percent);
}

class Movie : IMovie
{
    void IMovie.ApplyDiscount(decimal percent)
    {
        Console.WriteLine($"Disccount applied: {percent} %");
    }
}

interface IPrinter
{
    void Start();
}

interface IScanner
{
    void Start();
}

class Machine : IPrinter,IScanner
{
    void IPrinter.Start()
    {
        Console.WriteLine("Printer starting...");
    }

       void IScanner.Start()
    {
        Console.WriteLine("Scanner starting...");
    }


}
class Program
{
    static void Main(string[] args)
    {   

        IDiscountable discountable=new PercentageDiscount(0.10m);
        decimal off = discountable.CalculateDiscount(80m);
        Console.WriteLine($"You save: {off:C}");

        IProduct iproduct=new Product(name:"Sachin",price:100m);

        iproduct.ApplyDiscount(percent:20m);


        // decimal fee=IShippable.CalculateBaseFee(2.4m);
        // Console.WriteLine($"Base fee: {fee:C}");

        Movie movie=new Movie();

         
        IMovie movie1=movie;

        movie1.ApplyDiscount(10m);

        Machine machine=new Machine();

        IPrinter printer=machine;

        IScanner scanner=machine;

        printer.Start();
        scanner.Start();
     
        


    }
}
