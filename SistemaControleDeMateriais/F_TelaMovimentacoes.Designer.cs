namespace SistemaControleDeMateriais
{
    partial class F_TelaMovimentacoes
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
            label1 = new Label();
            dtgDados = new DataGridView();
            panel2 = new Panel();
            label4 = new Label();
            lblNome = new Label();
            txtQuantidade = new TextBox();
            txtNome = new TextBox();
            rdbSaida = new RadioButton();
            rdbEntrada = new RadioButton();
            btnMovimentacao = new Button();
            dateTimePicker1 = new DateTimePicker();
            btnVoltar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgDados).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(736, 94);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(39, 21);
            label1.Name = "label1";
            label1.Size = new Size(251, 45);
            label1.TabIndex = 0;
            label1.Text = "Movimentações";
            // 
            // dtgDados
            // 
            dtgDados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDados.Dock = DockStyle.Bottom;
            dtgDados.Location = new Point(0, 384);
            dtgDados.Name = "dtgDados";
            dtgDados.Size = new Size(736, 174);
            dtgDados.TabIndex = 2;
            dtgDados.CellContentClick += dtgDados_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Location = new Point(39, 324);
            panel2.Name = "panel2";
            panel2.Size = new Size(650, 1);
            panel2.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 209);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 22;
            label4.Text = "Quantidade";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(51, 128);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 20;
            lblNome.Text = "Nome";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(50, 227);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(110, 23);
            txtQuantidade.TabIndex = 19;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(50, 144);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(240, 23);
            txtNome.TabIndex = 15;
            // 
            // rdbSaida
            // 
            rdbSaida.AutoSize = true;
            rdbSaida.Location = new Point(353, 148);
            rdbSaida.Name = "rdbSaida";
            rdbSaida.Size = new Size(53, 19);
            rdbSaida.TabIndex = 26;
            rdbSaida.TabStop = true;
            rdbSaida.Text = "Saida";
            rdbSaida.UseVisualStyleBackColor = true;
            // 
            // rdbEntrada
            // 
            rdbEntrada.AutoSize = true;
            rdbEntrada.Location = new Point(353, 201);
            rdbEntrada.Name = "rdbEntrada";
            rdbEntrada.Size = new Size(65, 19);
            rdbEntrada.TabIndex = 27;
            rdbEntrada.TabStop = true;
            rdbEntrada.Text = "Entrada";
            rdbEntrada.UseVisualStyleBackColor = true;
            // 
            // btnMovimentacao
            // 
            btnMovimentacao.Location = new Point(353, 270);
            btnMovimentacao.Name = "btnMovimentacao";
            btnMovimentacao.Size = new Size(106, 24);
            btnMovimentacao.TabIndex = 28;
            btnMovimentacao.Text = "Movimentação";
            btnMovimentacao.UseVisualStyleBackColor = true;
            btnMovimentacao.Click += btnMovimentacao_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(47, 269);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 29;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(632, 353);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(92, 25);
            btnVoltar.TabIndex = 30;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // F_TelaMovimentacoes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 558);
            Controls.Add(btnVoltar);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnMovimentacao);
            Controls.Add(rdbEntrada);
            Controls.Add(rdbSaida);
            Controls.Add(panel2);
            Controls.Add(label4);
            Controls.Add(lblNome);
            Controls.Add(txtQuantidade);
            Controls.Add(txtNome);
            Controls.Add(dtgDados);
            Controls.Add(panel1);
            Name = "F_TelaMovimentacoes";
            Text = "F_TelaMovimentacoes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgDados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private DataGridView dtgDados;
        private Panel panel2;
        private Label label4;
        private Label lblNome;
        private TextBox txtQuantidade;
        private TextBox txtNome;
        private RadioButton rdbSaida;
        private RadioButton rdbEntrada;
        private Button btnMovimentacao;
        private DateTimePicker dateTimePicker1;
        private Button btnVoltar;
    }
}