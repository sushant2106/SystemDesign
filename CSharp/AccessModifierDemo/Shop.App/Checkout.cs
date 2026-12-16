public class Cuurency
{
       public string Code {get;}
       public string Symbol {get;}

    public Cuurency(string code,string symbol)
    {
        this.Code=code;
        this.Symbol=symbol;
    }


}

public class Checkout
{
    public static readonly Cuurency DefaultCurrency=new Cuurency("USD","$");
    
    public static readonly DateTime LaunchDate = new DateTime(2026, 1, 1);

    public static readonly Dictionary<string, decimal> CountryTaxRates = new()
    {
        ["US"] = 0.08m,
        ["UK"] = 0.20m,
        ["IN"] = 0.18m
    };

    public static readonly int[] AllowedQuantities = { 1, 2, 5, 10, 25 };
}