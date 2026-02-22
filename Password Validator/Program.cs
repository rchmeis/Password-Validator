using System.ComponentModel;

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

            bool allReqMet = length && uppercase && lowercase && symbols && numbers;



            bool counterBool = false;
            int counter=1;
            string repeats = "";
            for(int i=0;i<input.Length-1;i++)
            {
                if (input[i] == input[i+1])         //this checks for consecutive matches in characters
                {
                    counter++;                      //add 1 if a consecutive match is found
                    if (counter==4)                 
                    {
                        counterBool = true;
                        repeats = input[i].ToString();
                    }
                    else { counter = 1; }          //reset the counter if the chain is broken
                }
            }

            bool continuityBool = false;
            int counter2 = 1;
            for(int i=0;i<input.Length-1;i++)           
            {
                if (input[i + 1] == input[i] + 1)   //checks a sequence
                { 
                    counter2++; 
                    if(counter2==4)
                    {
                        continuityBool = true;                        
                        break;
                    }                    
                }
                else if (input[i + 1] == input[i]-1)
                {
                    counter2++;
                    if(counter2==4)
                    { continuityBool = true;
                        break;
                    }
                }
                else { counter2 = 1; }

            }
            
            if (allReqMet && counter<4 && !continuityBool)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Your password is strong and secure");
                Console.ResetColor();
            }
            else if (allReqMet && counterBool || allReqMet && continuityBool)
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
