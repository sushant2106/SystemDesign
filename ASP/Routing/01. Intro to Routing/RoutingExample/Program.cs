var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


//Routing is automatically enabled 

app.MapGet("map3",async (context)=>{
     await context.Response.WriteAsync("In Specific MapGet");
});

app.MapPost("map4",async(context) =>
{
   await context.Response.WriteAsync("In GetPost/map4"); 
});

app.Map("map1",async (HttpContext context) =>
{
    await  context.Response.WriteAsync("In Map1\n");
});

app.Map("map2",async  (context) =>
{
    await context.Response.WriteAsync("In Map2\n");
});


app.MapFallback(async (context) =>
{
    await context.Response.WriteAsync($"Request recived at {context.Request.Path}");
});


app.Run();
