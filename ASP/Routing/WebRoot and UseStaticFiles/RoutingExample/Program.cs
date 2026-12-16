using Microsoft.Extensions.FileProviders;

// var builder = WebApplication.CreateBuilder(
//     new WebApplicationOptions()
//     {
//         WebRootPath="myroot"
//     }
// );

var builder=WebApplication.CreateBuilder();





var app = builder.Build();

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider=new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath , @"myroot")
    ),
     RequestPath = "/files"
});

app.MapGet("/", () => "Hello World!");

app.Run();
