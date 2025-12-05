namespace FinalProject_AbstractFactory
{
    class ForestGuardian : CharacterBase
    {
        public ForestGuardian()
            : base(
                RandomHelper.PickName("fen", "briar", "oakley", "aspen", "thorn"),
                "melee",
                "Forest",
                110,
                22)
        { }
    }

    class ForestHunter : CharacterBase
    {
        public ForestHunter()
            : base(
                RandomHelper.PickName("lyra", "eden", "kade", "ivy", "riven"),
                "ranged",
                "Forest",
                85,
                21)
        { }
    }

    class ForestDruid : CharacterBase
    {
        public ForestDruid()
            : base(
                RandomHelper.PickName("mira", "sage", "rowan", "elan", "willow"),
                "caster",
                "Forest",
                75,
                28)
        { }
    }
}