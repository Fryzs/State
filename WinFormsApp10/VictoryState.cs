namespace WinFormsApp10
{
    public class VictoryState : IHeroState
    {
        public string StateName => "Переможець";

        public void Attack(Hero hero)
        {
            hero.SetMessage("Ворог вже переможений! Немає кого атакувати. Герой святкує перемогу!");
        }

        public void Defend(Hero hero)
        {
            hero.SetMessage("Ворог вже переможений! Захищатися не потрібно. Герой тріумфує!");
        }

        public void Rest(Hero hero)
        {
            hero.SetHealth(hero.Health + 20);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Герой-переможець відпочиває після бою. Відновлює 20 одиниць здоров'я.");
        }

        public void UsePotion(Hero hero)
        {
            hero.SetHealth(hero.Health + 30);
            hero.SetMessage("Герой-переможець випиває зілля для відновлення після важкої битви. Відновлює 30 одиниць здоров'я.");
        }
    }
}
