namespace Lab6.ProxyPattern;



/// <summary>
/// Мяукающий кот
/// </summary>
public class MeowableCat : IMeowable
{
    /// <summary>
    /// Имя кота
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Создаёт нового кота с указанным именем
    /// </summary>
    /// <param name="name">Имя кота.</param>
    public MeowableCat(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Преобразует объект кота в текстовое представление
    /// </summary>
    /// <returns>Строка вида "кот: Имя".</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>
    /// Заставляет кота мяукнуть один раз
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>
    /// Заставляет кота мяукнуть указанное количество раз. Если количество меньше 0, то кот мяукнет 0 раз
    /// </summary>
    /// <param name="n">Количество мяуканий</param>
    public void Meow(int n)
    {
        if (n < 0)
        {
            n = 0;
        }
        
        string meows = string.Join("-", Enumerable.Repeat("мяу", n));

        Console.WriteLine($"{Name}: {meows}!");
    }
}