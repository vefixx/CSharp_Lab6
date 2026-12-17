namespace Lab6.DecoratorPattern;


/// <summary>
/// Класс-декоратор для дроби с кешированием
/// </summary>
public class CachedFraction : IFraction
{
    /// <summary>
    /// Оборачиваемый объект дроби.
    /// </summary>
    private readonly IFraction _fraction;

    /// <summary>
    /// Сохранённое вещественное значение дроби.
    /// </summary>
    private double _cachedValue;

    /// <summary>
    /// Показывает, было ли значение уже вычислено.
    /// </summary>
    private bool _isCached;

    /// <summary>
    /// Создаёт декоратор для указанной дроби.
    /// </summary>
    /// <param name="fraction">Объект, который необходимо обернуть.</param>
    public CachedFraction(IFraction fraction)
    {
        _fraction = fraction;
        _isCached = false;
    }
    
    /// <summary>
    /// Возвращает вещественное значение дроби
    /// При первом вызове вычисляет и сохраняет результат
    /// При последующих вызовах возвращает кэшированное значение
    /// </summary>
    /// <returns>Вещественное значение дроби</returns>
    public double GetValue()
    {
        if (!_isCached)
        {
            _cachedValue = _fraction.GetValue();
            _isCached = true;
        }

        return _cachedValue;
    }
    
    /// <summary>
    /// Устанавливает новый числитель и сбрасывает кэш
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public void SetNumerator(int numerator)
    {
        _fraction.SetNumerator(numerator);
        _isCached = false;
    }
    
    /// <summary>
    /// Устанавливает новый знаменатель и сбрасывает кэш
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public void SetDenominator(int denominator)
    {
        _fraction.SetDenominator(denominator);
        _isCached = false;
    }
}