using System.Diagnostics;
using System.Text;
using System.Globalization;
public class Basic{

    public void basicString(){
        string product = "Wireless Mouse";
string greeting = "Welcome back!";
string empty = "";

Console.WriteLine(product);
Console.WriteLine(greeting);
Console.WriteLine($"empty length: {empty.Length}");

      //Console.WriteLine(string.empty);  //string.Empty is a static field that holds ""

      Console.WriteLine($"length of String: {product.Length} , last index : {product.Length-1}");

    }

    public void iterationstring()
    {
        string item="Product";

        Console.WriteLine(item[^3]);

        string path = "C:\\Orders\\2026\\receipt.txt";

        Console.WriteLine("Path is : " + path);
        string firstName = "Alice";
        string lastName = "Walker";
        string fullName = firstName + " " + lastName;

        Console.WriteLine(fullName);

        string banner = "Welcome to AlgoMaster Store\nFree shipping on orders over $50\nReturns within 30 days";
        String banner2="""
        Hi ji jeiii,
        okayy
        """;
        Console.WriteLine(banner);

        Console.WriteLine(banner2);

    }

    public void method()
    {
        string raw = "  alice@example.com  ";

       Console.WriteLine("Trim line : " + raw.Trim() +" " + raw.Trim().Length);
       Console.WriteLine(raw + raw.Length);

       string productName = "Wireless Bluetooth Headphones";

       Console.WriteLine(productName.Contains("Bluetooth"));
       Console.WriteLine(productName.Contains("USB"));

       string couponCode = "SUMMER25";
     string category = "electronics/audio/headphones";

     Console.WriteLine(couponCode.StartsWith("SUMMER"));
     Console.WriteLine(category.EndsWith("/headphones"));
     Console.WriteLine(category.StartsWith("clothing"));

     Console.WriteLine(category.IndexOf("/"));
     Console.WriteLine(category.LastIndexOf("/"));
     Console.WriteLine(category.IndexOf("clothing"));

    string items="Sony WH-1000XM5 Wireless Headphones";

    Console.WriteLine(items.Substring(0,3));
    Console.WriteLine(items.Substring(3));
    
    Console.WriteLine(items[0..3]);
    Console.WriteLine(items[..]);
    Console.WriteLine(items[^5..]);
    Console.WriteLine(items[^5]);

    string rawEmail = "ALICE AT EXAMPLE DOT COM";

    string fixedEmail=rawEmail.Replace("AT","@").Replace("DOT",".").ToLower();

    Console.WriteLine(fixedEmail);
        string phone = "5551234567";

string formatted = phone.Insert(0, "(").Insert(4, ") ").Insert(9, "-");
Console.WriteLine(formatted);

string greeting = "Hello, Alice!";
string trimmed = greeting.Remove(5);
Console.WriteLine(trimmed);


string customerEmail = "Alice@Example.COM";

string normalized = customerEmail.ToLowerInvariant();
string shouty = "Sale on now".ToUpper();

Console.WriteLine(normalized);
Console.WriteLine(shouty);

string[] cartItems = { "Headphones", "Keyboard", "Mouse" };

string itemList=string.Join("--",cartItems);

Console.WriteLine(itemList);

string? coupon = null;
string blankInput = "";
string realCode = "SAVE10";

Console.WriteLine(string.IsNullOrEmpty(coupon));
Console.WriteLine(string.IsNullOrEmpty(blankInput));
Console.WriteLine(string.IsNullOrEmpty(realCode));

Console.WriteLine(string.Concat(cartItems));


}

public void stringBuilder()
    {
        string[] items = new string[10000];
for (int i = 0; i < items.Length; i++)
{
    items[i] = $"Item {i}: $9.99";
}

var sw = Stopwatch.StartNew();
string receipt = "";
foreach (string line in items)
{
    receipt += line + "\n";
}
sw.Stop();

Console.WriteLine($"Built receipt of {receipt.Length:N0} chars");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");
    }

  public void builder2()
    {


var empty = new StringBuilder();
var sized = new StringBuilder(64);
var seeded = new StringBuilder("Order: ");
var both = new StringBuilder("Order: ", 64);

Console.WriteLine($"empty:  Length={empty.Length}, Capacity={empty.Capacity}");
Console.WriteLine($"sized:  Length={sized.Length}, Capacity={sized.Capacity}");
Console.WriteLine($"seeded: Length={seeded.Length}, Capacity={seeded.Capacity}");
Console.WriteLine($"both:   Length={both.Length}, Capacity={both.Capacity}");



    var receipt = new StringBuilder();
    receipt.Append("Customer: ");
    receipt.Append("Alice");
    receipt.Append(", Items: ");
    receipt.Append(3);
    receipt.Append(", Total: $");
    receipt.Append(89.97);

    Console.WriteLine(receipt.ToString());
            var line = new StringBuilder();
    line.AppendFormat("{0,-15} x{1,2} @ {2,8:C} = {3,8:C}",
    "Headphones", 2, 49.99m, 99.98m);

    Console.WriteLine(line.ToString());

 
    }

    public void verbatimString()
    {
        string regularPath = "C:\\Orders\\receipts\\2025\\invoice.pdf";
        string verbatimPath = @"C:\Orders\receipts\2025\invoice.pdf";

        string productDescription = @"Wireless Headphones
Active noise cancellation
30-hour battery life
Bluetooth 5.3";

  Console.WriteLine(productDescription);

        Console.WriteLine(regularPath);
        Console.WriteLine(verbatimPath);


string customer = "Alice";
string folder = $@"C:\Orders\receipts\{customer}\2025";
Console.WriteLine(folder);


string customer3 = "Alice";
decimal total = 89.98m;

string orderJson = $$"""
    {
        "customer": "{{customer3}}",
        "total": {{total}},
        "currency": "USD"
    }
    """;

Console.WriteLine(orderJson);
}
  
  public void stringFormat()
    {
        decimal total=1234.5m;
        string customer="Alice";

        string message=string.Format("Customer: {0} Total: {1:C}",customer,total);

        var ordered=new DateTime(2026,11,13,19,14,30);

        Console.WriteLine($"d (short date):       {ordered:d}");
Console.WriteLine($"D (long date):        {ordered:D}");
Console.WriteLine($"t (short time):       {ordered:t}");
Console.WriteLine($"T (long time):        {ordered:T}");
Console.WriteLine($"f (long date + short time): {ordered:f}");
Console.WriteLine($"F (long date + long time):  {ordered:F}");
Console.WriteLine($"g (short date + short time): {ordered:g}");
Console.WriteLine($"G (short date + long time):  {ordered:G}");
Console.WriteLine($"o (round-trip):       {ordered:o}");
Console.WriteLine($"s (sortable):         {ordered:s}");
Console.WriteLine($"u (UTC sortable):     {ordered:u}");
Console.WriteLine($"R (RFC 1123):         {ordered:R}");


var orderedAt = new DateTime(2026, 5, 15, 14, 30, 45);

string receipt = orderedAt.ToString("MMM dd, yyyy 'at' h:mm tt");
string log = orderedAt.ToString("yyyy-MM-ddTHH:mm:ss");

Console.WriteLine($"Receipt: {receipt}");
Console.WriteLine($"Log:     {log}");


}

public void stringComp()
    {
        
    }




}