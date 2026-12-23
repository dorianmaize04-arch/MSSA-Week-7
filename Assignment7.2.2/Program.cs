using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a string: ");
        string s = Console.ReadLine();

        Console.WriteLine("Original string: " + s);
        Console.WriteLine("Reversed vowels: " + ReverseVowels(s));
    }

    static string ReverseVowels(string s)
    {
        char[] chars = s.ToCharArray();

        int left = 0;
        int right = chars.Length - 1;

        while (left < right)
        {
            if (!IsVowel(chars[left]))
            {
                left++;
            }
            else if (!IsVowel(chars[right]))
            {
                right--;
            }
            else
            {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;

                left++;
                right--;
            }
        }

        return new string(chars);
    }

    static bool IsVowel(char c)
    {
        c = char.ToLower(c);

        return c == 'a' || c == 'e' || c == 'i'
            || c == 'o' || c == 'u';
    }
}