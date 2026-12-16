using System.IO;
using Microsoft.Extensions.Primitives;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// app.MapGet("/",() => "Hello World");


// app.Run(async (HttpContext context) =>
// {
   
//     context.Response.Headers["Content-Type"]="text/html";
//        // context.Response.StatusCode = 200;
//     if(context.Request.Method == "GET")
//     {
//         if (context.Request.Query.ContainsKey("id") )
//         {
//             string? id=context.Request.Query["id"];
//           //  string? User_Agent=context.Request.Headers["User-Agnet"];
//             await context.Response.WriteAsync($"<p>{id}</p>");
//             //await context.Response.WriteAsJsonAsync($"<P>{User_Agent}</P>");

//         }

//         //  if ( context.Request.Headers.ContainsKey("User-Agent"))
//         // {
//         //    // string? id=context.Request.Query["id"];
//         //     string? User_Agent=context.Request.Headers["User-Agent"];
//         //     //wait context.Response.WriteAsync($"<p>{id}</p>");
//         //     await context.Response.WriteAsJsonAsync($"<P>{User_Agent}</P>");

//         // }
//     }
//     string path=context.Request.Path;
//     string method=context.Request.Method;
//     context.Response.Headers["MyKey"]="my value";
   
//     await context.Response.WriteAsync("<h1>Hello</h1>");
//     await context.Response.WriteAsync("<h2>World</h2>");
//     await context.Response.WriteAsync($"<p>{path}</p>");
// });


app.Run(async (HttpContext context) =>
{
    context.Response.ContentType = "text/html";
    context.Response.Headers["MyKey"] = "my value";

    if (context.Request.Query.ContainsKey("id"))
    {
        string? id = context.Request.Query["id"];
        await context.Response.WriteAsync($"<p>{id}</p>");
    }

    if (context.Request.Headers.ContainsKey("AuthorizationKey"))
    {
        string? auth=context.Request.Headers["AuthorizationKey"];
        await context.Response.WriteAsync($"<p>{auth}</p>");

    }

    string path = context.Request.Path;

    await context.Response.WriteAsync("<h1>Hello</h1>");
    await context.Response.WriteAsync("<h2>World</h2>");
    await context.Response.WriteAsync($"<p>{path}</p>");

    StreamReader reader=new StreamReader(context.Request.Body);

    string body=await reader.ReadToEndAsync();
     
    Dictionary<string,StringValues>queryDict=Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(body);

    if (queryDict.ContainsKey("firstname")){
        string? firstname=queryDict["firstname"][0];

    }


});


app.Run();
