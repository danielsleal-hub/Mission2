using System;

namespace Mission2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");

            int rolls = int.Parse(Console.ReadLine());

            DiceRoller roller = new DiceRoller();
            int[] results = roller.RollDice(rolls);

            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {rolls}.");
            Console.WriteLine();

            for (int sum = 2; sum <= 12; sum++)
            {
                int count = results[sum];
                int percentage = (int)Math.Round((count / (double)rolls) * 100);

                Console.Write($"{sum}: ");
                Console.WriteLine(new string('*', percentage));
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }
    }
}