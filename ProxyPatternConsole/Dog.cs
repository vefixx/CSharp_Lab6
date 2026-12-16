namespace CatConsole;

public class Dog : IMeowable
{
    public void Meow()
    {
        Console.WriteLine($"собака мяу");
    }
}