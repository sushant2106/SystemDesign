using ConfigurationExample;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

//adding as Service

//Supply an object of WeatherApiOptions with 'weatherapi' section as service

builder.Services.Configure<WeatherApiOptions>(builder.Configuration.GetSection("weatherapi"));


//load MyOwnConfig.json

builder.Configuration.AddJsonFile(
    "MyOwnConfig.json",
    optional: true,
    reloadOnChange: true
);


var app = builder.Build();


app.UseStaticFiles();
app.UseRouting();

// app.UseEndpoints(endpoints =>
// {
//     endpoints.MapGet("/", async context =>
//     {
//         await context.Response.WriteAsync(app.Configuration["MyKey"]);
//     });
// });

// app.MapGet("/config", async context =>
// {
//     await context.Response.WriteAsync(app.Configuration["MyKey"] ?? "Key Not Found") ;
// });



// app.MapGet("/getValue", async context =>
// {
//     await context.Response.WriteAsync(app.Configuration.GetValue<string>("MyKey","NotFound default Value"));
// });





app.MapControllers();
app.Run();
