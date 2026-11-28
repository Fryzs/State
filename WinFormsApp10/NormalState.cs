namespace WinFormsApp10
{
    public class NormalState : IHeroState
    {
        public string StateName => "Нормальний";

        public void Attack(Hero hero)
        {
            hero.SetEnemyHealth(hero.EnemyHealth - 30);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Герой у повній силі завдає потужного удару! Ворог отримує 30 шкоди. Ворог контратакує на 10.");
        }

        public void Defend(Hero hero)
        {
            hero.SetHealth(hero.Health - 3);
            hero.SetMessage("Герой майстерно захищається! Блокує більшість атак. Отримує лише 3 шкоди.");
        }

        public void Rest(Hero hero)
        {
            hero.SetHealth(hero.Health + 20);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Герой відпочиває і відновлює 20 одиниць здоров'я, але ворог встигає вдарити на 10.");
        }

        public void UsePotion(Hero hero)
        {
            hero.SetHealth(hero.Health + 30);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Герой випиває зілля здоров'я і відновлює 30 одиниць здоров'я, але ворог встигає вдарити на 10.");
        }
    }
}
