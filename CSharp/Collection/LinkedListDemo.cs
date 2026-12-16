using Collection;
using System.Collections.Generic;


public class LinkedListDemo
{
    
    public static void getLinkedList()
    {

        LinkedList<string> names=new LinkedList<string>();

        names.AddFirst("alice");

        names.AddLast("Charlie");

        names.AddLast("David");

        LinkedListNode<string> charlie = names.Find("Charlie")! ;
         if(charlie != null)
        {
             names.AddBefore(charlie, "Bob");


        names.AddAfter(charlie, "Eve");
        }

        foreach(string name in names)
        {
            Console.WriteLine(name);
        }

        Console.WriteLine("First: "+ names?.First?.Value);

        Console.WriteLine("Last: " + names?.Last?.Value);
         
         
        // LinkedListNode<string> node=names.Find("Charlie");
        // LinkedListNode<string> lastNode = names.FindLast("Charlie");
       
        // 11. Previous - Get previous node
      //  Console.WriteLine("Previous: " + node.Previous.Value);

        // 12. Next - Get next node
        //Console.WriteLine("Next: " + node.Next.Value);

        Console.WriteLine("Contains Bob: "+ names?.Contains("Bob"));

        names?.Remove("Bob");

        //   names.Remove(node);

        // 16. RemoveFirst() - Remove first node
        // names.RemoveFirst();

        // // 17. RemoveLast() - Remove last node
        // names.RemoveLast();
        
        // 19. CopyTo() - Copy elements to array
        // string[] array = new string[names.Count];
        // names.CopyTo(array, 0);

        // Console.WriteLine("Array:");
        // foreach (string item in array)
        // {
        //     Console.WriteLine(item);
        // }

        // // 20. Clear() - Remove all elements
        // names.Clear();



    }
}