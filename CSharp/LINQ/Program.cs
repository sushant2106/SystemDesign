namespace LINQ;

class Product
{
    public string Name {get; set;}="";
    public decimal Price {get;set;}
}

class Customer
{
    public string Name {get; set;}="";
    public string Email {get;set;}="";

}
class Program
{
    static void Main(string[] args)
    {
       
     var products=new List<Product>
     {
         new(){Name="HeadPhones",Price=79.99m},
         new() { Name = "Mouse", Price = 24.99m },
        new() { Name = "Keyboard", Price = 149.99m },
     };

    // List<Product> affordablel=new List<Product>();

    //  foreach(var p in products)
    //     {
    //         if(p.Price < 50m)
    //         {
    //             affordablel.Add(p);
    //         }
            
    //     }

    var affordablel=products.Where(p=>p.Price<50m).ToList();



          foreach (var p in affordablel)
            Console.WriteLine($"{p.Name} at {p.Price:C}");



  var names=new List<string>{ "Headphones", "Mouse", "Keyboard" };
  Console.WriteLine($"List count starting with H: {names.Count(n=>n.StartsWith("H"))}");

    var stock = new Dictionary<string, int>
        {
            ["Headphones"] = 5,
            ["Mouse"] = 12,
            ["Keyboard"] = 0,
        };
        Console.WriteLine($"Items in stock: {stock.Count(kv => kv.Value > 0)}");

        var prices=new List<decimal>{29.99m, 14.50m, 79.99m};

        var cheap=prices.Where(p=>p<30m);

        foreach(var p in cheap)
        {
            Console.WriteLine($"{p:C}");
        }



      var customer=new List<Customer>
      {
          new() { Name = "Alice",   Email = "alice@example.com" },
        new() { Name = "Bob",     Email = "bob@example.com" },
            new() { Name = "Anika",   Email = "anika@example.com" },
            new() { Name = "Carlos",  Email = "carlos@example.com" }
      };


      //Method Syntax 
       var methodresult= customer.Where(c => c.Name.StartsWith('A'))
       .OrderBy(c => c.Name).Select(c => $"{c.Name} <{c.Email}>");

       Console.WriteLine("Method syntax: ");
        foreach (var line in methodresult)
            Console.WriteLine($"  {line}");

        var queryResult=from c in customer 
        where c.Name.StartsWith('A')
        orderby c.Name
        select $"{c.Name} <{c.Email}>";

        Console.WriteLine("Query syntax:");
        foreach (var line in queryResult)
            Console.WriteLine($"  {line}");

    
    var ratings=new List<int> {5,4,3,2,1};
    var indexed = ratings.Select((rating, index) => $"Review #{index + 1}: {rating} stars");
     
     foreach (var line in indexed)
        Console.WriteLine(line);


     var taxed=prices.Select(price =>
     {
         decimal tax=price * 0.08m;
         decimal total=price +tax;
          return $"{price:C} + tax = {total:C}";
     });

     foreach(var line in taxed)
        {
            Console.WriteLine(line);
        }

        var money=prices.Select(price =>price *1.08m);

        foreach(var m in money)
        {
            Console.WriteLine(m);
        }



    }
}
