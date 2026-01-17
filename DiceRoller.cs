using System;

namespace Mission2
{
    public class DiceRoller
    {
        public int[] RollDice(int numberOfRolls)
        {
            int[] counts = new int[13];
            Random random = new Random();

            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = random.Next(1, 7);
                int die2 = random.Next(1, 7);
                int sum = die1 + die2;

                counts[sum]++;
            }

            return counts;
        }
    }
}
