namespace Abstraction;
abstract class Notification
{
    public string Recipient {get;}
    public DateTime CreatedAt {get;}

    public abstract int age {get;}

    protected Notification(string recipient)
    {
        Recipient=recipient;
        CreatedAt=DateTime.UtcNow;
    }

    public abstract void send();


    public static void  Sod() => Console.WriteLine("I am Parent SOD");


}