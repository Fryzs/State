namespace WinFormsApp10
{
    public class WeakState : IHeroState
    {
        public string StateName => "Слабкий";

        public void Attack(Hero hero)
        {
            hero.SetEnemyHealth(hero.EnemyHealth - 10);
            hero.SetHealth(hero.Health - 20);
            hero.SetMessage("Ледь живий герой робить слабкий удар! Ворог отримує лише 10 шкоди. Ворог жорстоко контратакує на 20!");
        }

        public void Defend(Hero hero)
        {
            hero.SetHealth(hero.Health - 12);
            hero.SetMessage("Слабкий герой майже не може захищатися. Блок провалюється. Отримує 12 шкоди!");
        }

        public void Rest(Hero hero)
        {
            hero.SetHealth(hero.Health + 10);
            hero.SetMessage("Знесилений герой відпочиває. Повільно відновлює 10 одиниць здоров'я.");
        }

        public void UsePotion(Hero hero)
        {
            hero.SetHealth(hero.Health + 40);
            hero.SetMessage("Слабкий герой у розпачі випиває зілля! Відчуває приплив сил. Відновлює 40 одиниць здоров'я!");
        }
    }
}
