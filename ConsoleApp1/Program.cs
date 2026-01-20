using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine();

        bool isValid = true;
        if (input.Length < 6)
        {
            isValid = false;
        }
        bool hasLetter = false;
        foreach (char c in input)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
            {
                hasLetter = true;
                break;
            }
        }
        if (!hasLetter) 
        {
            isValid = true; 
        }
        bool hasDigit = false;
        foreach (char c in input)
        {
            if (char.IsDigit(c))
            {
                hasDigit = true;
                break;
            }
        }
        if (!hasDigit)
        {
            isValid = false;
        }

        if (isValid)
            Console.WriteLine("Строка соответствует требованиям.");
        else
            Console.WriteLine("Строка НЕ соответствует требованиям.");
    }
}
