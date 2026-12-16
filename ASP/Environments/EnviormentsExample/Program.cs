var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
// if(app.Environment.IsDevelopment() || app.Environment.IsStaging())
// {
//     app.UseDeveloperExceptionPage();
// }

//for Cutom Environment 

// if(app.Environment.IsEnvironment("Beta")){
//     app.UseDeveloperExceptionPage();
// }

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
