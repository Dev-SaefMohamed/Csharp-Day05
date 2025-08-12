using System;
using System.Linq;

class Program
{
    static void Main()
    {
        #region 1. Print Numbers in a Range

        Console.Write("Enter a positive integer: ");
        int rangeLimit = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= rangeLimit; i++)
        {
            Console.Write(i);
            if (i < rangeLimit) Console.Write(", ");
        }
        Console.WriteLine();

        #endregion

        #region 2. Display Multiplication Table

        Console.Write("\nEnter an integer for multiplication table: ");
        int tableNum = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= 12; i++)
        {
            Console.Write(tableNum * i);
            if (i < 12) Console.Write(", ");
        }
        Console.WriteLine();

        #endregion

        #region 3. List Even Numbers

        Console.Write("\nEnter a number to list even numbers: ");
        int evenLimit = int.Parse(Console.ReadLine()!);

        for (int i = 2; i <= evenLimit; i += 2)
        {
            Console.Write(i);
            if (i + 2 <= evenLimit) Console.Write(", ");
        }
        Console.WriteLine();

        #endregion

        #region 4. Compute Exponentiation

        Console.Write("\nEnter base number: ");
        int baseNum = int.Parse(Console.ReadLine()!);

        Console.Write("Enter exponent: ");
        int exponent = int.Parse(Console.ReadLine()!);

        int powerResult = 1;
        for (int i = 0; i < exponent; i++)
        {
            powerResult *= baseNum;
        }
        Console.WriteLine($"Result: {powerResult}");

        #endregion

        #region 5. Reverse a Text String

        Console.Write("\nEnter a string to reverse: ");
        string text = Console.ReadLine()!;
        char[] reversedText = text.ToCharArray();
        Array.Reverse(reversedText);
        Console.WriteLine(new string(reversedText));

        #endregion

        #region 6. Reverse an Integer Value

        Console.Write("\nEnter an integer to reverse: ");
        string numberStr = Console.ReadLine()!;
        char[] reversedDigits = numberStr.ToCharArray();
        Array.Reverse(reversedDigits);
        Console.WriteLine(new string(reversedDigits));

        #endregion

        #region 7. Longest Distance Between Matching Elements

        Console.Write("\nEnter array elements separated by commas: ");
        int[] array = Console.ReadLine()!
            .Split(',')
            .Select(s => int.Parse(s.Trim()))
            .ToArray();

        int maxDistance = 0;

        for (int i = 0; i < array.Length; i++)
        {
            for (int j = array.Length - 1; j > i; j--)
            {
                if (array[i] == array[j])
                {
                    int distance = j - i - 1;
                    if (distance > maxDistance)
                        maxDistance = distance;
                    break;
                }
            }
        }

        Console.WriteLine($"Longest distance between matching elements: {maxDistance}");

        #endregion

        #region 8. Reverse Words in a Sentence

        Console.Write("\nEnter a sentence: ");
        string sentence = Console.ReadLine()!;
        string[] words = sentence.Split(' ');
        Array.Reverse(words);
        Console.WriteLine(string.Join(" ", words));

        #endregion
    }
}
