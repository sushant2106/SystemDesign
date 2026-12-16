using System.Collections.Generic;
class Order
{
    public int Id;
    public string? Customer;
    public decimal Total;
    public string? Status;

    public static List<string>  ValidStatuses;

    
    static Order()
    {
        Console.WriteLine("Static constructor running");
        ValidStatuses = new List<string> { "Placed", "Paid", "Shipped", "Delivered", "Cancelled" };
    }

    public Order(int id, string customer, decimal total, string status)
    {
        Id = id;
        Customer = customer;
        Total = total;
        Status = status;
    }

    public Order(int id,string cutomer,decimal total) : this(id,cutomer,total,"Pending"){} 


    public Order(int id,string customer) : this(id, customer, 0m, "Placed"){}
    


}