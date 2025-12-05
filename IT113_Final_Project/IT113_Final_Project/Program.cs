using System;
using System.Collections.Generic;
using System.Threading;

/*
final project - abstract factory design pattern

which structure/algorithm/pattern i chose:
- i chose the abstract factory design pattern.

what this project is meant to demonstrate or solve:
- this is a small proof-of-concept character creation system for a role-playing game.
- the main program can ask for a "faction" (kingdom, forest, undead) and then use a factory
  to create a related group of characters (melee, ranged, caster) without hard-coding
  the concrete classes in the main logic.

when my design would fail to meet expectations:
- if the game only ever needs one fixed group of characters, this pattern adds complexity.
- adding new object types requires updating all factories.

when my design exceeds expectations:
- when the game supports multiple factions with similar roles.
- when adding a new faction only requires making a new factory.
*/

namespace FinalProject_AbstractFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "final project - abstract factory character demo";

            TypeText("=== final project: abstract factory pattern ===\n", 12);
            TypeText("this demo creates a small party of characters using a chosen faction factory.\n", 10);
            Console.WriteLine();

            bool keepRunning = true;

            while (keepRunning)
            {
                ICharacterFactory? factory = AskForFactionFactory();

                if (factory == null)
                {
                    TypeText("goodbye.\n", 10);
                    break;
                }

                List<ICharacter> party = BuildParty(factory);

                Console.WriteLine();
                TypeText("your party has been created:\n", 10);
                Console.WriteLine("---------------------------------");
                foreach (var character in party)
                {
                    character.ShowInfo();
                }
                Console.WriteLine("---------------------------------");

                Console.WriteLine();
                Console.Write("press enter to create another party or type 'q' to quit: ");
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    input.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
                {
                    keepRunning = false;
                }

                FadeAndClear();
            }
        }

        private static ICharacterFactory? AskForFactionFactory()
        {
            while (true)
            {
                Console.WriteLine("choose a faction:");
                Console.WriteLine("1 - kingdom (knights, archers, mages)");
                Console.WriteLine("2 - forest (guardians, hunters, druids)");
                Console.WriteLine("3 - undead (warriors, archers, necromancers)");
                Console.WriteLine("0 - exit");
                Console.Write("enter choice: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowFactionIntro("Kingdom");
                        return new KingdomFactory();
                    case "2":
                        ShowFactionIntro("Forest");
                        return new ForestFactory();
                    case "3":
                        ShowFactionIntro("Undead");
                        return new UndeadFactory();
                    case "0":
                        return null;
                    default:
                        Console.WriteLine("invalid choice, try again.\n");
                        break;
                }
            }
        }

        private static List<ICharacter> BuildParty(ICharacterFactory factory)
        {
            return new List<ICharacter>
            {
                factory.CreateMelee(),
                factory.CreateRanged(),
                factory.CreateCaster()
            };
        }

        private static void TypeText(string text, int delay = 15)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
        }

        private static void FadeAndClear()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine();
                Thread.Sleep(50);
            }
            Console.Clear();
        }

        private static void ShowFactionIntro(string faction)
        {
            ConsoleColor previous = Console.ForegroundColor;

            string title;
            string icon;
            string description;
            ConsoleColor color;

            switch (faction)
            {
                case "Kingdom":
                    title = "the glorious kingdom";
                    icon = "[KNG]";
                    description = "disciplined and honorable fighters loyal to the crown.";
                    color = ConsoleColor.Yellow;
                    break;

                case "Forest":
                    title = "the hidden forest";
                    icon = "[FRST]";
                    description = "swift hunters and druids guarding ancient groves.";
                    color = ConsoleColor.Green;
                    break;

                case "Undead":
                    title = "the restless undead";
                    icon = "[UND]";
                    description = "cursed spirits and necromancers raised from forgotten graves.";
                    color = ConsoleColor.Cyan;
                    break;

                default:
                    title = "unknown faction";
                    icon = "";
                    description = "";
                    color = previous;
                    break;
            }

            Console.ForegroundColor = color;
            TypeText("==========================================\n", 2);
            TypeText($"     {icon}  {title}  {icon}\n", 3);
            TypeText("==========================================\n", 2);
            Console.ForegroundColor = previous;

            if (!string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine();
                TypeText(description + "\n", 12);
            }

            Console.WriteLine();
        }
    }
}