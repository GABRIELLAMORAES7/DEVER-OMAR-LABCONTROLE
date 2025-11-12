namespace SistemaControleDeMateriais
{
    partial class F_TelaCadastroMateriais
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
            dtgDadosMateriais = new DataGridView();
            txtNome = new TextBox();
            txtTipo = new TextBox();
            txtBuscar = new TextBox();
            txtMinimo = new TextBox();
            txtUnidadeMedida = new TextBox();
            txtQuantidade = new TextBox();
            lblNome = new Label();
            lblTipo = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblMinimo = new Label();
            panel1 = new Panel();
            btnCadastrar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            panel2 = new Panel();
            label1 = new Label();
            btnBuscar = new Button();
            btnVoltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dtgDadosMateriais).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dtgDadosMateriais
            // 
            dtgDadosMateriais.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDadosMateriais.Dock = DockStyle.Bottom;
            dtgDadosMateriais.Location = new Point(0, 434);
            dtgDadosMateriais.Name = "dtgDadosMateriais";
            dtgDadosMateriais.Size = new Size(788, 196);
            dtgDadosMateriais.TabIndex = 10;
            dtgDadosMateriais.CellContentClick += dtgDadosMateriais_CellContentClick;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(113, 129);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(240, 23);
            txtNome.TabIndex = 0;
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(113, 237);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(240, 23);
            txtTipo.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(113, 353);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(218, 23);
            txtBuscar.TabIndex = 8;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(378, 129);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(110, 23);
            txtMinimo.TabIndex = 2;
            // 
            // txtUnidadeMedida
            // 
            txtUnidadeMedida.Location = new Point(378, 182);
            txtUnidadeMedida.Name = "txtUnidadeMedida";
            txtUnidadeMedida.Size = new Size(110, 23);
            txtUnidadeMedida.TabIndex = 3;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(378, 237);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(110, 23);
            txtQuantidade.TabIndex = 4;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(114, 113);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 8;
            lblNome.Text = "Nome";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(114, 218);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(30, 15);
            lblTipo.TabIndex = 9;
            lblTipo.Text = "Tipo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 335);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 10;
            label3.Text = "Buscar  Materiais";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(378, 219);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 11;
            label4.Text = "Quantidade";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(378, 164);
            label5.Name = "label5";
            label5.Size = new Size(110, 15);
            label5.TabIndex = 12;
            label5.Text = "Unidade de Medida";
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(378, 111);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(49, 15);
            lblMinimo.TabIndex = 13;
            lblMinimo.Text = "Minimo";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Location = new Point(14, 298);
            panel1.Name = "panel1";
            panel1.Size = new Size(750, 1);
            panel1.TabIndex = 14;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(561, 129);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(119, 23);
            btnCadastrar.TabIndex = 5;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(561, 199);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(119, 23);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(561, 266);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(119, 23);
            btnExcluir.TabIndex = 7;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(788, 80);
            panel2.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(293, 21);
            label1.Name = "label1";
            label1.Size = new Size(184, 45);
            label1.TabIndex = 0;
            label1.Text = "CADASTRO";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(372, 353);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(105, 23);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(673, 406);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(103, 22);
            btnVoltar.TabIndex = 19;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // F_TelaCadastroMateriais
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 630);
            Controls.Add(btnVoltar);
            Controls.Add(btnBuscar);
            Controls.Add(panel2);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(btnCadastrar);
            Controls.Add(panel1);
            Controls.Add(lblMinimo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblTipo);
            Controls.Add(lblNome);
            Controls.Add(txtQuantidade);
            Controls.Add(txtUnidadeMedida);
            Controls.Add(txtMinimo);
            Controls.Add(txtBuscar);
            Controls.Add(txtTipo);
            Controls.Add(txtNome);
            Controls.Add(dtgDadosMateriais);
            Name = "F_TelaCadastroMateriais";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_TelaCadastroMateriais";
            ((System.ComponentModel.ISupportInitialize)dtgDadosMateriais).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dtgDadosMateriais;
        private TextBox txtNome;
        private TextBox txtTipo;
        private TextBox txtBuscar;
        private TextBox txtMinimo;
        private TextBox txtUnidadeMedida;
        private TextBox txtQuantidade;
        private Label lblNome;
        private Label lblTipo;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblMinimo;
        private Panel panel1;
        private Button btnCadastrar;
        private Button btnEditar;
        private Button btnExcluir;
        private Panel panel2;
        private Label label1;
        private Button btnBuscar;
        private Button btnVoltar;
    }
}