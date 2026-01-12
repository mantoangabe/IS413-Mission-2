using System.Reflection;

namespace Mission_2;

class DiceSim
{
    public int[] RollDice(int NoOfRolls)
    {
        int[] results = new int[13];
        Random random = new Random();

        for (int i = 0; i < NoOfRolls; i++)
        {
            int die1 = random.Next(1, 7);
            int die2 = random.Next(1, 7);

            int total = die1 + die2;
            results[total]++;
        }
        return results;
    }
}