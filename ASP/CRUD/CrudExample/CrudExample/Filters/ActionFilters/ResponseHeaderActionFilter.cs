using Microsoft.AspNetCore.Mvc.Filters;

namespace CrudExample.Filters.ActionFilters;


public class ResponseHeaderActionFilter : IAsyncActionFilter,IOrderedFilter
{  
    private readonly ILogger<ResponseHeaderActionFilter> _logger;
    private readonly string Key;
    private readonly string Value;
    
    public int Order {get;set;}

    public ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter>logger,string key,string value,int order){
        _logger=logger;
        Key=key;
        Value=value;
        Order=order;
    }

   

    //After
    // public void OnActionExecuted(ActionExecutedContext context)
    // {
    //    _logger.LogInformation("{FilterName}.{MethodName} method",nameof(ResponseHeaderActionFilter),nameof(OnActionExecuted));
    //    context.HttpContext.Response.Headers[Key]=Value;
    // }
    
    // //before
    // public void OnActionExecuting(ActionExecutingContext context)
    // {
    //     _logger.LogInformation("{FilterName}.{MethodName} method",nameof(ResponseHeaderActionFilter),nameof(OnActionExecuting));
    // }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {  
         _logger.LogInformation("{FilterName}.{MethodName} method",nameof(ResponseHeaderActionFilter),nameof(OnActionExecutionAsync));
        await next();
        _logger.LogInformation("{FilterName}.{MethodName} method",nameof(ResponseHeaderActionFilter),nameof(OnActionExecutionAsync));
       context.HttpContext.Response.Headers[Key]=Value;
    }
}

