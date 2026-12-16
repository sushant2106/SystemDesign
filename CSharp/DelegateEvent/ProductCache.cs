using DelegateEvent;

class ProductCache
{
    
    private readonly Action _onInvalidated;


    public ProductCache(Action onInvalidated)
    {
        _onInvalidated=onInvalidated;
    }

    public void Invalidate()
    {
        Console.WriteLine("Cache Cleared..");
        _onInvalidated();
    }
}