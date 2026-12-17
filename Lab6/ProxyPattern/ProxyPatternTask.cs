namespace Lab6.ProxyPattern;


/// <summary>
/// Решение задачи №4
/// </summary>
public static class ProxyPatternTask
{
    public static void InitTask()
    {
        Console.WriteLine($"Подзадание 1");
        Cat cat = new Cat("Барсик");
        
        Console.WriteLine(cat);
        
        cat.Meow();
        cat.Meow(3);
        
        
        
        Console.WriteLine($"Подзадание 2");
        IMeowable cat1 = new MeowableCat("Кот1");
        IMeowable cat2 = new MeowableCat("Кот2");
        IMeowable cat3 = new MeowableCat("Кот3");
        IMeowable dog1 = new Dog();

        List<IMeowable> meowables = new List<IMeowable>()
        {
            cat1, cat2, cat3, dog1
        };
        
        MakeMeow(meowables);
        
        
        
        Console.WriteLine($"Подзадание 3");
        MeowableCat trackedCat = new MeowableCat("Кот-прокси");
        MeowProxy proxy = new MeowProxy(trackedCat);
        
        List<IMeowable> meowables2 = new List<IMeowable>()
        {
            proxy,
            proxy,
            proxy
        };

        MakeMeow(meowables2);

        Console.WriteLine($"Количество мяуканий у {trackedCat.Name}: {proxy.MeowCount}");
    }
    
    /// <summary>
    /// Вызывает мяуканье у каждого объекта из переданной коллекции
    /// </summary>
    /// <param name="objects">Список мяукающих объектов</param>
    private static void MakeMeow(List<IMeowable> objects)
    {
        foreach (IMeowable obj in objects)
        {
            obj.Meow();
        }
    }
}