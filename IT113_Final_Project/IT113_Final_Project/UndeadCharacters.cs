namespace FinalProject_AbstractFactory
{
    class UndeadWarrior : CharacterBase
    {
        public UndeadWarrior()
            : base(
                RandomHelper.PickName("marrow", "grimsoul", "hollowrend", "bleak", "ashen"),
                "melee",
                "Undead",
                100,
                24)
        { }
    }

    class UndeadArcher : CharacterBase
    {
        public UndeadArcher()
            : base(
                RandomHelper.PickName("gravewhisper", "shade", "morrow", "widowstring", "skelm"),
                "ranged",
                "Undead",
                70,
                19)
        { }
    }

    class UndeadNecromancer : CharacterBase
    {
        public UndeadNecromancer()
            : base(
                RandomHelper.PickName("vileghast", "the hollow", "nyx", "sable", "morwen"),
                "caster",
                "Undead",
                65,
                32)
        { }
    }
}