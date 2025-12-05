namespace FinalProject_AbstractFactory
{
    class KingdomKnight : CharacterBase
    {
        public KingdomKnight()
            : base(
                RandomHelper.PickName("alistair", "rowena", "cedric", "thalia", "gareth"),
                "melee",
                "Kingdom",
                120,
                25)
        { }
    }

    class KingdomArcher : CharacterBase
    {
        public KingdomArcher()
            : base(
                RandomHelper.PickName("elis", "marin", "rowen", "tessa", "halvard"),
                "ranged",
                "Kingdom",
                80,
                20)
        { }
    }

    class KingdomMage : CharacterBase
    {
        public KingdomMage()
            : base(
                RandomHelper.PickName("lysandra", "corin", "elira", "darius", "melian"),
                "caster",
                "Kingdom",
                70,
                30)
        { }
    }
}