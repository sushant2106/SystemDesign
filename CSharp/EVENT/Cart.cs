using System.Runtime.Serialization;
using EVENT;


delegate void CartItemAddedHandler(string itemName,decimal price);

class Cart
{
    
    public string Owner {get;}
    public decimal Total {get;private set;}

    public event CartItemAddedHandler? ItemAdded;

    public Cart(string owner)
    {
        Owner=owner;
        Total=0m;
    }

    public void AddItem(string itemName,decimal price)
    {
        Total+=price;

        ItemAdded?.Invoke(itemName,price);
    }



}