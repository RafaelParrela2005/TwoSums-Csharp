
using System;

class ConsoleExtensions
{
    public void Write<T>(int choice, T input, ConsoleColor color)
    {
        Console.ForegroundColor = color;

        switch (choice)
        {
            case 0:
                Console.Write(input);
                break;

            case 1:
                Console.WriteLine(input);
                break;

            default:
                Console.Write(input);
                break;
        }

        Console.ResetColor();
    }
}
