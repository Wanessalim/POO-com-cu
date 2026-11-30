namespace EstacionamentoFormulario
{
    partial class CadastroVeiculos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LB_ListaDeVeiculos = new ListBox();
            gb_EscolhaVeiculos = new GroupBox();
            Rb_Caminhao = new RadioButton();
            Rb_moto = new RadioButton();
            Rb_carro = new RadioButton();
            btn_entrada = new Button();
            btn_sair = new Button();
            txb_Saldo = new TextBox();
            lb_Saldo = new Label();
            gb_EscolhaVeiculos.SuspendLayout();
            SuspendLayout();
            // 
            // LB_ListaDeVeiculos
            // 
            LB_ListaDeVeiculos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LB_ListaDeVeiculos.FormattingEnabled = true;
            LB_ListaDeVeiculos.Location = new Point(36, 31);
            LB_ListaDeVeiculos.Name = "LB_ListaDeVeiculos";
            LB_ListaDeVeiculos.Size = new Size(397, 256);
            LB_ListaDeVeiculos.TabIndex = 0;
            // 
            // gb_EscolhaVeiculos
            // 
            gb_EscolhaVeiculos.Controls.Add(Rb_Caminhao);
            gb_EscolhaVeiculos.Controls.Add(Rb_moto);
            gb_EscolhaVeiculos.Controls.Add(Rb_carro);
            gb_EscolhaVeiculos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gb_EscolhaVeiculos.Location = new Point(472, 31);
            gb_EscolhaVeiculos.Name = "gb_EscolhaVeiculos";
            gb_EscolhaVeiculos.Size = new Size(200, 256);
            gb_EscolhaVeiculos.TabIndex = 1;
            gb_EscolhaVeiculos.TabStop = false;
            gb_EscolhaVeiculos.Text = "Escolha o tipo de veiculo:";
            // 
            // Rb_Caminhao
            // 
            Rb_Caminhao.AutoSize = true;
            Rb_Caminhao.Location = new Point(6, 86);
            Rb_Caminhao.Name = "Rb_Caminhao";
            Rb_Caminhao.Size = new Size(99, 25);
            Rb_Caminhao.TabIndex = 2;
            Rb_Caminhao.TabStop = true;
            Rb_Caminhao.Text = "Caminhão";
            Rb_Caminhao.UseVisualStyleBackColor = true;
            // 
            // Rb_moto
            // 
            Rb_moto.AutoSize = true;
            Rb_moto.Location = new Point(6, 57);
            Rb_moto.Name = "Rb_moto";
            Rb_moto.Size = new Size(65, 25);
            Rb_moto.TabIndex = 1;
            Rb_moto.TabStop = true;
            Rb_moto.Text = "Moto";
            Rb_moto.UseVisualStyleBackColor = true;
            // 
            // Rb_carro
            // 
            Rb_carro.AutoSize = true;
            Rb_carro.Location = new Point(7, 28);
            Rb_carro.Name = "Rb_carro";
            Rb_carro.Size = new Size(67, 25);
            Rb_carro.TabIndex = 0;
            Rb_carro.TabStop = true;
            Rb_carro.Text = "Carro";
            Rb_carro.UseVisualStyleBackColor = true;
            // 
            // btn_entrada
            // 
            btn_entrada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_entrada.Location = new Point(472, 298);
            btn_entrada.Name = "btn_entrada";
            btn_entrada.Size = new Size(195, 36);
            btn_entrada.TabIndex = 2;
            btn_entrada.Text = "Entrada de veiculo";
            btn_entrada.UseVisualStyleBackColor = true;
            btn_entrada.Click += btn_entrada_Click;
            // 
            // btn_sair
            // 
            btn_sair.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_sair.Location = new Point(472, 340);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(195, 36);
            btn_sair.TabIndex = 3;
            btn_sair.Text = "Saida de veiculo";
            btn_sair.UseVisualStyleBackColor = true;
            // 
            // txb_Saldo
            // 
            txb_Saldo.Font = new Font("Segoe UI", 12F);
            txb_Saldo.Location = new Point(84, 347);
            txb_Saldo.Name = "txb_Saldo";
            txb_Saldo.ReadOnly = true;
            txb_Saldo.Size = new Size(349, 29);
            txb_Saldo.TabIndex = 4;
            txb_Saldo.TextChanged += txb_Saldo_TextChanged;
            // 
            // lb_Saldo
            // 
            lb_Saldo.AutoSize = true;
            lb_Saldo.Font = new Font("Segoe UI", 12F);
            lb_Saldo.Location = new Point(36, 355);
            lb_Saldo.Name = "lb_Saldo";
            lb_Saldo.Size = new Size(52, 21);
            lb_Saldo.TabIndex = 5;
            lb_Saldo.Text = "Saldo:";
            // 
            // CadastroVeiculos
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 450);
            Controls.Add(lb_Saldo);
            Controls.Add(txb_Saldo);
            Controls.Add(btn_sair);
            Controls.Add(btn_entrada);
            Controls.Add(gb_EscolhaVeiculos);
            Controls.Add(LB_ListaDeVeiculos);
            Name = "CadastroVeiculos";
            Text = "Cadastro Veiculos";
            Load += CadastroVeiculos_Load;
            gb_EscolhaVeiculos.ResumeLayout(false);
            gb_EscolhaVeiculos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox LB_ListaDeVeiculos;
        private GroupBox gb_EscolhaVeiculos;
        private RadioButton Rb_Caminhao;
        private RadioButton Rb_moto;
        private RadioButton Rb_carro;
        private Button btn_entrada;
        private Button btn_sair;
        private TextBox txb_Saldo;
        private Label lb_Saldo;
    }
}
