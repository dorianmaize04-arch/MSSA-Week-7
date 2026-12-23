using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the first word: ");
        string s = Console.ReadLine();

        Console.Write("Enter the second word: ");
        string t = Console.ReadLine();

        Console.WriteLine(IsAnagram(s, t));
    }

    static bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> frequency = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (frequency.ContainsKey(c))
            {
                frequency[c]++;
            }
            else
            {
                frequency.Add(c, 1);
            }
        }

        foreach (char c in t)
        {
            if (!frequency.ContainsKey(c) || frequency[c] == 0)
            {
                return false;
            }

            frequency[c]--;
        }

        return true;
    }
}