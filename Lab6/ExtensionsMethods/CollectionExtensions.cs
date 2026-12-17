namespace Lab6.ExtensionsMethods;


/// <summary>
/// Класс с методами-расширениями для коллекций
/// </summary>
public static class CollectionExtensions
{
    /// <summary>
    /// Суммирует все четные числа списка
    /// </summary>
    /// <param name="list">Указатель на список</param>
    /// <returns>Сумма четных чисел</returns>
    public static int SumEven(this List<int> list)
    {
        int sum = 0;
        foreach (int num in list)
        {
            if (num % 2 == 0)
            {
                sum += num;
            }
        }

        return sum;
    }
}