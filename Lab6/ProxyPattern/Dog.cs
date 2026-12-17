namespace Lab6.ProxyPattern;

public class Dog : IMeowable
{
    public void Meow()
    {
        Console.WriteLine($"собака гав");
    }
}