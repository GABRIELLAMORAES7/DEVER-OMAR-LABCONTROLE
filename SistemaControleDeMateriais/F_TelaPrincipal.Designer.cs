namespace SistemaControleDeMateriais
{
    partial class F_TelaPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblNome = new Label();
            label1 = new Label();
            btnLogout = new Button();
            btnControleMovimentacoes = new Button();
            btnCadastroMateriais = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnControleMovimentacoes);
            panel1.Controls.Add(btnCadastroMateriais);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(223, 399);
            panel1.TabIndex = 0;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Microsoft Sans Serif", 15.75F);
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(91, 32);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(0, 25);
            lblNome.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(11, 32);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 1;
            label1.Text = "Nome:";
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 334);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(222, 23);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnControleMovimentacoes
            // 
            btnControleMovimentacoes.FlatAppearance.BorderSize = 0;
            btnControleMovimentacoes.FlatStyle = FlatStyle.Flat;
            btnControleMovimentacoes.ForeColor = Color.White;
            btnControleMovimentacoes.Location = new Point(0, 194);
            btnControleMovimentacoes.Name = "btnControleMovimentacoes";
            btnControleMovimentacoes.Size = new Size(222, 23);
            btnControleMovimentacoes.TabIndex = 1;
            btnControleMovimentacoes.Text = "Controle de Movimentações";
            btnControleMovimentacoes.UseVisualStyleBackColor = true;
            btnControleMovimentacoes.Click += btnControleMovimentacoes_Click;
            // 
            // btnCadastroMateriais
            // 
            btnCadastroMateriais.FlatAppearance.BorderSize = 0;
            btnCadastroMateriais.FlatStyle = FlatStyle.Flat;
            btnCadastroMateriais.ForeColor = Color.White;
            btnCadastroMateriais.Location = new Point(0, 156);
            btnCadastroMateriais.Name = "btnCadastroMateriais";
            btnCadastroMateriais.Size = new Size(222, 23);
            btnCadastroMateriais.TabIndex = 0;
            btnCadastroMateriais.Text = "Cadastro de materiais";
            btnCadastroMateriais.UseVisualStyleBackColor = true;
            btnCadastroMateriais.Click += btnCadastroMateriais_Click;
            // 
            // F_TelaPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 399);
            Controls.Add(panel1);
            Name = "F_TelaPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_TelaPrincipal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnLogout;
        private Button btnControleMovimentacoes;
        private Button btnCadastroMateriais;
        private Label label1;
        private Label lblNome;
    }
}