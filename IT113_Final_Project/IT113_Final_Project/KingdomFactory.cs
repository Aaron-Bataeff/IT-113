namespace FinalProject_AbstractFactory
{
    class KingdomFactory : ICharacterFactory
    {
        public ICharacter CreateMelee() => new KingdomKnight();
        public ICharacter CreateRanged() => new KingdomArcher();
        public ICharacter CreateCaster() => new KingdomMage();
    }
}