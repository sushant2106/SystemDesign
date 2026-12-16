namespace DelegateEvent;
using System.Collections.Generic;

class Cartt
{
    
    private readonly Dictionary<string,int> _items=new();

    private readonly Action<string,int> _onItemAdded;

    public Cartt(Action<string,int> onItemAdded)
    {
        this._onItemAdded=onItemAdded;
    }

    public void Add(string product,int quantity)
    {
        if(_items.TryGetValue(product,out var current))
        {
            _items[product]=current + quantity;
        }
        else
        {
            _items[product]=quantity;
        }

        _onItemAdded(product,_items[product]);
    }
}