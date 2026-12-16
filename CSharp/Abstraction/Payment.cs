namespace Abstraction;
abstract class Payment
{
    
    public decimal Amount {get ; init;}

    public void PrintHolder() => Console.WriteLine($"--- Payment for ${Amount} ---");

    public abstract void Process();

}