namespace Lab6.AnonymousTypes;

/// <summary>
/// Решение задачи №2 - анонимные типы
/// </summary>
public static class AnonymousTypesTask
{
    public static void InitTask()
    {
        Console.WriteLine($"Подзадание 1");
        Book book = new Book("Книга №1", "Автор №1", 1999);

        var anonBook = new
        {
            book.Title,
            book.Author
        };

        Console.WriteLine($"Название: {anonBook.Title}");
        Console.WriteLine($"Автор: {anonBook.Author}");
        
        
        Console.WriteLine($"Подзадание 2");
        Random random = new Random();
        
        var coords = new[]
        {
            new { X = random.Next(-500, 500), Y = random.Next(-500, 500) },
            new { X = random.Next(-500, 500), Y = random.Next(-500, 500) },
            new { X = random.Next(-500, 500), Y = random.Next(-500, 500) },
            new { X = random.Next(-500, 500), Y = random.Next(-500, 500) },
            new { X = random.Next(-500, 500), Y = random.Next(-500, 500) }
        };

        foreach (var coord in coords)
        {
            Console.WriteLine($"X={coord.X} Y={coord.Y}");
        }
    }
}