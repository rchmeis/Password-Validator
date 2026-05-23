using System.ComponentModel;
using System.Diagnostics.Metrics;

namespace Password_Validator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("Indtast dit password og afslut med enter: ");
            Console.ResetColor();
            string input = Console.ReadLine();

            bool length = Check.Length(input);
            bool uppercase = Check.Uppercase(input);
            bool lowercase = Check.Lowercase(input);
            bool symbols = Check.Symbols(input);
            bool numbers = Check.Numbers(input);
            bool identical4 = Check.Identical4(input);
            bool consecutive4 = Check.Consecutive4(input);


            bool allReqMet = length && uppercase && lowercase && symbols && numbers;

            
            if (allReqMet && !identical4 && !consecutive4)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Your password is strong and secure");
                Console.ResetColor();
            }
            else if ((allReqMet && identical4 ) || (allReqMet && consecutive4))
                {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Your password is weak. \nYou have 1) repeated the same character four times or more, \nor 2) written 4 consecutive letters ");
                Console.ResetColor();
            }
            else { Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Your password is invalid. Check the requirements again");
                Console.ResetColor();
            }

        }
    }
}
