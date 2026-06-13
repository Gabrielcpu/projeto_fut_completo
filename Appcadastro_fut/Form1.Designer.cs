namespace Appcadastro_fut
{
    partial class Form1
    {
        // 
        // Variável de designer necessária.
        // 
        private System.ComponentModel.IContainer components = null;

        // 
        // Limpar os recursos que estão sendo usados.
        // 
        // <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        // 
        // Método necessário para suporte ao Designer - não modifique 
        // o conteúdo deste método com o editor de código.
        // 
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.chkPossui = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.dgvFigurinhas = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelecao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJogador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPossui = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSelecionarFoto = new System.Windows.Forms.Button();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.chkDesejado = new System.Windows.Forms.CheckBox();
            this.cmbSelecao = new System.Windows.Forms.ComboBox();
            this.txtJogador = new System.Windows.Forms.TextBox();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listaDeFigurinhasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFigurinhas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtCodigo.Location = new System.Drawing.Point(23, 80);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(100, 26);
            this.txtCodigo.TabIndex = 0;
            // 
            // chkPossui
            // 
            this.chkPossui.AutoSize = true;
            this.chkPossui.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkPossui.ForeColor = System.Drawing.Color.White;
            this.chkPossui.Location = new System.Drawing.Point(24, 238);
            this.chkPossui.Name = "chkPossui";
            this.chkPossui.Size = new System.Drawing.Size(143, 23);
            this.chkPossui.TabIndex = 3;
            this.chkPossui.Text = "Possuo a figurinha";
            this.chkPossui.UseVisualStyleBackColor = true;
            this.chkPossui.CheckedChanged += new System.EventHandler(this.chkPossui_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(23, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 19);
            this.label1.TabIndex = 4;
            this.label1.Text = "codigo da figurinha";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(20, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 19);
            this.label2.TabIndex = 5;
            this.label2.Text = "selecao";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(23, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "jogador";
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.btnCadastrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCadastrar.FlatAppearance.BorderSize = 0;
            this.btnCadastrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastrar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnCadastrar.ForeColor = System.Drawing.Color.White;
            this.btnCadastrar.Location = new System.Drawing.Point(282, 67);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(75, 23);
            this.btnCadastrar.TabIndex = 7;
            this.btnCadastrar.Text = "Cadastrar";
            this.btnCadastrar.UseVisualStyleBackColor = false;
            this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click_1);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.btnBuscar.Location = new System.Drawing.Point(282, 113);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 8;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnAlterar
            // 
            this.btnAlterar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(199)))), ((int)(((byte)(117)))));
            this.btnAlterar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlterar.FlatAppearance.BorderSize = 0;
            this.btnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnAlterar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(36)))), ((int)(((byte)(2)))));
            this.btnAlterar.Location = new System.Drawing.Point(282, 154);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(75, 23);
            this.btnAlterar.TabIndex = 9;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.UseVisualStyleBackColor = false;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click_1);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(75)))), ((int)(((byte)(74)))));
            this.btnExcluir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnExcluir.ForeColor = System.Drawing.Color.White;
            this.btnExcluir.Location = new System.Drawing.Point(282, 194);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(75, 23);
            this.btnExcluir.TabIndex = 10;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click_1);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.Color.White;
            this.btnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar.FlatAppearance.BorderSize = 0;
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnLimpar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.btnLimpar.Location = new System.Drawing.Point(282, 238);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 11;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // dgvFigurinhas
            // 
            this.dgvFigurinhas.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.dgvFigurinhas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFigurinhas.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvFigurinhas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFigurinhas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFigurinhas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFigurinhas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colSelecao,
            this.colJogador,
            this.colPossui});
            this.dgvFigurinhas.EnableHeadersVisualStyles = false;
            this.dgvFigurinhas.Location = new System.Drawing.Point(403, 67);
            this.dgvFigurinhas.Name = "dgvFigurinhas";
            this.dgvFigurinhas.ReadOnly = true;
            this.dgvFigurinhas.RowHeadersVisible = false;
            this.dgvFigurinhas.RowHeadersWidth = 51;
            this.dgvFigurinhas.RowTemplate.Height = 24;
            this.dgvFigurinhas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFigurinhas.Size = new System.Drawing.Size(239, 454);
            this.dgvFigurinhas.TabIndex = 12;
            this.dgvFigurinhas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFigurinhas_CellClick);
            // 
            // colCodigo
            // 
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.MinimumWidth = 6;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.Width = 125;
            // 
            // colSelecao
            // 
            this.colSelecao.HeaderText = "Seleção";
            this.colSelecao.MinimumWidth = 6;
            this.colSelecao.Name = "colSelecao";
            this.colSelecao.ReadOnly = true;
            this.colSelecao.Width = 125;
            // 
            // colJogador
            // 
            this.colJogador.HeaderText = "Jogador";
            this.colJogador.MinimumWidth = 6;
            this.colJogador.Name = "colJogador";
            this.colJogador.ReadOnly = true;
            this.colJogador.Width = 125;
            // 
            // colPossui
            // 
            this.colPossui.HeaderText = "Possui";
            this.colPossui.MinimumWidth = 6;
            this.colPossui.Name = "colPossui";
            this.colPossui.ReadOnly = true;
            this.colPossui.Width = 125;
            // 
            // btnSelecionarFoto
            // 
            this.btnSelecionarFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(199)))), ((int)(((byte)(117)))));
            this.btnSelecionarFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(36)))), ((int)(((byte)(2)))));
            this.btnSelecionarFoto.Location = new System.Drawing.Point(214, 381);
            this.btnSelecionarFoto.Name = "btnSelecionarFoto";
            this.btnSelecionarFoto.Size = new System.Drawing.Size(143, 35);
            this.btnSelecionarFoto.TabIndex = 14;
            this.btnSelecionarFoto.Text = "Selecionar Foto";
            this.btnSelecionarFoto.UseVisualStyleBackColor = false;
            this.btnSelecionarFoto.Click += new System.EventHandler(this.btnSelecionarFoto_Click);
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Items.AddRange(new object[] {
            "Comum",
            "Especial"});
            this.cmbTipo.Location = new System.Drawing.Point(256, 280);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(101, 24);
            this.cmbTipo.TabIndex = 15;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // chkDesejado
            // 
            this.chkDesejado.AutoSize = true;
            this.chkDesejado.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkDesejado.ForeColor = System.Drawing.Color.White;
            this.chkDesejado.Location = new System.Drawing.Point(27, 280);
            this.chkDesejado.Name = "chkDesejado";
            this.chkDesejado.Size = new System.Drawing.Size(87, 23);
            this.chkDesejado.TabIndex = 16;
            this.chkDesejado.Text = "Desejado";
            this.chkDesejado.UseVisualStyleBackColor = true;
            this.chkDesejado.CheckedChanged += new System.EventHandler(this.chkDesejado_CheckedChanged);
            // 
            // cmbSelecao
            // 
            this.cmbSelecao.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbSelecao.FormattingEnabled = true;
            this.cmbSelecao.Items.AddRange(new object[] {
            " Alemanha",
            "Argentina",
            "Bélgica",
            "Brasil",
            "Canadá",
            "Croácia",
            "Equador ",
            "Espanha",
            "EUA ",
            "França",
            "Inglaterra",
            "Itália",
            "Japão",
            "México ",
            "Holanda",
            "Portugal",
            "Uruguai ",
            "Marrocos"});
            this.cmbSelecao.Location = new System.Drawing.Point(23, 136);
            this.cmbSelecao.Name = "cmbSelecao";
            this.cmbSelecao.Size = new System.Drawing.Size(100, 27);
            this.cmbSelecao.TabIndex = 17;
            // 
            // txtJogador
            // 
            this.txtJogador.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtJogador.Location = new System.Drawing.Point(23, 199);
            this.txtJogador.Name = "txtJogador";
            this.txtJogador.Size = new System.Drawing.Size(100, 26);
            this.txtJogador.TabIndex = 19;
            // 
            // picFoto
            // 
            this.picFoto.BackColor = System.Drawing.Color.White;
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(24, 309);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(161, 212);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 13;
            this.picFoto.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(28)))), ((int)(((byte)(60)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem,
            this.listaDeFigurinhasToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(686, 28);
            this.menuStrip1.TabIndex = 20;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(199)))), ((int)(((byte)(117)))));
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(60, 24);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // listaDeFigurinhasToolStripMenuItem
            // 
            this.listaDeFigurinhasToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(199)))), ((int)(((byte)(117)))));
            this.listaDeFigurinhasToolStripMenuItem.Name = "listaDeFigurinhasToolStripMenuItem";
            this.listaDeFigurinhasToolStripMenuItem.Size = new System.Drawing.Size(145, 24);
            this.listaDeFigurinhasToolStripMenuItem.Text = "Lista de Figurinhas";
            this.listaDeFigurinhasToolStripMenuItem.Click += new System.EventHandler(this.listaDeFigurinhasToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(199)))), ((int)(((byte)(117)))));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(36)))), ((int)(((byte)(2)))));
            this.button1.Location = new System.Drawing.Point(214, 331);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 35);
            this.button1.TabIndex = 21;
            this.button1.Text = "buscar imagem🔍";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(40)))), ((int)(((byte)(80)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(686, 533);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtJogador);
            this.Controls.Add(this.cmbSelecao);
            this.Controls.Add(this.chkDesejado);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.btnSelecionarFoto);
            this.Controls.Add(this.picFoto);
            this.Controls.Add(this.dgvFigurinhas);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnAlterar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkPossui);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Cadastro de Figurinhas — Copa 2026";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFigurinhas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.CheckBox chkPossui;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.DataGridView dgvFigurinhas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSelecao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJogador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPossui;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.Button btnSelecionarFoto;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.CheckBox chkDesejado;
        private System.Windows.Forms.ComboBox cmbSelecao;
        private System.Windows.Forms.TextBox txtJogador;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listaDeFigurinhasToolStripMenuItem;
        private System.Windows.Forms.Button button1;
    }
}

