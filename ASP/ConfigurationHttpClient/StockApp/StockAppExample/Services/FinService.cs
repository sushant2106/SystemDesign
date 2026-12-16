namespace StockAppExample.Services;
using System.Text.Json;
using StockAppExample.ServicesContracts;

public class FinService  : IFinhubService
{
    
    private readonly IHttpClientFactory _httpClientFactory;


    public FinService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory=httpClientFactory;
    }


    public async Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSymbol){

        using (HttpClient httpClient=_httpClientFactory.CreateClient())
        {
            
            HttpRequestMessage httpRequestMessage=new HttpRequestMessage()
            {
              RequestUri =new Uri($"https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token=dc7v2l9r01qvu6b9i900dc7v2l9r01qvu6b9i90g"),
              Method=HttpMethod.Get

            };

            HttpResponseMessage responseMessage=await httpClient.SendAsync(httpRequestMessage);

            Stream stream=responseMessage.Content.ReadAsStream();

            StreamReader streamReader=new StreamReader(stream);

            string response= streamReader.ReadToEnd();
            

            Dictionary<string,object>? responseDictionary=JsonSerializer.Deserialize<Dictionary<string,object>>(response);
            
            if(responseDictionary == null)
            {
                throw new InvalidOperationException("No Response from finhub Server");
            }

            if (responseDictionary.ContainsKey("error"))
            {
                throw new InvalidOperationException((Convert.ToString(responseDictionary["error"])));

            }
             return responseDictionary;

        }
    }






}