using System;
using System.Collections.Generic;

class Program
{

    static void Main()
    {
        ConsoleExtensions consoleExtensions = new ConsoleExtensions();

        int[] numbers = { 2, 7, 11, 15 };
        int target = 9;

        Console.Write("LeetCode - ");
        consoleExtensions.Write(1, "Two Sum", ConsoleColor.Red);
        Console.WriteLine();
        Console.Write("Lista: ");
        consoleExtensions.Write(1, (string.Join(", ", numbers)), ConsoleColor.Blue);

        Console.Write("Alvo: ");
        consoleExtensions.Write(1, target, ConsoleColor.Blue);
        Console.WriteLine();

        int[] result = TwoSum(numbers, target);

        if (result.Length == 2)
        {
            Console.Write("Indices encontrados: ");
            consoleExtensions.Write(
                1,
                string.Join(", ", result),
                ConsoleColor.Green
            );

            Console.Write("Valores encontrados: ");
            consoleExtensions.Write(
                1, 
                $"{numbers[result[0]]}, {numbers[result[1]]}",
                ConsoleColor.Magenta
            );
        } else
        {
            consoleExtensions.Write(
                1,
                "ERRO: Combinação não encontrada.",
                ConsoleColor.Red
            );
        }

        Console.ReadKey();
    }

    static int[] TwoSum(int[] numbers, int target)
    {
        Dictionary<int, int> dictionary = new Dictionary<int, int>();

        for (int i = 0; i < numbers.Length; i++)
        {
            int complement = target - numbers[i];

            if(dictionary.ContainsKey(complement))
            {
                return new int[] { dictionary[complement], i};
            }
            
            dictionary[numbers[i]] = i;
        }

        return new int[] { };
    }
}
