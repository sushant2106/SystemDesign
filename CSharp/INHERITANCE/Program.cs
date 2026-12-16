using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;

namespace INHERITANCE;

class Product
{
    public string Name = "";
    public decimal Price;
    public int Stock;

    protected int id;

    public void PrintSummary()
    {
        Console.WriteLine($"{Name}: ${Price} ({Stock} in stock)");
    }

    public decimal GetDiscountedPrice(decimal rate)
    {
        return Price * (1m - rate);
    }

    public bool IsInStock() => Stock > 0;
}


class Book : Product
{
    public string Author = "";
    public int Pages;
}

class Electronics : Product
{
    public int WarrantyMonths;
    public int PowerWatts;
}

class Productt
{
    public string name ;
    public decimal price ;

    public void Describe() => Console.WriteLine("I am Productt Class..");

    public Productt(string name,decimal price)
    {
        this.name=name;
        this.price=price;
    }

    public void PrintLabel()
    {
        Console.WriteLine($"{name} - ${price}");
    }

    public override string ToString() => $"{this.name} and  {this.price}";


}

class Animal
{
    
}

class Dog : Animal
{
    
}
class Bookk : Productt
{
    public string Author;

    public new void Describe()
    {  
        base.Describe();
       Console.WriteLine("I am Book Class"); 
    } 

    public Bookk(string name,decimal price ,string author) : base(name, price)
    {
        Author=author;
    }

    public void PrintFullInfo()
    {
        base.PrintLabel();
        Console.WriteLine($"By {Author}");

        Console.WriteLine($"price is {base.price}");
    }
}

class EBook : Bookk
{   

      public EBook(string name,decimal price ,string author) : base(name, price,author)
    {
       
    }
    public new void Describe()
    {
        base.Describe();
        Console.WriteLine("I am EBook");
        
    }
}

class School
{
    public string name;
    public int age;

    public School(string name,int age)
    {
        this.name=name;
        this.age=age;
    }

    public virtual void Describe() =>  Console.WriteLine("I am School");

    //public virtual string Describe() =>     "I am school";

}

class PlaySchool: School
{
    
    public PlaySchool(string name,int age) : base(name, age)
    {
        
    }
     

    
    public override void Describe() => Console.WriteLine("I am PlaySchool");
}

class CartItem
{
    public void PrintLabel()
    {
        Console.WriteLine("Generic cart item");
    }
}

class GiftCard : CartItem
{
    public new void PrintLabel()
    {
        Console.WriteLine("Gift card");
    }
}

class Account
{
    public int Id { get; }

    public Account(int id)
    {
        Id = id;
        Console.WriteLine($"  Account ctor: Id={Id}");
    }
}

class Customer : Account
{
    public string Name { get; }

    public Customer(int id, string name) : base(id)
    {
        Name = name;
        Console.WriteLine($"  Customer ctor: Name={Name}");
    }
}

class PremiumCustomer : Customer
{
    public decimal DiscountRate { get; }

    public PremiumCustomer(int id, string name, decimal discountRate)
        : base(id, name)
    {
        DiscountRate = discountRate;
        Console.WriteLine($"  PremiumCustomer ctor: DiscountRate={DiscountRate:P0}");
    }
}

sealed class OrderConfirmation
{
    public int OrderId {get;}
    public string CustomerName  {get;}

    public OrderConfirmation(int orderId,string customerName)
    {
        this.OrderId=orderId;
        this.CustomerName=customerName;
    }

    public void Print()
    {
        Console.WriteLine($"Order #{OrderId} confirmed for {CustomerName}.");
    }
    
}

class Customerr
{
    public string Name { get; }
    public string Email { get; }
    public bool IsVerified { get; }

    public Customerr(string name)
        : this(name, "", false)
    {
    }

    public Customerr(string name, string email)
        : this(name, email, false)
    {
    }

    public Customerr(string name, string email, bool isVerified)
    {
        Name = name;
        Email = email;
        IsVerified = isVerified;
    }
}

public class Base
{
    public virtual void DoWork(){}

}

public class Middle : Base
{
    public sealed override void DoWork()
    {
       // base.DoWork();
    }

}

class Leaf : Middle
{
   // public override void DoWork();
}

record Order(int Id, decimal Total);

sealed record DigitalOrder(int Id, decimal Total, string DownloadUrl)
    : Order(Id, Total);


class Program
{
    static void Main(string[] args)
    {
        // var novel = new Book();
        // novel.Name = "Dune";
        // novel.Price = 14.99m;
        // novel.Stock = 25;
        // novel.Author = "Frank Herbert";
        // novel.Pages = 688;

        // var laptop = new Electronics();
        // laptop.Name = "Laptop";
        // laptop.Price = 999.00m;
        // laptop.Stock = 5;
        // laptop.WarrantyMonths = 24;
        // laptop.PowerWatts = 65;

        // novel.PrintSummary();
        // laptop.PrintSummary();

        // Console.WriteLine($"Novel discounted: ${novel.GetDiscountedPrice(0.10m)}");
        // Console.WriteLine($"Laptop in stock?  {laptop.IsInStock()}");

    //     Product p=new Book();
    
    //     p.Name = "Dune";
    //    p.Price = 14.99m;
    //     p.Stock = 25;
    //     // p.Author = "Frank Herbert";
    //     // p.Pages = 688;

    //     Book b=(Book)p;

        // Product p1=new Product();
        // p1.id=23;

        Bookk bookk=new Bookk("Clean Code", 29.99m, "Robert Martin");
        bookk.PrintLabel();
        Console.WriteLine($"Author: {bookk.Author}");

        bookk.PrintFullInfo();
        Console.WriteLine("---------------------------");

        EBook eBook=new EBook("CSharp", 29.99m, "Robert Martin");

        eBook.Describe();

        Console.WriteLine("---------------------------");

        PlaySchool playSchool=new PlaySchool("dav",23);
        playSchool.Describe();

        Console.WriteLine("---------------------------");

        GiftCard item = new GiftCard();
        item.PrintLabel();


        Console.WriteLine("---------------------------");


        PremiumCustomer premiumCustomer=new PremiumCustomer(1,"Samsung",3m);


        Console.WriteLine("---------------------------");

        var c1 = new Customerr("Alice");
        var c2 = new Customerr("Bob", "bob@example.com");
        var c3 = new Customerr("Carol", "carol@example.com", true);

        Console.WriteLine($"{c1.Name}: email='{c1.Email}', verified={c1.IsVerified}");
        Console.WriteLine($"{c2.Name}: email='{c2.Email}', verified={c2.IsVerified}");
        Console.WriteLine($"{c3.Name}: email='{c3.Email}', verified={c3.IsVerified}");

        Console.WriteLine("-----------------");

        var order = new DigitalOrder(101, 19.99m, "https://example.com/file.zip");
        Console.WriteLine(order);


        Console.WriteLine("-----------------");


        Animal animal=new Dog();

        Animal animalactual=new Animal();

        Dog dog1=new Dog();

        Console.WriteLine(animal is Dog);
        Console.WriteLine(animal is Dog dog);

        Console.WriteLine(animalactual is Dog);

       //Console.WriteLine(dog1 is animal);




        









    }
}
