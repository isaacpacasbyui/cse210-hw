using System;

class Program
{
    static void Main(string[] args)
    {
        /*
         * EXCEEDING THE CORE REQUIREMENTS:
         *
         * The ReflectingActivity prevents questions from repeating
         * until every question has been used. It keeps a temporary
         * list of available questions and removes each selected
         * question. The list is refilled only when it becomes empty.
         *
         * Additional improvements:
         * - The program validates the menu selection and duration.
         * - ListingActivity ends automatically when time is up,
         *   even if the user has not pressed Enter.
         * - Empty listing entries are not counted.
         */

        BreathingActivity breathingActivity =
            new BreathingActivity();

        ReflectingActivity reflectingActivity =
            new ReflectingActivity();

        ListingActivity listingActivity =
            new ListingActivity();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine() ?? "4";

            switch (choice)
            {
                case "1":
                    breathingActivity.Run();
                    break;

                case "2":
                    reflectingActivity.Run();
                    break;

                case "3":
                    listingActivity.Run();
                    break;

                case "4":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine(
                        "Thank you for using the Mindfulness Program!"
                    );
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine(
                        "Invalid choice. Please select 1, 2, 3, or 4."
                    );
                    Console.WriteLine(
                        "Press Enter to return to the menu."
                    );
                    Console.ReadLine();
                    break;
            }
        }
    }
}