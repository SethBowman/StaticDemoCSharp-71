namespace StaticDemoCSharp_71;

public class MathHelper
{
    //static classes must have all static members\
    public static int FavoriteNumber { get; set; } = 55;

    public static double SubtractDouble(double a, double b)
    {
        return a - b;
    }
}