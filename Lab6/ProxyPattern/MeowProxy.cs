namespace Lab6.ProxyPattern;


/// <summary>
/// Мост между пользователем и мяукающим объектом
/// </summary>
public class MeowProxy : IMeowable
{
    private readonly IMeowable _meowObject;

    public MeowProxy(IMeowable meowObject)
    {
        _meowObject = meowObject;
    }
    
    /// <summary>
    /// Количество выполненных мяуканий
    /// </summary>
    public long MeowCount { get; private set; }

    public void Meow()
    {
        _meowObject.Meow();
        MeowCount++;
    }
}