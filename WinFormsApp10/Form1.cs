namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        private Hero _hero;

        public Form1()
        {
            InitializeComponent();
            _hero = new Hero();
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
            }
            else if (_hero.State is VictoryState)
            {
                lblState.ForeColor = Color.Gold;
            }
            else if (_hero.State is WeakState)
            {
                lblState.ForeColor = Color.OrangeRed;
            }
            else if (_hero.State is WoundedState)
            {
                lblState.ForeColor = Color.Orange;
            }
            else
            {
                lblState.ForeColor = Color.Green;
            }
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            _hero.Attack();
            UpdateLabels();
            richTextBox1.Text = _hero.LastMessage;
            CheckGameOver();
        }

        private void btnDefend_Click(object sender, EventArgs e)
        {
            _hero.Defend();
            UpdateLabels();
            richTextBox1.Text = _hero.LastMessage; CheckGameOver();
        }

        private void btnRest_Click(object sender, EventArgs e)
        {
            _hero.Rest();
            UpdateLabels();
            richTextBox1.Text = _hero.LastMessage;
        }

        private void btnUsePotion_Click(object sender, EventArgs e)
        {
            _hero.UsePotion();
            UpdateLabels();
            richTextBox1.Text = _hero.LastMessage;
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            _hero = new Hero();
            UpdateLabels();
        }

        private void CheckGameOver()
        {
            if (_hero.Health <= 0)
            {
                MessageBox.Show("Герой загинув у бою! Гра закінчена.", "Кінець гри", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (_hero.EnemyHealth <= 0)
            {
                MessageBox.Show("Ворог переможений! Герой здобув перемогу!", "Перемога!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
