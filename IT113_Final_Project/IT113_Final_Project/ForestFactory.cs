namespace FinalProject_AbstractFactory
{
    class ForestFactory : ICharacterFactory
    {
        public ICharacter CreateMelee() => new ForestGuardian();
        public ICharacter CreateRanged() => new ForestHunter();
        public ICharacter CreateCaster() => new ForestDruid();
    }
}