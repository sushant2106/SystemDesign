using Abstraction;

class ShoppingCart
{
    private string[] items=  { "Laptop", "Mouse", "Keyboard" };

    public string this[int index]
    {
        get {
             return items[index];
        }
    }
}