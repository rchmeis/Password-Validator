using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Password_Validator
{
    
    public class Check()
    {
        public static char[] UppercaseArray { get; set; }
        public static char[] LowercaseArray { get; set; }
        public static char[] NumbersArray { get; set; }
        public static char[] SymbolsArray { get; set; }

        static Check()
        {
            UppercaseArray = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            LowercaseArray = new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            NumbersArray = new char[] { '0','1', '2', '3', '4', '5', '6', '7', '8', '9' };
            SymbolsArray = new char[] { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '[', ']', '{', '}', ';', ':', ',', '.', '<', '>', '/', '?', '|' };
        
        }
        
        public static bool Length(string input)         //checks password length
            { 
                bool length = input.Length > 12 && input.Length < 65; 
                return length;
        }

        public static bool Uppercase(string input)      //Checks for uppercase letters
        {
            bool uppercase = false;
            foreach (char c in input)
            {
                for(int j=0; j<UppercaseArray.Length;j++)
                {
                    if (c == UppercaseArray[j])
                    {
                        uppercase = true;                       
                    }
                }
            }
            return uppercase;
        }

        public static bool Lowercase(string input)  //checks for lowercase letters
        {
            bool lowercase = false;
            foreach (char c in input)
            {
                for(int i=0; i<LowercaseArray.Length;i++)
                {
                    if (c == LowercaseArray[i])
                    {
                        lowercase = true;                        
                    }
                }
            }
            return lowercase;
        }

        public static bool Numbers(string input)        //checks for numbers
        {
            bool numbers = false;
            foreach(char c in input)
            {
                for(int i=0;i<NumbersArray.Length;i++)
                {
                    if (c == NumbersArray[i])
                    {
                        numbers = true;                        
                    }
                }
            }
            return numbers;
        }

        public static bool Symbols(string input)        //checks for symbols
        {
            bool symbols = false;
            foreach(char c in input)
            {
                for(int i=0; i<SymbolsArray.Length;i++)
                {
                    if (c == SymbolsArray[i])
                    {
                        symbols = true;                       
                    }
                }
            }
            return symbols;
        }
        public static bool Identical4(string input)
        {
            bool fourIdentical = false;
            for (int i = 0; i < input.Length - 3; i++)
            {
                if (input[i] == input[i + 1] && input[i] == input[i + 2] && input[i] == input[i + 3])
                {
                    fourIdentical = true;
                    break;
                }
            }
            return fourIdentical;
        }
        public static bool Consecutive4(string input)
        {
            bool consecutive4 = false;
            for (int i = 0; i < input.Length - 3; i++)
            {
                if ((input[i + 1] == input[i] + 1) &&
                    (input[i + 2] == input[i] + 2) &&
                    (input[i + 3] == input[i] + 3))
                {
                    consecutive4 = true;
                    break;
                }
                if ((input[i + 3] == input[i + 2] - 1) &&
                    input[i + 2] == input[i + 1] - 1 &&
                    input[i + 1] == input[i] - 1)
                {
                    consecutive4 = true;
                    break;
                }
            }
            return consecutive4;

        }
    }
}
