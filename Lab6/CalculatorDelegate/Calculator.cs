namespace Lab6.CalculatorDelegate;

/// <summary>
/// Решение задачи №1 - делегаты
/// </summary>
public static class Calculator
{
    private delegate int MathOperation(int a, int b);
    
    public static void InitTask()
    {
        int a = IoHelper.ReadInt("Введите первое целое число: ");
        int b = IoHelper.ReadInt("Введите второе целое число: ");

        MathOperation add = Add;
        MathOperation subtract = Subtract;
        MathOperation multiply = Multiply;

        Console.WriteLine("Подзадание 1:");
        Console.WriteLine($"{a + b} = {add(a, b)}");
        Console.WriteLine($"{a - b} = {subtract(a, b)}");
        Console.WriteLine($"{a * b} = {multiply(a, b)}");
        
        Console.WriteLine("Подзадание 2:");
        Console.WriteLine($"{a + b} = {Calculate(a, b, add)}");
        Console.WriteLine($"{a - b} = {Calculate(a, b, subtract)}");
        Console.WriteLine($"{a * b} = {Calculate(a, b, multiply)}");
    }
    
    /// <summary>
    /// Выполняет сложение двух целых чисел
    /// </summary>
    /// <param name="a">Первое слагаемое</param>
    /// <param name="b">Второе слагаемое</param>
    /// <returns>Сумма двух чисел</returns>
    private static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Выполняет вычитание двух целых чисел
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность двух чисел.</returns>
    private static int Subtract(int a, int b)
    {
        return a - b;
    }

    /// <summary>
    /// Выполняет умножение двух целых чисел
    /// </summary>
    /// <param name="a">Первый множитель</param>
    /// <param name="b">Второй множитель</param>
    /// <returns>Произведение двух чисел</returns>
    private static int Multiply(int a, int b)
    {
        return a * b;
    }
    
    /// <summary>
    /// Выполняет математическую операцию, переданную в качестве делегата
    /// </summary>
    /// <param name="a">Первой целое число</param>
    /// <param name="b">Второе целое число</param>
    /// <param name="operation">Делегал операции</param>
    /// <returns>Результат выполненной операции</returns>
    private static int Calculate(int a, int b, MathOperation operation)
    {
        return operation(a, b);
    }
}