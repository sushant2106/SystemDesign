
using Asp.Versioning;
using CitiesManager.Web.Entities;
using CitiesManager.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new ProducesAttribute("application/json"));//Response body
    options.Filters.Add(new ConsumesAttribute("application/json")); //Request body
});

builder.Services.AddDbContext<AppliCationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
   );

builder.Services.AddApiVersioning(config =>
{
   config.ApiVersionReader = new UrlSegmentApiVersionReader();

 //   config.ApiVersionReader=new QueryStringApiVersionReader("api-version");

    //config.ApiVersionReader=new HeaderApiVersionReader("api-version");

    //config.DefaultApiVersion = new ApiVersion(1, 0);

    //config.AssumeDefaultVersionWhenUnspecified = true;

}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
}); ;


builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(options =>
//{
//    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "api.xml"));
//});
builder.Services.AddSwaggerGen((options) =>
{

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cities Manager API",
        Version = "v1",
        Description = "This is a sample Cities Manager API",
        Contact = new OpenApiContact
        {
            Name = "Sushant",
            Email = "sushant@example.com"
        }
    });

    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "Cities Manager API",
        Version = "v2",
        Description = "This is a sample Cities Manager API",
        Contact = new OpenApiContact
        {
            Name = "Sushant",
            Email = "sushant@example.com"
        }
    });
}
 );

//builder.Services.AddApiVersioning()
//    .AddApiExplorer(options =>
//    {
//        options.GroupNameFormat = "'v'VVV";
//        options.SubstituteApiVersionInUrl = true;
//    });

var app = builder.Build();



//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseSwagger(); //create endpoints for swagger.json
app.UseSwaggerUI((options) =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Cities Manager API v1");
    options.SwaggerEndpoint("/swagger/v2/swagger.json", "Cities Manager API v2");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
