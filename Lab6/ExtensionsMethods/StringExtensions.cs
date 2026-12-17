namespace Lab6.ExtensionsMethods;


/// <summary>
/// Класс с методами-расширениями для строк
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Проверяет строку на палиндром
    /// </summary>
    /// <param name="str">Указатель на строку</param>
    /// <returns>Является ли строка палиндромом</returns>
    public static bool IsPalindrome(this string str)
    {
        // 123321

        string formattedStr = str.ToLower().Replace(" ", "");

        if (string.IsNullOrEmpty(formattedStr))
        {
            return false;
        }
        
        // 123321
        // 012345
        
        
        // l = 3
        // 121
        // 012
        
        int halfLength = formattedStr.Length / 2; // 3
        for (int i = 0; i < halfLength; i++)
        {
            char a = formattedStr[i];
            char b = formattedStr[formattedStr.Length - 1 - i];
            if (a != b)
            {
                return false;
            }
        }

        return true;
    }
}