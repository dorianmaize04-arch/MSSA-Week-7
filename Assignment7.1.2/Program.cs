using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the first word: ");
        string word1 = Console.ReadLine();

        Console.Write("Enter the second word: ");
        string word2 = Console.ReadLine();

        Console.WriteLine($"Merged string: {MergeAlternately(word1, word2)}");
    }

    static string MergeAlternately(string word1, string word2)
    {
        string result = "";

        int maxLength = Math.Max(word1.Length, word2.Length);

        for (int i = 0; i < maxLength; i++)
        {
            if (i < word1.Length)
            {
                result += word1[i];
            }

            if (i < word2.Length)
            {
                result += word2[i];
            }
        }

        return result;
    }
}
