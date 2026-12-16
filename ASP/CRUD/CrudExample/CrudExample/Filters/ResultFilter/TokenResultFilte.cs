namespace CrudExample.Filters.ResultFilter;
using Microsoft.AspNetCore.Mvc.Filters;

public class TokenResultFilte : IResultFilter
{
    
  public void OnResultExecuted(ResultExecutedContext context)
  {
  }

  public void OnResultExecuting(ResultExecutingContext context)
  {
   context.HttpContext.Response.Cookies.Append("Auth-Key", "A100");
  }
    
}