namespace Abstraction;


class CardPayment : Payment
{
    public override void Process() => Console.WriteLine($"Charging card for ${Amount}");
}

class EmailNotification : Notification
{   
    public override int age { get;}
    public string Body {get;}

    public EmailNotification(string recipient,string body,int age) : base(recipient)
    {
        this.age=age;
        this.Body=body;
    }

    public override void send() => Console.WriteLine($"Email to {Recipient}: {Body}");

   // public  static  void Sod() => Console.WriteLine("I am Child Class");

}
abstract class Storage
{
    public abstract string this[int index]
    {
        get;
        set;
    }
}

class ArrayStorage : Storage
{
    private string[] data=new string[3];

    public override string this[int index]
    {
        get { return data[index];}

        set { data[index]=value ;}
    }
}



class Program
{
    static void Main(string[] args)
    {
        var payment = new CardPayment { Amount = 49.99m };
        payment.PrintHolder();
        payment.Process();


        //Payment payment2=new CardPayment {Amount = 31.1m};

        var  email=new EmailNotification("alice@store.com", "Order shipped",age:24);

        email.send();
        Console.WriteLine($"Created at: {email.CreatedAt:o}");

        EmailNotification.Sod();

        ShoppingCart cart=new ShoppingCart();

        Console.WriteLine(cart[0]);
        Console.WriteLine(cart[1]);

        Storage storage=new ArrayStorage();

        storage[0] = "Laptop";
        storage[1] = "Mouse";

        Console.WriteLine(storage[0]);
        Console.WriteLine(storage[1]);
    }
}
