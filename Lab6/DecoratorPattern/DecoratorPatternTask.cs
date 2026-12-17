namespace Lab6.DecoratorPattern;


/// <summary>
/// Решение задачи №5 - дроби
/// </summary>
public class DecoratorPatternTask
{
    public static void InitTask()
    {
        Console.WriteLine($"Подзадание 1");

        Fraction fr1;
        Fraction fr2;
        Fraction fr3;


        try
        {
            fr1 = new Fraction(1, 2);
            fr2 = new Fraction(3, 4);
            fr3 = new Fraction(3, 5);
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine("Нельзя создать дробь, где знаменатель = 0");
            return;
        }
        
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

        var r = (fr1 + fr2) / fr3 - 5;
        Console.WriteLine($"(fr1 + fr2) / fr3 - 5 = {r}");
        
        
        
        Console.WriteLine($"Подзадание 2 и 3");
        Fraction original = new Fraction(5, 7);
        Fraction clone = (Fraction)original.Clone();
        
        Console.WriteLine($"Оригинал: {original}");
        Console.WriteLine($"Клон: {clone}");
        Console.WriteLine($"Одинаковы = {original.Equals(clone)}");
        
        
        
        Console.WriteLine($"Подзадание 4");
        IFraction cached = new CachedFraction(new Fraction(1, 2));
        
        Console.WriteLine($"Исходное значение: {cached.GetValue()}");
        Console.WriteLine($"Повторное получение: {cached.GetValue()}");
        
        
        cached.SetNumerator(3);
        Console.WriteLine($"Повторное получение после изменения числителя: {cached.GetValue()}");
        
        try
        {
            cached.SetDenominator(3);
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine("Нельзя создать дробь, где знаменатель = 0");
            return;
        }
        Console.WriteLine($"Повторное получение после изменения знаменателя: {cached.GetValue()}");
    }
}