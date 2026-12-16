class Order
{
    public readonly int OrderId;
    public readonly DateTime CreatedAt;
    public readonly decimal Subtotal;

    public Order(int orderId, decimal subtotal)
    {
        OrderId = orderId;
        CreatedAt = DateTime.UtcNow;     // computed at runtime
        Subtotal = subtotal;
    }

    public void TryToChange()
    {
        // OrderId = 999;   // CS0191: cannot assign to readonly outside ctor
    }
}
