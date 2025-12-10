using System;

class Numbers
{
    int NumberToGuess;
    int GuessedNumber;
    bool DidWin;
    Random rng = new Random();

    public void Run()
    {
        DidWin = false;
        NumberToGuess = rng.Next(1, 101);
        Console.WriteLine($"{NumberToGuess}");
        Console.WriteLine("Put in a number between 1-100");
        while (DidWin == false)
        {
            string input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                if (int.TryParse(input, out int GuessedNumber))
                {
                    if (GuessedNumber > NumberToGuess)
                    {
                        Console.WriteLine("The number is lower");
                    }
                    if (GuessedNumber < NumberToGuess)
                    {
                        Console.WriteLine("The number is higher");
                    }
                    if (GuessedNumber == NumberToGuess)
                    {
                        Console.WriteLine("Good job!");
                        DidWin = true;
                    }
                }
                else
                {
                    Console.WriteLine("Wrong input, Try again");
                }

            }
        }
        if (DidWin)
        {
            Console.WriteLine("1. Play again\n2. Exit");
            string input = Console.ReadLine();
            if (input == "1")
            {
                Run();
            }
            else if (input == "2")
            {
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("wrong input, 1 or 2");
            }
        }
    }
}
    class Program
    {
        static void Main()
        {
            Numbers n = new Numbers();
            n.Run();
        }
    }

