namespace FinalProject_AbstractFactory
{
    // interface all characters implement
    interface ICharacter
    {
        string Name { get; }
        string Role { get; }       // melee/ranged/caster
        string Faction { get; }    // kingdom/forest/undead
        int Health { get; }
        int AttackPower { get; }

        void ShowInfo();
    }
}