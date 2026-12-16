class Product
{
    public string Name {get;set;}="";

    private decimal cost;
    protected decimal Markup {get;set;}=1.5m;

    internal int StockLevel {get;set;}
    protected internal string CategoryCode {get;set;}="GEN";
    private protected string InternalSku {get;set;}="";

    public Product(string name,decimal cost)
    {
        this.Name=name;
        this.cost=cost;
    }

    public decimal Price => cost * Markup;
    
}