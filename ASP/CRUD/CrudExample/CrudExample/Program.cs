using ServiceContracts;
using Services;
using Microsoft.EntityFrameworkCore;
using Entities;
using RepositoryContracts;
using Repositories;
using Serilog;
using Microsoft.AspNetCore.Http.Headers;
using CrudExample.Filters.ActionFilters;



var builder = WebApplication.CreateBuilder(args);

//Logging

// builder.Host.ConfigureLogging(loggingProvider =>
// {
//     loggingProvider.ClearProviders();
//     loggingProvider.AddConsole();
// });

//Built in Login Config 

// builder.Logging.ClearProviders();
// builder.Logging.AddConsole();
// builder.Logging.AddDebug();
// if (OperatingSystem.IsWindows())
// {
//     builder.Logging.AddEventLog();
// }


//lets use SeriLog
builder.Host.UseSerilog((HostBuilderContext context,IServiceProvider services,
LoggerConfiguration loggerConfiguration) =>
{
    loggerConfiguration.ReadFrom.Configuration(context.Configuration) //reading the configuration from json
    .ReadFrom.Services(services);

});


// builder.Services.AddHttpLogging(optiions =>
// {
    
//     optiions.LoggingFields=Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestProperties
//      | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponsePropertiesAndHeaders;
// });

 

// builder.Services.AddControllersWithViews();

//also adding Global Filter
  

builder.Services.AddScoped<ResponseHeaderActionFilter>(serviceProvider =>
    new ResponseHeaderActionFilter(
        serviceProvider.GetRequiredService<ILogger<ResponseHeaderActionFilter>>(),
        "My-Key-From-Global",
        "Value from Global",2));

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<ResponseHeaderActionFilter>();
});

builder.Services.AddScoped<ICountriesService,CountriesService>();
builder.Services.AddScoped<IPersonsService,PersonsService>();

builder.Services.AddDbContext<PersonsDbContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
            );
    
    }
);


builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();

builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IPersonsService, PersonsService>();

var app = builder.Build();


// app.Logger.LogDebug("debug-message");
// app.Logger.LogInformation("infomration-message");
// app.Logger.LogWarning("warning-message");
// app.Logger.LogError("error-message");
// app.Logger.LogCritical("critical-message");

if(builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}


// app.UseHttpLogging();
app.UseStaticFiles(); 
app.UseRouting();
app.MapControllers();


app.Run();
