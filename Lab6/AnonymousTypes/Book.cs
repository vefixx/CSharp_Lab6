namespace Lab6.AnonymousTypes;

/// <summary>
/// Книга
/// </summary>
public class Book
{
    /// <summary>
    /// Название книги
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Автор книги
    /// </summary>
    public string Author { get; }

    /// <summary>
    /// Год издания книги
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Инициализирует новый экземпляр класса Book
    /// </summary>
    /// <param name="title">Название книги</param>
    /// <param name="author">Автор книги</param>
    /// <param name="year">Год издания</param>
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}