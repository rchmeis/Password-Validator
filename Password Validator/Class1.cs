using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Password_Validator
{
    
    internal class Check()
    {
        public static char[] UppercaseArray { get; set; }
        public static char[] LowercaseArray { get; set; }
        public static char[] NumbersArray { get; set; }
        public static char[] SymbolsArray { get; set; }

        static Check()
        {
            UppercaseArray = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            LowercaseArray = new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            NumbersArray = new char[] { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            SymbolsArray = new char[] { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', '_', '=', '+', '[', ']', '{', '}', ';', ':', ',', '.', '<', '>', '/', '?', '|' };
        
        }
        


        public static bool Length(string input)         //checking the length of the pw
            { 
                bool length = false;
                if(input.Length >= 12 && input.Length <=64)
                    {
                        length = true;                
                    }
                return length;
        }

        public static bool Uppercase(string input)      //Checking uppercase letters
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

        public static bool Lowercase(string input)  //checking lowercase letters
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

        public static bool Numbers(string input)        //checking numbers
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

        public static bool Symbols(string input)        //checking symbols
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


    }
}
