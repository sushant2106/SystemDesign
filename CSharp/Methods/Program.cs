namespace Methods;

class Program
{
    static decimal Calculate(decimal price ,int qty){
        return price * qty;
    }

    static decimal CalculateSubtotal(decimal price,int qty) => price*qty;

    static void PrintGreeting(string name) => Console.WriteLine($"Hi {name}");
    
    //Required Parameters Come Before Optional Ones
    //Positional Arguments Come Before Named Arguments
    static decimal LineTotal(decimal price, decimal quantity, decimal discount,int qty=1)
    {
        return (price * quantity) - discount;
    }

    static void ApplyDiscount(decimal price)
    {
        price=price * 0.9m;
        Console.WriteLine($"Inside method: price = ${price}");   
    }

    static void AddItem(List<string> cart)
{
    cart.Add("Mouse");
    Console.WriteLine($"Inside method: cart has {cart.Count} items");
}  
   static void ReplaceCart(List<string> cart)
{
    cart = new List<string> { "Mouse" };
    Console.WriteLine($"Inside method: cart has {cart.Count} items");
}  
    static int Multiply(int n)
    {
        if (n == 0)
        {
            return  1;
        }
        return n*Multiply(n-1);
    }

    static void ApplyDiscount2(ref int price)
    {
        price=price-10;

        Console.WriteLine($"Inside the inner class price is : {price}");
    }

    static void ComputeDiscount(decimal originalPrice, out decimal discountedPrice, out decimal savings)
{
    discountedPrice = originalPrice * 0.9m;
    savings = originalPrice - discountedPrice;
}   
    public static string FormatProductName(string raw)
{
    return Capitalize(raw.Trim());

    static string Capitalize(string s) =>
        s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1).ToLower();
}
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

    //     decimal total=LineTotal( 49.99m,quantity: 2,discount: 5m);

    //     decimal cartPrice=100m;
    //     ApplyDiscount(cartPrice);
    //     Console.WriteLine($"Back in caller: cartPrice = ${cartPrice}");

       //  var shoppingCart = new List<string> { "Headphones", "Keyboard" };
    //     AddItem(shoppingCart);
    //     Console.WriteLine($"Back in caller: shoppingCart has {shoppingCart.Count} items");
    //     foreach (var item in shoppingCart)
    //    {
    //      Console.WriteLine($"  - {item}");
    //   }

    //     ReplaceCart(shoppingCart);
    //     Console.WriteLine($"Back in caller: shoppingCart has {shoppingCart.Count} items");
    //    foreach (var item in shoppingCart)
    //    {
    //    Console.WriteLine($"  - {item}");
    //    }

  //  Console.WriteLine($"Multiply of 5 : {Multiply(5)}");

    //ref, out & in Parameters
    
    // int cartTotal=100;
    // ApplyDiscount2(ref cartTotal);
    // Console.WriteLine($"After discount: ${cartTotal}");
    
    decimal price = 250m;
    ComputeDiscount(price, out decimal finalPrice, out decimal saved);

    Console.WriteLine($"Final price: ${finalPrice}");
    Console.WriteLine($"You saved: ${saved}");

      
    Console.WriteLine(FormatProductName("  wireless HEADPHONES  "));
    }
}
