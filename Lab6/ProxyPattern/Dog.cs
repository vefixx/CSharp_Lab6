namespace Lab6.ProxyPattern;


/// <summary>
/// Собака
/// </summary>
public class Dog : IMeowable
{
    public void Meow()
    {
        Console.WriteLine($"собака гав");
    }
}