using System;

class Program
{
    static void Main()
    {
        int number = new Random().Next(0, 101);
        int guess;
        int attempts = 0;

        Console.WriteLine("Guess a number between 0 and 100.");

        do
        {
            attempts++;
            guess = Convert.ToInt32(Console.ReadLine());

            if (guess < number)
            {
                Console.WriteLine("Too low!");
            }
            else if (guess > number)
            {
                Console.WriteLine("Too high!");
            }
        } while (guess!= number);

        Console.WriteLine("Congratulations! You found the number in " + attempts + " attempts.");
    }
}