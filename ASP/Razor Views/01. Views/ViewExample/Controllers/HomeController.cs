using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using ViewExample.Models;

namespace ViewExample.Controllers;

public class HomeController : Controller
{
    
    [Route("home")]
    [Route("/")]
    public IActionResult Index()
    {  
        ViewData["appTitle"]="App.NEt Core Demo App";

         Person person=new Person()
    {
        Name="Sachin",
        DateOfBirth=Convert.ToDateTime("2000-07-11"),
        PersonGender=Gender.Male
    } ;

    List<Person>house=new List<Person>()
    {
        new Person() {
        Name = "Sachin",
        DateOfBirth = new DateTime(2000, 7, 11),
        PersonGender = Gender.Male
         },

        new Person(){
        Name = "Priya",
        DateOfBirth = new DateTime(1998, 3, 15),
        PersonGender = Gender.Female
        },

        new()
       {
        Name = "Rahul",
        DateOfBirth = new DateTime(2002, 12, 25),
        PersonGender = Gender.Male
        }

    };
    ViewData["house"]=house;
        return View(); //default Index.cshtml
        //Views/Home/Index.cshtml

        //return new ViewResult() { ViewName ="abc"};

        
    }
}