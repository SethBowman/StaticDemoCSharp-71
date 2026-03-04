namespace StaticDemoCSharp_71;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        var number = MathHelper.FavoriteNumber;
        var solution = MathHelper.SubtractDouble(2.5, 1.7);

        var csharp63 = new Classroom();
        var csharp61 = new Classroom();
        Console.WriteLine(Classroom.Subject);
        
        // var program = new Program();
        // program.Greet("Seth");
        
        Greet("Seth");
    }
    public static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    } 
}