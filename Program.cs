//make program palindrom checker (reverse strings using loops)
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string to check if it's a palindrome:");
        string? input = Console.ReadLine();
        
        if (input == null)
        {
            Console.WriteLine("Input cannot be null.");
            return;
        }
        
        string reversed = ReverseString(input);

        if (input.Equals(reversed, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"\"{input}\" is a palindrome.");
        }
        else
        {
            Console.WriteLine($"\"{input}\" is not a palindrome.");
        }
    }

    static string ReverseString(string str)
    {
        char[] charArray = new char[str.Length];
        for (int i = 0; i < str.Length; i++)
        {
            charArray[i] = str[str.Length - 1 - i];
        }
        return new string(charArray);
    }
}