using System.ComponentModel.Design;
using System.Security.Cryptography;

namespace Challenge3._2
{
    internal class Program
    {
        static int SumDigitsInString(string input)
        {
            int letterCount = 0;
            foreach (char c in input)
            {
                if (char.IsDigit(c))
                    letterCount += int.Parse(c.ToString());
            }
            
                return letterCount;
        }
        static void Main(string[] args)
        {
            string testInput = "5q2w3e";
            int output = SumDigitsInString(testInput);
            Console.WriteLine($"The sum of digits in the string are {output}.");
            
        }
    }
}
