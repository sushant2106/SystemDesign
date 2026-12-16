using Middleware.CustomMiddleware;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<MyCustomMiddleware>();

builder.Services.AddOpenApi();

var app = builder.Build();



//app.MapGet("/", () => "Hello Sushant!");

// app.Run(async (HttpContext context) =>
// {
//     await context.Response.WriteAsync("Hello");
// });

//MiddleWare 1
app.Use(async (HttpContext context,RequestDelegate next) =>
{
   await context.Response.WriteAsync("From MiddleWare 1 \n");
   await next(context); 
});

//MiddleWare 2
// app.Use(async (HttpContext context,RequestDelegate next) =>
// {
//     await context.Response.WriteAsync("I am 2nd MiddleWare...");
//     await next(context);
// });


//app.UseMiddleware<MyCustomMiddleware>();

app.UseMyCustomMiddleware();

app.UseHelloCustomMiddleware();


//MiddleWare 3  Terminating MiddleWare
app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("From MiddleWare  3..\n");
});

app.Run();







