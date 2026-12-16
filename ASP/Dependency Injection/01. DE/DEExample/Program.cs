using ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// builder.Services.Add(new ServiceDescriptor(typeof(ICitiesService),
// typeof(CitiesService),ServiceLifetime.Transient));


// builder.Services.Add(new ServiceDescriptor(typeof(ICitiesService),
// typeof(CitiesService),ServiceLifetime.Scoped));


// builder.Services.Add(new ServiceDescriptor(typeof(ICitiesService),
// typeof(CitiesService),ServiceLifetime.Singleton));



// builder.Services.Add(new ServiceDescriptor(typeof(ICitiesService),
// typeof(CitiesService),ServiceLifetime.Scoped));  below are shorthand 

//using shorthand 

//builder.Services.AddTransient<ICitiesService,CitiesService>();

builder.Services.AddScoped<ICitiesService,CitiesService>();

// builder.Services.AddSingleton<ICitiesService,CitiesService>();



var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
