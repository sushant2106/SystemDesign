namespace Collection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

class Program
{    
    static decimal SumPrices(IEnumerable<decimal> prices)
    {
        decimal total=0m;
        foreach(var price in prices)
        {
            total+=price;
        }
        return total;
    }

    static void getList()
    {
        var emptyCart=new List<string>();

        var bigCart=new List<string>(capacity:100);

        string[] recent = { "Keyboard", "Mouse", "Monitor" };
        var fromArray = new List<string>(recent);
        
        var wishlist = new List<string> { "Headphones", "Webcam", "Mic" };

        Console.WriteLine($"emptyCart  : Count={emptyCart.Count},  Capacity={emptyCart.Capacity}");
        Console.WriteLine($"bigCart    : Count={bigCart.Count},    Capacity={bigCart.Capacity}");
        Console.WriteLine($"fromArray  : Count={fromArray.Count},  Capacity={fromArray.Capacity}");
        Console.WriteLine($"wishlist   : Count={wishlist.Count},   Capacity={wishlist.Capacity}");
        
        wishlist.Add("bat");

        List<int>agegroup=new List<int>(capacity: 5);

        var clearnac =new List<string> {"Nepal","Bhutan"};

        wishlist.AddRange(clearnac);
        wishlist.AddRange(new[] {"BookMark"});

        wishlist.Insert(1,"Tilocho Base");

        wishlist.InsertRange(wishlist.Count,new[] {"Everest","Nanda Devi"});

        Console.WriteLine(string.Join(" ",wishlist));

          var products = new List<string> { "Pen", "Mug", "Pad", "Bag", "Box" };

        Console.WriteLine($"Last         : {products[^1]}");
        Console.WriteLine($"Second-to-last: {products[^2]}");

        // Range indexer returns a NEW List<string>, not a view.
        List<string> middle = products[1..4];
        Console.WriteLine($"products[1..4]: [{string.Join(", ", middle)}]");

        var orders = new List<string> { "Pen", "Mug", "Pad", "Mug", "Bag" };

         Console.WriteLine($"Contains 'Mug'    : {products.Contains("Mug")}");
        Console.WriteLine($"Contains 'Hat'    : {products.Contains("Hat")}");
        Console.WriteLine($"IndexOf 'Mug'     : {products.IndexOf("Mug")}");
        Console.WriteLine($"LastIndexOf 'Mug' : {products.LastIndexOf("Mug")}");
        Console.WriteLine($"IndexOf 'Hat'     : {products.IndexOf("Hat")}");
        Console.WriteLine($"IndexOf 'Mug' from 2 : {products.IndexOf("Mug", 2)}");



        bool removed=orders.Remove("Mug");

        orders.RemoveAt(2);

        orders.RemoveRange(0,1);

        var letters = new List<string> { "Pen", "Pad", "Mug", "Pin" };

        int removedCount=letters.RemoveAll(item => item.StartsWith("P"));

        var prices = new List<decimal> { 12.50m, 1.99m, 4.99m, 49.00m, 79.99m };

        prices.Sort();

        Console.WriteLine($"Default sort : [{string.Join(" ",prices)}]");

        prices.Sort((a,b) => b.CompareTo(a));

        prices.Reverse();

        var cart = new List<string> { "Pen", "Mug", "Pad" };
        cart.ForEach(item => Console.WriteLine($"- {item}"));


        string[] asArray=cart.ToArray();
        
        var asList=cart.ToList();

    
        Console.WriteLine($"asList is the same instance? {ReferenceEquals(cart, asList)}");


    }
    static void GetCollection()
    {


     var  cartList=new List<string>();
     cartList.Add("Wireless Mouse");
     cartList.Add("USB");

     string[] topCategoriesArray={"Electronics", "Books", "Toys"};

     var topCategoriesList=new List<string> {"Electronics", "Books", "Toys"};

     
    topCategoriesList.Add("Clothing");

    Console.WriteLine($"Array stays at {topCategoriesArray.Length}.");  
    Console.WriteLine($"List grew to {topCategoriesList.Count}.");

    var price=new Dictionary<string, decimal>
    {
         ["SKU-100"] = 19.99m,
    ["SKU-200"] = 49.99m,
    ["SKU-300"] = 9.99m
    };

    Queue<string> qu=new Queue<string>();

    qu.Enqueue("Apple");
    qu.Enqueue("abc");
    
     Console.WriteLine($"Peak eleement is: {qu.Peek()}");

     while(qu.Count != 0)
        {
            qu.Dequeue();
        }
    Console.WriteLine($"Count of Queue is : {qu.Count}");



    }
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        GetCollection();

        decimal[] asArray={19.99m, 49.99m, 9.99m};

        var asList=new List<decimal> {19.99m, 49.99m, 9.99m };
        var asSet=new HashSet<decimal>{19.99m, 49.99m, 9.99m};

        Console.WriteLine($"Array total: {SumPrices(asArray):C}");
        Console.WriteLine($"List total:  {SumPrices(asList):C}");
        Console.WriteLine($"Set total:   {SumPrices(asSet):C}");

        Console.WriteLine(asList[0] +" " +asList[asList.Count-1]);

        getList();


    }
}
