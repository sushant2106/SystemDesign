using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StockAppExample.Models;
using StockAppExample.Services;

namespace StockAppExample.Controllers;

public class HomeController : Controller
{   
    private readonly FinService _finservice;
    private readonly IOptions<TradingOptions> _tradingOptions;

    public HomeController(FinService finService,IOptions<TradingOptions> tradingOptions)
    {
        _finservice=finService;
        _tradingOptions=tradingOptions;
    }

    [Route("/")]
    public async Task<IActionResult> Index()
    {  
        if(_tradingOptions.Value.DefaulStockSymbol == null)
        {
            _tradingOptions.Value.DefaulStockSymbol="AAPL";
        }


      
      var responseDictionary =await _finservice.GetStockPriceQuote(_tradingOptions.Value.DefaulStockSymbol);

 if (responseDictionary == null)
{
    return View("Error");
}

    Stock stock = new Stock()
{
    StockSymbol = _tradingOptions.Value.DefaulStockSymbol,
    CurrentPrice = Convert.ToDouble(responseDictionary["c"]),
    HighestPrice = Convert.ToDouble(responseDictionary["h"]),
    LowestPrie = Convert.ToDouble(responseDictionary["l"]),
    OpenPrice = Convert.ToDouble(responseDictionary["o"])
};
    
        return View(stock);
    }
}