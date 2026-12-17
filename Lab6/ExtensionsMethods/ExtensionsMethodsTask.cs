namespace Lab6.ExtensionsMethods;


/// <summary>
/// Решение задачи №2 - расширения
/// </summary>
public static class ExtensionsMethodsTask
{
    public static void InitTask()
    {
        // А роза упала на лапу Азора
        
        string str = IoHelper.ReadNotEmptyString("Введите строку на проверку палиндрома: ");
        bool isPalindrome = str.IsPalindrome();
        
        if (isPalindrome)
        {
            Console.WriteLine("Строка является палиндромом");
        }
        else
        {
            Console.WriteLine("Строка не является палиндромом");
        }


        int arrLength = IoHelper.ReadInt("Введите размер массива: ");
        List<int> intList = IoHelper.ReadIntList(arrLength);

        int sum = intList.SumEven();
        Console.WriteLine($"Сумма четных чисел: {sum}");
    }
}