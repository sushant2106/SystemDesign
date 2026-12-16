var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

// app.UseWhen(
//     context => context.Request.Query.ContainsKey("username"),
//     branch =>
//     {
//         branch.Run(async context =>
//         {
//             await context.Response.WriteAsync(
//                 "Hello from Middleware branch...");
//         });
//     });

app.UseWhen(context => context.Request.Query.ContainsKey("username"),
app =>
{
    app.Use(async (context,next) =>
    {
        await context.Response.WriteAsync("Hello from MiddleWare branch");
        await next();
    });
}
);


app.Run(async context =>
{
    await context.Response.WriteAsync("Hello from MiddleWare at Main Chain");
});

app.Run();
