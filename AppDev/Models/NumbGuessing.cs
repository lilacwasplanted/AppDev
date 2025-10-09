using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDev.Models
{

    public class NumbGuessing
    {
        private static Random rand = new Random();
        private static int randNumb = 0, min = 1, max, guess, tries;
        public static bool isRunning = true;
        public static string user, difficulty;
         enum DIFFICULTY
        {
            EASY,
            Medium,
            HARD
        } 
        
      public static void Run()
        {
            GuessingGame();

        }
        public static void GuessingGame() 
        {
            Console.Clear();
            Console.WriteLine("Hello! Welcome to my guessing game! There are three diffrent difficulites to try.");
            Console.WriteLine("Easy", ConsoleColor.Green);
            Console.WriteLine("Medium", ConsoleColor.Yellow);
            Console.WriteLine("Hard", ConsoleColor.Red);
            Console.Write("Please insert your difficulty:\t");
            difficulty = Console.ReadLine();

            //Psudo
            /*
             * Get Difficulty             -
             * Prompt User to guess 
             * Check guess if numb
             * Check guess = rand
             * If wrong; retry 
             * If right; ask to play again
             */

        }


    }
}
