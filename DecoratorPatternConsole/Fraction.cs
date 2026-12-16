namespace DecoratorPatternConsole;

/// <summary>
/// Представляет обыкновенную дробь.
/// </summary>
public class Fraction : IFraction, ICloneable, IEquatable<Fraction>
{
    private int _numerator;
    private int _denominator;

    // /// <summary>
    // /// Возвращает числитель дроби.
    // /// </summary>
    // public int Numerator => _numerator;
    //
    // /// <summary>
    // /// Возвращает знаменатель дроби.
    // /// </summary>
    // public int Denominator => _denominator;

    /// <summary>
    /// Создаёт дробь с заданными числителем и знаменателем.
    /// При отрицательном знаменателе переносит знак в числитель.
    /// </summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    /// <exception cref="DivideByZeroException">
    /// Выбрасывается, если знаменатель равен нулю.
    /// </exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException(
                "Знаменатель дроби не может быть равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    public double GetValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public void SetNumerator(int numerator)
    {
        _numerator = numerator;
    }

    /// <summary>
    /// Устанавливает новый знаменатель.
    /// При отрицательном значении переносит знак в числитель.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    /// <exception cref="DivideByZeroException">
    /// Выбрасывается, если знаменатель равен нулю.
    /// </exception>
    public void SetDenominator(int denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель дроби не может быть равен нулю.");
        }

        if (denominator < 0)
        {
            _numerator = -_numerator;
            _denominator = -denominator;
        }
        else
        {
            _denominator = denominator;
        }
    }

    /// <summary>
    /// Возвращает строковое представление дроби.
    /// </summary>
    /// <returns>Строка вида "числитель/знаменатель".</returns>
    public override string ToString()
    {
        return $"{_numerator}/{_denominator}";
    }

    /// <summary>
    /// Сравнивает две дроби по значениям числителя и знаменателя.
    /// </summary>
    /// <param name="other">Другая дробь.</param>
    /// <returns>
    /// true, если числители и знаменатели совпадают.
    /// </returns>
    public bool Equals(Fraction other)
    {
        return _numerator == other._numerator && _denominator == other._denominator;
    }

    /// <summary>
    /// Сравнивает текущий объект с другим объектом
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>true, если объекты представляют одинаковые дроби</returns>
    public override bool Equals(object? obj)
    {
        return obj is Fraction other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_numerator, _denominator);
    }

    /// <summary>
    /// Создаёт копию текущей дроби.
    /// </summary>
    /// <returns>Новый объект Fraction с такими же значениями.</returns>
    public object Clone()
    {
        return new Fraction(_numerator, _denominator);
    }

    // =========================
    // ОПЕРАЦИИ С ДВУМЯ ДРОБЯМИ
    // =========================

    /// <summary>
    /// Складывает две дроби.
    /// </summary>
    public static Fraction operator +(Fraction left, Fraction right)
    {
        return new Fraction(
            left._numerator * right._denominator +
            right._numerator * left._denominator,
            left._denominator * right._denominator);
    }

    /// <summary>
    /// Вычитает одну дробь из другой.
    /// </summary>
    public static Fraction operator -(Fraction left, Fraction right)
    {
        return new Fraction(
            left._numerator * right._denominator -
            right._numerator * left._denominator,
            left._denominator * right._denominator);
    }

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    public static Fraction operator *(Fraction left, Fraction right)
    {
        return new Fraction(
            left._numerator * right._numerator,
            left._denominator * right._denominator);
    }

    /// <summary>
    /// Делит одну дробь на другую.
    /// </summary>
    public static Fraction operator /(Fraction left, Fraction right)
    {
        if (right._numerator == 0)
        {
            throw new DivideByZeroException(
                "Нельзя делить на дробь, равную нулю.");
        }

        return new Fraction(
            left._numerator * right._denominator,
            left._denominator * right._numerator);
    }

    // =========================
    // ОПЕРАЦИИ С ЦЕЛЫМИ ЧИСЛАМИ
    // =========================

    /// <summary>
    /// Складывает дробь с целым числом.
    /// </summary>
    public static Fraction operator +(Fraction left, int right)
    {
        return left + new Fraction(right, 1);
    }

    /// <summary>
    /// Складывает целое число с дробью.
    /// </summary>
    public static Fraction operator +(int left, Fraction right)
    {
        return new Fraction(left, 1) + right;
    }

    /// <summary>
    /// Вычитает целое число из дроби.
    /// </summary>
    public static Fraction operator -(Fraction left, int right)
    {
        return left - new Fraction(right, 1);
    }

    /// <summary>
    /// Вычитает дробь из целого числа.
    /// </summary>
    public static Fraction operator -(int left, Fraction right)
    {
        return new Fraction(left, 1) - right;
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    public static Fraction operator *(Fraction left, int right)
    {
        return left * new Fraction(right, 1);
    }

    /// <summary>
    /// Умножает целое число на дробь.
    /// </summary>
    public static Fraction operator *(int left, Fraction right)
    {
        return new Fraction(left, 1) * right;
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    public static Fraction operator /(Fraction left, int right)
    {
        if (right == 0)
        {
            throw new DivideByZeroException();
        }

        return left / new Fraction(right, 1);
    }

    /// <summary>
    /// Делит целое число на дробь.
    /// </summary>
    public static Fraction operator /(int left, Fraction right)
    {
        return new Fraction(left, 1) / right;
    }
}