namespace WinFormsApp10
{
    public class WoundedState : IHeroState
    {
        public string StateName => "Поранений";

        public void Attack(Hero hero)
        {
            hero.SetEnemyHealth(hero.EnemyHealth - 20);
            hero.SetHealth(hero.Health - 15);
            hero.SetMessage("Поранений герой б'ється через біль! Ворог отримує 20 шкоди. Ворог контратакує на 15.");
        }

        public void Defend(Hero hero)
        {
            hero.SetHealth(hero.Health - 7);
            hero.SetMessage("Поранений герой намагається захиститися. Через рани захист ослаблений. Отримує 7 шкоди.");
        }

        public void Rest(Hero hero)
        {
            hero.SetHealth(hero.Health + 15);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Поранений герой відпочиває і перев'язує рани. Відновлює 15 одиниць здоров'я, але ворог б'є на 10.");
        }

        public void UsePotion(Hero hero)
        {
            hero.SetHealth(hero.Health + 35);
            hero.SetHealth(hero.Health - 10);
            hero.SetMessage("Поранений герой випиває зілля! Рани затягуються. Відновлює 35 одиниць здоров'я, але ворог б'є на 10.");
        }
    }
}
