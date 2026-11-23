namespace ProjetoBancoForm
{
    partial class Fr_CriarConta
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Lb_Contas = new System.Windows.Forms.ListBox();
            this.gb_opcoes = new System.Windows.Forms.GroupBox();
            this.rb_ContaCorrente = new System.Windows.Forms.RadioButton();
            this.rb_ContaInvestimento = new System.Windows.Forms.RadioButton();
            this.rb_ContaPoupanca = new System.Windows.Forms.RadioButton();
            this.btn_CriarConta = new System.Windows.Forms.Button();
            this.btn_GerenciaImpostos = new System.Windows.Forms.Button();
            this.btn_SeguroDeVida = new System.Windows.Forms.Button();
            this.lb_Escolha = new System.Windows.Forms.Label();
            this.gb_opcoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // Lb_Contas
            // 
            this.Lb_Contas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_Contas.FormattingEnabled = true;
            this.Lb_Contas.ItemHeight = 20;
            this.Lb_Contas.Location = new System.Drawing.Point(12, 12);
            this.Lb_Contas.Name = "Lb_Contas";
            this.Lb_Contas.Size = new System.Drawing.Size(453, 324);
            this.Lb_Contas.TabIndex = 0;
            // 
            // gb_opcoes
            // 
            this.gb_opcoes.Controls.Add(this.rb_ContaPoupanca);
            this.gb_opcoes.Controls.Add(this.rb_ContaInvestimento);
            this.gb_opcoes.Controls.Add(this.rb_ContaCorrente);
            this.gb_opcoes.Location = new System.Drawing.Point(476, 35);
            this.gb_opcoes.Name = "gb_opcoes";
            this.gb_opcoes.Size = new System.Drawing.Size(257, 115);
            this.gb_opcoes.TabIndex = 1;
            this.gb_opcoes.TabStop = false;
            this.gb_opcoes.Text = "Opcoes";
            this.gb_opcoes.Enter += new System.EventHandler(this.gb_opcoes_Enter);
            // 
            // rb_ContaCorrente
            // 
            this.rb_ContaCorrente.AutoSize = true;
            this.rb_ContaCorrente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_ContaCorrente.Location = new System.Drawing.Point(6, 19);
            this.rb_ContaCorrente.Name = "rb_ContaCorrente";
            this.rb_ContaCorrente.Size = new System.Drawing.Size(136, 24);
            this.rb_ContaCorrente.TabIndex = 0;
            this.rb_ContaCorrente.TabStop = true;
            this.rb_ContaCorrente.Text = "Conta Corrente";
            this.rb_ContaCorrente.UseVisualStyleBackColor = true;
            // 
            // rb_ContaInvestimento
            // 
            this.rb_ContaInvestimento.AutoSize = true;
            this.rb_ContaInvestimento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_ContaInvestimento.Location = new System.Drawing.Point(6, 49);
            this.rb_ContaInvestimento.Name = "rb_ContaInvestimento";
            this.rb_ContaInvestimento.Size = new System.Drawing.Size(165, 24);
            this.rb_ContaInvestimento.TabIndex = 1;
            this.rb_ContaInvestimento.TabStop = true;
            this.rb_ContaInvestimento.Text = "Conta Investimento";
            this.rb_ContaInvestimento.UseVisualStyleBackColor = true;
            // 
            // rb_ContaPoupanca
            // 
            this.rb_ContaPoupanca.AutoSize = true;
            this.rb_ContaPoupanca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb_ContaPoupanca.Location = new System.Drawing.Point(6, 79);
            this.rb_ContaPoupanca.Name = "rb_ContaPoupanca";
            this.rb_ContaPoupanca.Size = new System.Drawing.Size(146, 24);
            this.rb_ContaPoupanca.TabIndex = 2;
            this.rb_ContaPoupanca.TabStop = true;
            this.rb_ContaPoupanca.Text = "Conta Poupança";
            this.rb_ContaPoupanca.UseVisualStyleBackColor = true;
            // 
            // btn_CriarConta
            // 
            this.btn_CriarConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CriarConta.Location = new System.Drawing.Point(476, 156);
            this.btn_CriarConta.Name = "btn_CriarConta";
            this.btn_CriarConta.Size = new System.Drawing.Size(257, 49);
            this.btn_CriarConta.TabIndex = 2;
            this.btn_CriarConta.Text = "Criar Conta";
            this.btn_CriarConta.UseVisualStyleBackColor = true;
            // 
            // btn_GerenciaImpostos
            // 
            this.btn_GerenciaImpostos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_GerenciaImpostos.Location = new System.Drawing.Point(476, 221);
            this.btn_GerenciaImpostos.Name = "btn_GerenciaImpostos";
            this.btn_GerenciaImpostos.Size = new System.Drawing.Size(257, 49);
            this.btn_GerenciaImpostos.TabIndex = 3;
            this.btn_GerenciaImpostos.Text = "Calcular Impostos";
            this.btn_GerenciaImpostos.UseVisualStyleBackColor = true;
            this.btn_GerenciaImpostos.Click += new System.EventHandler(this.btn_GerenciaImpostos_Click);
            // 
            // btn_SeguroDeVida
            // 
            this.btn_SeguroDeVida.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SeguroDeVida.Location = new System.Drawing.Point(476, 286);
            this.btn_SeguroDeVida.Name = "btn_SeguroDeVida";
            this.btn_SeguroDeVida.Size = new System.Drawing.Size(257, 49);
            this.btn_SeguroDeVida.TabIndex = 4;
            this.btn_SeguroDeVida.Text = "Criar Seguro de vida";
            this.btn_SeguroDeVida.UseVisualStyleBackColor = true;
            // 
            // lb_Escolha
            // 
            this.lb_Escolha.AutoSize = true;
            this.lb_Escolha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Escolha.Location = new System.Drawing.Point(472, 12);
            this.lb_Escolha.Name = "lb_Escolha";
            this.lb_Escolha.Size = new System.Drawing.Size(261, 20);
            this.lb_Escolha.TabIndex = 5;
            this.lb_Escolha.Text = "Selecione o tipo de conta desejada:";
            // 
            // Fr_CriarConta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(745, 353);
            this.Controls.Add(this.lb_Escolha);
            this.Controls.Add(this.btn_SeguroDeVida);
            this.Controls.Add(this.btn_GerenciaImpostos);
            this.Controls.Add(this.btn_CriarConta);
            this.Controls.Add(this.gb_opcoes);
            this.Controls.Add(this.Lb_Contas);
            this.Name = "Fr_CriarConta";
            this.Text = "Criar Conta";
            this.Load += new System.EventHandler(this.Fr_CriarConta_Load);
            this.gb_opcoes.ResumeLayout(false);
            this.gb_opcoes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox Lb_Contas;
        private System.Windows.Forms.GroupBox gb_opcoes;
        private System.Windows.Forms.RadioButton rb_ContaPoupanca;
        private System.Windows.Forms.RadioButton rb_ContaInvestimento;
        private System.Windows.Forms.RadioButton rb_ContaCorrente;
        private System.Windows.Forms.Button btn_CriarConta;
        private System.Windows.Forms.Button btn_GerenciaImpostos;
        private System.Windows.Forms.Button btn_SeguroDeVida;
        private System.Windows.Forms.Label lb_Escolha;
    }
}

