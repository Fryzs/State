namespace WinFormsApp10
{
    public interface IHeroState
    {
        string StateName { get; }
        void Attack(Hero hero);
        void Defend(Hero hero);
        void Rest(Hero hero);
        void UsePotion(Hero hero);
    }
}
