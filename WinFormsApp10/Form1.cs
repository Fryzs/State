namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        private Hero _hero = new Hero();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            lblState.Text = $"Стан: {_hero.State.StateName}";
            lblHealth.Text = $"Здоров'я героя: {_hero.Health}";
            lblEnemyHealth.Text = $"Здоров'я ворога: {_hero.EnemyHealth}";

            bool gameOver = _hero.Health <= 0;
            btnAttack.Enabled = !gameOver;
            btnDefend.Enabled = !gameOver;
            btnRest.Enabled = !gameOver;
            btnUsePotion.Enabled = !gameOver;

            if (gameOver)
            {
                lblState.Text = "Стан: Загинув";
                lblState.ForeColor = Color.Red;
                return;
            }

            lblState.ForeColor = _hero.State switch
            {
                VictoryState => Color.Gold,
                WeakState => Color.OrangeRed,
                WoundedState => Color.Orange,
                _ => Color.Green,
            };
        }

        /// <summary>Виконує дію героя, оновлює екран і повідомляє про кінець бою.</summary>
        private void Perform(Action<Hero> action)
        {
            bool enemyWasAlive = _hero.EnemyHealth > 0;
            action(_hero);
            UpdateLabels();
            richTextBox1.Text = _hero.LastMessage;

            if (_hero.Health <= 0)
            {
                MessageBox.Show(this, "Герой загинув у бою! Гра закінчена.", "Кінець гри",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (enemyWasAlive && _hero.EnemyHealth <= 0)
            {
                // Лише в момент перемоги, а не після кожної наступної дії.
                MessageBox.Show(this, "Ворог переможений! Герой здобув перемогу!", "Перемога!",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnAttack_Click(object sender, EventArgs e) => Perform(h => h.Attack());

        private void btnDefend_Click(object sender, EventArgs e) => Perform(h => h.Defend());

        private void btnRest_Click(object sender, EventArgs e) => Perform(h => h.Rest());

        private void btnUsePotion_Click(object sender, EventArgs e) => Perform(h => h.UsePotion());

        private void btnRestart_Click(object sender, EventArgs e)
        {
            _hero = new Hero();
            richTextBox1.Clear(); // раніше лишалось повідомлення з минулого бою
            UpdateLabels();
        }
    }
}
