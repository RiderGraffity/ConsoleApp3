using System.Numerics;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write(" Hi write number from 0 to 9 :");
                int number = int.Parse(Console.ReadLine());
                if (number > 9 || number < 0)
                {
                    Console.WriteLine("The number is out of range.");
                    return;
                }

            }
            catch (FormatException)
            {
                Console.WriteLine("Error");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error");
            }
        }
    }
}