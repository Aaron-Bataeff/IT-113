using System;

namespace FinalProject_AbstractFactory
{
    abstract class CharacterBase : ICharacter
    {
        public string Name { get; protected set; }
        public string Role { get; protected set; }
        public string Faction { get; protected set; }
        public int Health { get; protected set; }
        public int AttackPower { get; protected set; }

        protected CharacterBase(string name, string role, string faction,
                                int health, int attackPower)
        {
            Name = name;
            Role = role;
            Faction = faction;

            // ~5% random variance
            double modifier = RandomHelper.NextDouble(0.95, 1.05);
            Health = (int)Math.Round(health * modifier);
            AttackPower = (int)Math.Round(attackPower * modifier);
        }

        public void ShowInfo()
        {
            ConsoleColor previousColor = Console.ForegroundColor;
            string icon = "";

            switch (Faction)
            {
                case "Kingdom":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    icon = "[KNG]";
                    break;
                case "Forest":
                    Console.ForegroundColor = ConsoleColor.Green;
                    icon = "[FRST]";
                    break;
                case "Undead":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    icon = "[UND]";
                    break;
                default:
                    icon = "";
                    break;
            }

            Console.WriteLine($"{icon} {Faction} {Role}: {Name} | hp: {Health}, atk: {AttackPower}");
            Console.ForegroundColor = previousColor;
        }
    }
}