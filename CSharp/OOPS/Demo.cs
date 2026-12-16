class Demo
{
    public string Field = SetField();

    public Demo()
    {
        Console.WriteLine("Constructor body");
    }

    static string SetField()
    {
        Console.WriteLine("Field initializer");
        return "value";
    }
}