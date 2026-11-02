using System;
using System.Collections.Generic;

class Program
{
    /*
     * EXCEEDING REQUIREMENTS:
     *
     * 1. The program contains a library of three scriptures
     *    and randomly selects one at the beginning.
     *
     * 2. HideRandomWords selects only words that are still
     *    visible. Each Enter press hides up to three new words.
     *
     * The library includes both single-verse references
     * and a multiple-verse reference.
     */

    private static void Main(string[] args)
    {
        Scripture scripture = CreateRandomScripture();

        while (true)
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            // Display the fully hidden scripture before ending.
            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine(
                    "All words are hidden. Great job practicing!"
                );

                break;
            }

            Console.Write(
                "Press Enter to continue or type 'quit' to finish: "
            );

            string input = Console.ReadLine();

            // End safely if the input stream is closed.
            if (input == null)
            {
                break;
            }

            input = input.Trim();

            if (input.Equals(
                "quit",
                StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (input == "")
            {
                scripture.HideRandomWords(3);
            }
        }
    }

    private static Scripture CreateRandomScripture()
    {
        List<Scripture> scriptures = new List<Scripture>();

        Reference johnReference = new Reference("John", 3, 16);

        Scripture johnScripture = new Scripture(
            johnReference,
            "For God so loved the world, that he gave his only " +
            "begotten Son, that whosoever believeth in him should " +
            "not perish, but have everlasting life."
        );

        scriptures.Add(johnScripture);

        Reference proverbsReference =
            new Reference("Proverbs", 3, 5, 6);

        Scripture proverbsScripture = new Scripture(
            proverbsReference,
            "Trust in the Lord with all thine heart; and lean not " +
            "unto thine own understanding. In all thy ways " +
            "acknowledge him, and he shall direct thy paths."
        );

        scriptures.Add(proverbsScripture);

        Reference jamesReference = new Reference("James", 1, 5);

        Scripture jamesScripture = new Scripture(
            jamesReference,
            "If any of you lack wisdom, let him ask of God, " +
            "that giveth to all men liberally, and upbraideth not; " +
            "and it shall be given him."
        );

        scriptures.Add(jamesScripture);

        Random random = new Random();
        int randomIndex = random.Next(scriptures.Count);

        return scriptures[randomIndex];
    }
}