namespace Lab6;


/// <summary>
/// Класс-помощник ввода данных с клавиатуры
/// </summary>
public class IoHelper
{
    /// <summary>
    /// Читает целое число из консоли
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int ReadInt(string prompt)
    {
        int value;
        while (!int.TryParse(ReadNotEmptyString(prompt), out value))
        {
            Console.Write($"Ошибка!");
        }

        return value;
    }
    
    /// <summary>
    /// Считывает строку из консоли, пока пользователь не введет любое значение
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static string ReadNotEmptyString(string prompt)
    {
        string input;
        while (true)
        {
            Console.Write(prompt);
            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Ошибка! Пустая строка.");
            }
            else
            {
                break;
            }
        }

        return input;
    }
    
    /// <summary>
    /// Последовательно считывает значения пользователя из консоли для формирования списка целых чисел
    /// </summary>
    /// <param name="length">Размер списка</param>
    /// <returns>Список целых чисел</returns>
    public static List<int> ReadIntList(int length)
    {
        List<int> list = new List<int>(length);

        int i = 0;
        int value;
        string input;
        while (i < length)
        {
            input = ReadNotEmptyString($"Введите число №{i + 1}: ");
            
            if (!int.TryParse(input, out value))
            {
                Console.Write("Ошибка! Некорректное значение.");
            }
            else
            {
                list.Add(value);
                i++;
            }
        }

        return list;
    }
}