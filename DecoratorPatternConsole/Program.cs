namespace DecoratorPatternConsole;

class Program
{
    static void Main(string[] args)
    {
        Fraction fr1 = new Fraction(1, 2);
        Fraction fr2 = new Fraction(3, 4);
        
        Console.WriteLine($"Сложение: {fr1} + {fr2} = {fr1 + fr2}");
        Console.WriteLine($"Вычитание: {fr1} - {fr2} = {fr1 - fr2}");
        Console.WriteLine($"Умножение: {fr1} * {fr2} = {fr1 * fr2}");
        Console.WriteLine($"Деление: {fr1} / {fr2} = {fr1 / fr2}");
        
        Console.WriteLine($"Дробь + число: {fr1} + 2 = {fr1 + 2}");
        Console.WriteLine($"Число + дробь: 2 + {fr1} = {2 + fr1}");

        Console.WriteLine($"Дробь - число: {fr1} - 2 = {fr1 - 2}");
        Console.WriteLine($"Число - дробь: 2 - {fr1} = {2 - fr1}");

        Console.WriteLine($"Дробь * число: {fr1} * 2 = {fr1 * 2}");
        Console.WriteLine($"Число * дробь: 2 * {fr1} = {2 * fr1}");

        Console.WriteLine($"Дробь / число: {fr1} / 2 = {fr1 / 2}");
        Console.WriteLine($"Число / дробь: 2 / {fr1} = {2 / fr1}");
        
        
        
        
        Fraction original = new Fraction(5, 7);
        Fraction clone = (Fraction)original.Clone();
        
        Console.WriteLine($"Оригинал: {original}");
        Console.WriteLine($"Клон: {clone}");
        
        
        
        
        IFraction cached = new CachedFraction(new Fraction(1, 2));
        
        Console.WriteLine($"Исходное значение: {cached.GetValue()}");
        Console.WriteLine($"Повторное получение: {cached.GetValue()}");
        
        
        cached.SetNumerator(3);
        Console.WriteLine($"Повторное получение после изменения числителя: {cached.GetValue()}");
        
        cached.SetDenominator(3);
        Console.WriteLine($"Повторное получение после изменения знаменателя: {cached.GetValue()}");
    }
}