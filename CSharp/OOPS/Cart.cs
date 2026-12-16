class Cart
{
     public string Owner {get;}
    public decimal Total {get; private set;}
    public int ItemCount {get; private set;}

    public Cart(string owner)
    {
        Owner=owner;
        Total=0m;
        ItemCount=0;
    }

     public void AddItem(decimal price)
    {
        Total += price;
        ItemCount++;
    }

    public void Clear()
    {
        Total = 0m;
        ItemCount = 0;
    }
}