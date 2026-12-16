using Collection;
using System.Collections.Generic;


public class DictionaryDemo
{
    

    public static void getDictionary()
    {
        
        Dictionary<int,string> employees=new Dictionary<int, string>();

        employees.Add(101, "Alice");
        employees.Add(102, "Bob");
        employees.Add(103, "Charlie");

        
        Console.WriteLine("All Employees:");

        employees.ToList().ForEach(x =>
        {
          Console.WriteLine($"{x.Key} : {x.Value}"); 
        });

        foreach(var employe in employees)
        {
            Console.WriteLine(employe.Key + " : " + employe.Value);
        }
       
        Console.WriteLine("Employee 101 :" + employees[101]);

        if(employees.TryGetValue(102,out string? name))
        {
            Console.WriteLine("Found: " + name);
        }

          string result = employees.GetValueOrDefault(999, "Not Found");
        Console.WriteLine(result);

      //  employees.Clear();

        //Console.WriteLine("Count after Clear: " + employees.Count);

        // 19. Comparer - Get key comparison strategy
       // Console.WriteLine("Comparer: " + employees.Comparer);

      
      //  Console.WriteLine("IsReadOnly: " + employees.IsReadOnly);

      foreach(int key in employees.Keys)
        {
            Console.WriteLine(key);
        }

       foreach(string value in employees.Values)
        {
            Console.WriteLine(value);
        }



    }
}