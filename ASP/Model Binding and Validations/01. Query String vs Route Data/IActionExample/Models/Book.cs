using Microsoft.AspNetCore.Mvc;

namespace IActionExample.Models;

public class Book
{

  //  [FromQuery]  //in case if you want this parameter as only getting from FromQuery
    //then you have to remove it from fucntion input
    public int? id {get;set;}
    
    public string? Author {get;set;}

    public override string ToString()
    {
        return $"Book Object: id {id},Author : {Author}";
    }
}