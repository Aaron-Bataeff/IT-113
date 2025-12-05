namespace FinalProject_AbstractFactory
{
    interface ICharacterFactory
    {
        ICharacter CreateMelee();
        ICharacter CreateRanged();
        ICharacter CreateCaster();
    }
}