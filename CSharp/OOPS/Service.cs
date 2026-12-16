

public class Service
{
    
    decimal total;

    void Recalculate()
    {
        total=0m;
    }

    public decimal GetTotal() => total;

    public void AddCharge(decimal amount)
    {
        total+=amount;
        Recalculate();
    }

    public int count;
}