namespace Lab6.DecoratorPattern;


/// <summary>
/// Интерфейс обыкновенное дроби
/// </summary>
public interface IFraction
{
    /// <summary>
    /// Возвращает вещественное значение дроби
    /// </summary>
    /// <returns>Вещественное значение дроби</returns>
    double GetValue();

    /// <summary>
    /// Устанавливает числитель дроби
    /// </summary>
    /// <param name="numerator">Новый числитель</param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает знаменатель дроби.
    /// </summary>
    /// <param name="denominator">Новый знаменатель</param>
    void SetDenominator(int denominator);
}