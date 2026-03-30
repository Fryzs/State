namespace WinFormsApp10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblState = new Label();
            lblHealth = new Label();
            lblEnemyHealth = new Label();
            btnAttack = new Button();
            btnDefend = new Button();
            btnRest = new Button();
            btnUsePotion = new Button();
            btnRestart = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // lblState
            // 
            lblState.AutoSize = true;
            lblState.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblState.Location = new Point(30, 30);
            lblState.Name = "lblState";
            lblState.Size = new Size(187, 25);
            lblState.TabIndex = 0;
            lblState.Text = "Стан: Нормальний";
            // 
            // lblHealth
            // 
            lblHealth.AutoSize = true;
            lblHealth.Font = new Font("Segoe UI", 12F);
            lblHealth.Location = new Point(30, 75);
            lblHealth.Name = "lblHealth";
            lblHealth.Size = new Size(153, 21);
            lblHealth.TabIndex = 1;
            lblHealth.Text = "Здоров'я героя: 100";
            // 
            // lblEnemyHealth
            // 
            lblEnemyHealth.AutoSize = true;
            lblEnemyHealth.Font = new Font("Segoe UI", 12F);
            lblEnemyHealth.Location = new Point(30, 110);
            lblEnemyHealth.Name = "lblEnemyHealth";
            lblEnemyHealth.Size = new Size(162, 21);
            lblEnemyHealth.TabIndex = 2;
            lblEnemyHealth.Text = "Здоров'я ворога: 100";
            // 
            // btnAttack
            // 
            btnAttack.Font = new Font("Segoe UI", 11F);
            btnAttack.Location = new Point(136, 188);
            btnAttack.Name = "btnAttack";
            btnAttack.Size = new Size(160, 45);
            btnAttack.TabIndex = 3;
            btnAttack.Text = "Атакувати";
            btnAttack.Click += btnAttack_Click;
            // 
            // btnDefend
            // 
            btnDefend.Font = new Font("Segoe UI", 11F);
            btnDefend.Location = new Point(316, 188);
            btnDefend.Name = "btnDefend";
            btnDefend.Size = new Size(160, 45);
            btnDefend.TabIndex = 4;
            btnDefend.Text = "Захищатися";
            btnDefend.Click += btnDefend_Click;
            // 
            // btnRest
            // 
            btnRest.Font = new Font("Segoe UI", 11F);
            btnRest.Location = new Point(136, 248);
            btnRest.Name = "btnRest";
            btnRest.Size = new Size(160, 45);
            btnRest.TabIndex = 5;
            btnRest.Text = "Відпочити";
            btnRest.Click += btnRest_Click;
            // 
            // btnUsePotion
            // 
            btnUsePotion.Font = new Font("Segoe UI", 11F);
            btnUsePotion.Location = new Point(316, 248);
            btnUsePotion.Name = "btnUsePotion";
            btnUsePotion.Size = new Size(160, 45);
            btnUsePotion.TabIndex = 6;
            btnUsePotion.Text = "Випити зілля";
            btnUsePotion.Click += btnUsePotion_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.Transparent;
            btnRestart.Font = new Font("Segoe UI", 11F);
            btnRestart.Location = new Point(136, 318);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(340, 45);
            btnRestart.TabIndex = 7;
            btnRestart.Text = "Почати знову";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(252, 30);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(348, 134);
            richTextBox1.TabIndex = 8;
            richTextBox1.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 380);
            Controls.Add(richTextBox1);
            Controls.Add(lblState);
            Controls.Add(lblHealth);
            Controls.Add(lblEnemyHealth);
            Controls.Add(btnAttack);
            Controls.Add(btnDefend);
            Controls.Add(btnRest);
            Controls.Add(btnUsePotion);
            Controls.Add(btnRestart);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblState;
        private Label lblHealth;
        private Label lblEnemyHealth;
        private Button btnAttack;
        private Button btnDefend;
        private Button btnRest;
        private Button btnUsePotion;
        private Button btnRestart;
        private RichTextBox richTextBox1;
    }
}
