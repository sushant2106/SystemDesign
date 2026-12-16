namespace Middleware.CustomMiddleware;

public class MyCustomMiddleware : IMiddleware
{
        
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        await context.Response.WriteAsync("MyCustom MiddleWare -Starts\n");
        
        await next(context);

        await context.Response.WriteAsync("My Custom Middleware-Ends\n");


    }




}

public static class CustomMiddlewareExtesnion
    {
        
        public static IApplicationBuilder UseMyCustomMiddleware( this IApplicationBuilder app )
        {
          var appobj= app.UseMiddleware<MyCustomMiddleware>();

          return appobj;   
        }
    }
