public class Product
{
    public string? Name {get; set;}

    public int age {get;init;}

    public int Roll {get;}

    public Product(int roll)
    {
        Roll=roll;
    }

    private string _school="";

    public string School
    {
        get => _school;
        set => _school=value;
    }

    public string Email {get; private set;}="";


    public void ChangeEmial(string email)
    {
        this.Email=email;
    }



}