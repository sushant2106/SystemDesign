namespace StockAppExample.ServicesContracts;


public interface IFinhubService
{
   Task<Dictionary<string,object>?> GetStockPriceQuote(string stockSymbol);
}