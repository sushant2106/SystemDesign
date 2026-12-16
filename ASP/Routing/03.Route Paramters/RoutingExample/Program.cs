using RoutingExample.CustomConstraints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
{ 
   options.ConstraintMap.Add("months",typeof(MonthsCustomConstraint))  ;
});


var app = builder.Build();

// app.MapGet("/", () => "Hello World!");

// //


app.Map("files/{filename}.{extension}",async context =>
{   
    string? filename=Convert.ToString(context.Request.RouteValues["filename"]);
    string? extension=Convert.ToString(context.Request.RouteValues["extension"]);

    await context.Response.WriteAsync($"In files - {filename} - {extension}");

});

app.Map("employee/profile/{EmployeeName:length(2,7):alpha=ram}",async context =>
{
    string? employeeName=Convert.ToString(context.Request.RouteValues["EmployeeName"]);
    await context.Response.WriteAsync($"In Employee profile - {employeeName}\n");
});

app.Map("region/srm/{strategy:minlength(3):maxlength(8)=APAC}",async context =>
{
    string? employeeName=Convert.ToString(context.Request.RouteValues["EmployeeName"]);
    await context.Response.WriteAsync($"In Employee profile - {employeeName}\n");
});

app.Map("region/{strategy:length(3,7)=APAC}",async context =>
{
    string? employeeName=Convert.ToString(context.Request.RouteValues["EmployeeName"]);
    await context.Response.WriteAsync($"In Employee profile - {employeeName}\n");
});

//range(10,48)
app.Map("student/age/{age : min(10):max:(40)=18}",async context =>
{  
   int age=Convert.ToInt32(context.Request.RouteValues["age"]);
   await context.Response.WriteAsync($"student age is {age}"); 
});

app.Map("/student/{name=sachin}",async context =>
{

   string? name=Convert.ToString(context.Request.RouteValues["name"]) ;

   await context.Response.WriteAsync($"Name of Student is: {name}");
});


//default Paramter 

app.Map("products/details/{id=1}", async context =>
{
    int id = Convert.ToInt32(context.Request.RouteValues["id"]);
    await context.Response.WriteAsync($"Product details - {id}");
});

app.Map("emea/sps/{limit?}",async context =>
{
    if (context.Request.RouteValues.ContainsKey("limit"))
    {
        int limit=Convert.ToInt32(context.Request.RouteValues["limit"]);
        await context.Response.WriteAsync($"Limit details- {limit}");
    }
    else
    {
        await context.Response.WriteAsync("Limti is not Supplied");
    }


});


//Constrain 

app.Map("product/inventory/{id:int?}",async context =>
{
     if (context.Request.RouteValues.ContainsKey("id"))
    {
        int id=Convert.ToInt32(context.Request.RouteValues["id"]);
        await context.Response.WriteAsync($"id details- {id}");
    }
    else
    {
        await context.Response.WriteAsync("id is not Supplied");
    }
});

app.Map("product/idnumber/{id:int:range(1,1000)=1}",async context =>
{
     if (context.Request.RouteValues.ContainsKey("id"))
    {
        int id=Convert.ToInt32(context.Request.RouteValues["id"]);
        await context.Response.WriteAsync($"id details- {id}");
    }
    else
    {
        await context.Response.WriteAsync("id is not Supplied");
    }
});

//daily digest report

app.Map("daily-digest-report/{reportdate:datetime}",async (context) =>
{
  DateTime reportDate= Convert.ToDateTime(context.Request.RouteValues["reportdate"]);

 await context.Response.WriteAsync($"In daily-digest-report - {reportDate.ToShortDateString()}");
});


app.Map("cities/{cityid:guid}",async (context) =>
{
   Guid cityId=Guid.Parse(Convert.ToString(context.Request.RouteValues["cityid"])!);

    await context.Response.WriteAsync($"City information - {cityId}");
});

//Eg: sales-report/2030/apr

app.Map("sales-report/{year:int:min(1900)}/{month:regex(^(apr|jul|oct|jan)$)}",async context =>
{

     int year = Convert.ToInt32(context.Request.RouteValues["year"]);
 string? month = Convert.ToString(context.Request.RouteValues["month"]);

 if (month == "apr" || month == "jul" || month == "oct" || month == "jan")
 {
  await context.Response.WriteAsync($"sales report - {year} - {month}");
 }
 else
 {
  await context.Response.WriteAsync($"{month} month is not allowed for sales report");
 }
    
});


app.Map("sales-custom/{year:int:min(1900)}/{month:months}",async context =>
{

     int year = Convert.ToInt32(context.Request.RouteValues["year"]);
 string? month = Convert.ToString(context.Request.RouteValues["month"]);

 if (month == "apr" || month == "jul" || month == "oct" || month == "jan")
 {
  await context.Response.WriteAsync($"sales report - {year} - {month}");
 }
 else
 {
  await context.Response.WriteAsync($"{month} month is not allowed for sales report");
 }
    
});













app.MapFallback(async (HttpContext context) =>
{
    await context.Response
    .WriteAsync($"Request recived at {context.Request.Path}");

});



app.Run();
