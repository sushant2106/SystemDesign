using ControllerExample.Controllers;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddTransient<HomeController>();

builder.Services.AddControllers(); //Add All Controller Classes as Services


var app = builder.Build();
app.UseStaticFiles();

app.MapControllers(); //Enable the Routing for Each Action Method 


app.Run();
