using System.Runtime.InteropServices;

namespace OOPS;
using System;
// class Product
// {
//     public string? Name=" ";
//     public decimal Price;
// }


public record School(string Name, int Age);

class ClassProduct
{
    public string Name {get; init;}="";
    public decimal Price {get;init;}
}

record RecordProduct(string name,decimal Price);

//public record class School(string Name, int Age);

// public record Product
// {
//     public string Name { get; init; } = "";
//     public decimal Price { get; init; }
// }
class Student
{
    public  String? Name;

    public Student(string name)=> this.Name=name;

}
class Program
{
    static void Main(string[] args)
    {
        // Product? notebook =null;
        // if(notebook is not null)
        // {
        //     Console.WriteLine("Okayy its not null");
        // }
        // else
        // {
        //      var first = new Product();
        // first.Name = "Notebook";
        // first.Price = 4.99m;

        // var second = first;     // copies the reference, not the object
        // second.Price = 9.99m;   // modifies the same heap object

        // Console.WriteLine($"first.Price  = {first.Price}");
        // Console.WriteLine($"second.Price = {second.Price}");
        // }

        // Constructor obj=new Constructor(name:"Samsung",price: 100m,stock: 10);

        // Console.WriteLine(obj.Name);

       // Demo demo=new Demo();

    // var mouse=new Car{ name="Mouse",Price=19.99m};
    // Console.WriteLine($"{mouse.name} : {mouse.Price:C}");

    // Cart cart=new Cart
    // {
    //     name="Ram"
    // };

    //   Car car=new Car();
    //   car.name="Shyam";
    //   car.Num=2;
    //   car.Price=10;

    //   Console.WriteLine($"{car.name} {car.Num}");

    // var book = new Product("Clean Code", 20m);
    // Console.WriteLine($"{book.Name}: {book.Price:C}");

    // Service service=new Service();

    // service.AddCharge(49.99m);

    // Console.WriteLine($"Total: {service.GetTotal():C}");



School s1 = new("IPS School", 25);

Console.WriteLine(s1.Name);
Console.WriteLine(s1.Age);


var c1 = new ClassProduct{ Name = "Mouse", Price = 24.99m };
var c2 = new ClassProduct { Name = "Mouse", Price = 24.99m };

var r1 = new RecordProduct("Mouse", 24.99m);
var r2 = new RecordProduct("Mouse", 24.99m);


Console.WriteLine($"Class equality:  {c1.Equals(c2)}");
Console.WriteLine($"Class ==:        {c1 == c2}");
Console.WriteLine($"Record equality: {r1.Equals(r2)}");
Console.WriteLine($"Record ==:       {r1 == r2}");


var original = new School("IPS School", 25);
var discounted = original with { Age = 59 };



    
    


        
    }
}
