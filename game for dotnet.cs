using System;

class Program
{
    static void Main(string[] args)
    {
        // Game Setup
        string gameTitle = "The Haunted Forest";
        Console.Title = gameTitle;

        // Introduction
        Console.WriteLine($"=== Welcome to {gameTitle} ===");
        Console.WriteLine("You are standing at the entrance of a mysterious forest.");
        Console.WriteLine("There are two paths ahead: one goes NORTH and the other goes SOUTH.");

        // First Choice
        Console.Write("\nWhich path do you choose? (Type NORTH or SOUTH): ");
        string choice1 = (Console.ReadLine() ?? "").ToUpper().Trim();

        Console.Clear();

        if (choice1 == "NORTH")
        {
            Console.WriteLine("You arrive at an old wooden bridge over a deep river.");
            Console.WriteLine("The bridge looks weak and unsafe.");
            Console.WriteLine("Will you CROSS the bridge or TURN BACK?");

            Console.Write("\nYour choice (CROSS or TURN BACK): ");
            string choice2 = (Console.ReadLine() ?? "").ToUpper().Trim();

            Console.Clear();

            if (choice2 == "CROSS")
            {
                Console.WriteLine("You carefully cross the bridge.");
                Console.WriteLine("On the other side, you discover a hidden treasure chest!");
                Console.WriteLine("🎉 YOU FOUND THE TREASURE! YOU WIN! 🎉");
            }
            else if (choice2 == "TURN BACK")
            {
                Console.WriteLine("You return safely, but a wild wolf blocks your way.");
                Console.WriteLine("💀 GAME OVER 💀");
            }
            else
            {
                Console.WriteLine("You waited too long to decide.");
                Console.WriteLine("The bridge collapses beneath you.");
                Console.WriteLine("💀 GAME OVER 💀");
            }
        }
        else if (choice1 == "SOUTH")
        {
            Console.WriteLine("You find a magical wizard guarding a glowing gate.");
            Console.WriteLine();
            Console.WriteLine("The wizard asks:");
            Console.WriteLine("\"What has keys but can't open locks?\"");

            Console.Write("\nYour answer: ");
            string answer = (Console.ReadLine() ?? "").ToUpper().Trim();

            Console.Clear();

            if (answer == "PIANO" || answer == "A PIANO")
            {
                Console.WriteLine("The wizard smiles and opens the magical gate.");
                Console.WriteLine("You walk into a peaceful kingdom.");
                Console.WriteLine("🎉 YOU WIN! 🎉");
            }
            else
            {
                Console.WriteLine($"\"{answer}\" is incorrect!");
                Console.WriteLine("The wizard casts a spell and sends you home.");
                Console.WriteLine("💀 GAME OVER 💀");
            }
        }
        else
        {
            Console.WriteLine("You stay at the forest entrance for too long.");
            Console.WriteLine("Night falls, and strange creatures surround you.");
            Console.WriteLine("💀 GAME OVER 💀");
        }

        Console.WriteLine();
        Console.WriteLine("==================================");
        Console.WriteLine("Thanks for playing!");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}