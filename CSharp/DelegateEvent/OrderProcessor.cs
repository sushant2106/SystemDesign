namespace DelegateEvent;


public class OrderProcessor
{
    private readonly Action<string> _log;

    public OrderProcessor(Action<string> log)
    {
        _log=log ?? throw new ArgumentNullException(nameof(log));
    }

    public void Process(int orderId,decimal total)
    {
        _log($"Processing order #{orderId}");

        if(total <= 0m)
        {
           _log($"Order #{orderId} rejected: total must be positive."); 
           return;  
        }

         
          _log($"Order #{orderId} accepted at {total:C}.");

    }
}


