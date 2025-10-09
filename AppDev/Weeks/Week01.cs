using AppDev.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDev.Weeks
{
    //You can create Static Classes!!!
    public static class Week01
    {
        #region Primitive Notes
        //Java has 8 Primitive Types
        //byte - 8 bit unsigned interger
        //short - 16 bit integer
        //int - 32 bit integer
        //long - 64-bit interger

        //float - 32-bit floating-point number; 7 points of percision
        //double - 64-bit; 15 points of percision;
        //decimal - 128-bit; 31 points of percision;

        //bool
        //char
        #endregion

        private static int privNumb = 100;

        //Methods are PascalCased
        //data fields are camelCased

        public static void Run()
        {
            DemoParse();
        }

        public static void DemoParse()
        {
            string input = "47";
            int inputAsNumb;
            if (int.TryParse(input, out inputAsNumb))
            {
                Console.WriteLine($"Your number is {inputAsNumb}");
            }
            else {
                Console.WriteLine("Can you even number?");
            }
        }
        public static void DemoInput()
        {
            //Prompt the user for their favorite color.
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.Write("What is your favorite color?\t");
            string? color = Console.ReadLine();

            Console.WriteLine($"Favorite Color: {(color ?? "nada")}");
            
        }
        public static void DemoProperties()
        {
            //Create a Movie variable. and instuatiate it.
            Movie movie = new Movie();
            movie.Title = "Krull";
            movie.Year = 1987;
            Console.WriteLine(movie);
        }
        public static void DemoDay01()
        {            
            sbyte signedByte = -1;
            ushort unsignedShort = 1;
            Console.WriteLine("Open Up The Door!");

        }
    }


 
}
