namespace FinalProject_AbstractFactory
{
    class UndeadFactory : ICharacterFactory
    {
        public ICharacter CreateMelee() => new UndeadWarrior();
        public ICharacter CreateRanged() => new UndeadArcher();
        public ICharacter CreateCaster() => new UndeadNecromancer();
    }
}