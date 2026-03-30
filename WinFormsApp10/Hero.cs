namespace WinFormsApp10
{
    public class Hero
    {
        private int _health;
        private int _enemyHealth;
        private IHeroState _state;

        public int Health => _health;
        public int EnemyHealth => _enemyHealth;
        public IHeroState State => _state;
        public string LastMessage { get; private set; } = string.Empty;

        public Hero()
        {
            _health = 100;
            _enemyHealth = 100;
            _state = new NormalState();
        }

        public void SetHealth(int value)
        {
            _health = Math.Clamp(value, 0, 100);
            UpdateState();
        }

        public void SetEnemyHealth(int value)
        {
            _enemyHealth = Math.Max(0, value);
            UpdateState();
        }

        public void SetMessage(string message)
        {
            LastMessage = message;
        }

        private void UpdateState()
        {
            if (_enemyHealth <= 0)
                _state = new VictoryState();
            else if (_health >= 60)
                _state = new NormalState();
            else if (_health >= 30)
                _state = new WoundedState();
            else
                _state = new WeakState();
        }

        public void Attack() => _state.Attack(this);
        public void Defend() => _state.Defend(this);
        public void Rest() => _state.Rest(this);
        public void UsePotion() => _state.UsePotion(this);
    }
}
