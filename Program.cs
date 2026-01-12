
using Mission_2;

internal class Program
{
    public static void Main(string[] args)
    {
        int NoOfThrows = 0;
        string TempThrows = "";
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate?");
        TempThrows = Console.ReadLine();
        NoOfThrows = int.Parse(TempThrows);
        
        DiceSim sim = new DiceSim();
        int[] rollResults = sim.RollDice(NoOfThrows);
        
        Console.WriteLine();
        Console.WriteLine("Dice Rolling Simulation Results:");
        Console.WriteLine();
        
        for (int i = 2; i <= 12; i++)
        {
            int timesRolled = rollResults[i];
            int percentage = (timesRolled * 100) / NoOfThrows;
            Console.Write(i + ": ");

            for (int j = 0; j < percentage; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }

    }
}