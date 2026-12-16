using System.Reflection.Metadata.Ecma335;

class Car{
    
    private decimal _price;

    public string name {get;set;}="";

    private int _num; 

    public decimal _offer => _price *100;

    // public decimal _offer{get;set;}

    // public decimal Offer
    // {
    //     get
    //     {
    //         return _offer;
    //     }

    //     set
    //     {
    //         _offer=value;
    //     }
    // }

    public int Num
    {
        // get {return _num;}

        // set
        // {
        //     _num=value;
        // }

        get => _num;
        set => _num=value;
    }

    public decimal Price{
        
        get { return _price;}

    set
    {
        if(value < 0)
        {
            throw new ArgumentException("Price can't be negative");
        }
        _price=value;
    }

    }


}