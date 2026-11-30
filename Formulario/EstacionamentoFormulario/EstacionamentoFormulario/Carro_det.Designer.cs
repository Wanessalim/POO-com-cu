namespace EstacionamentoFormulario
{
    partial class Carro_det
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
            lb_Placa = new Label();
            lb_TempoEstacionado = new Label();
            txb_Placa = new TextBox();
            txb_Tempo = new TextBox();
            txb_Valor = new TextBox();
            label1 = new Label();
            btn_CalculaValor = new Button();
            btn_Cadastrar = new Button();
            SuspendLayout();
            // 
            // lb_Placa
            // 
            lb_Placa.AutoSize = true;
            lb_Placa.Font = new Font("Segoe UI", 12F);
            lb_Placa.Location = new Point(55, 53);
            lb_Placa.Name = "lb_Placa";
            lb_Placa.Size = new Size(49, 21);
            lb_Placa.TabIndex = 0;
            lb_Placa.Text = "Placa:";
            // 
            // lb_TempoEstacionado
            // 
            lb_TempoEstacionado.AutoSize = true;
            lb_TempoEstacionado.Font = new Font("Segoe UI", 12F);
            lb_TempoEstacionado.Location = new Point(55, 92);
            lb_TempoEstacionado.Name = "lb_TempoEstacionado";
            lb_TempoEstacionado.Size = new Size(59, 21);
            lb_TempoEstacionado.TabIndex = 1;
            lb_TempoEstacionado.Text = "Tempo:";
            // 
            // txb_Placa
            // 
            txb_Placa.Font = new Font("Segoe UI", 12F);
            txb_Placa.Location = new Point(113, 48);
            txb_Placa.Name = "txb_Placa";
            txb_Placa.Size = new Size(263, 29);
            txb_Placa.TabIndex = 2;
            // 
            // txb_Tempo
            // 
            txb_Tempo.Font = new Font("Segoe UI", 12F);
            txb_Tempo.Location = new Point(113, 87);
            txb_Tempo.Name = "txb_Tempo";
            txb_Tempo.Size = new Size(263, 29);
            txb_Tempo.TabIndex = 3;
            // 
            // txb_Valor
            // 
            txb_Valor.Font = new Font("Segoe UI", 12F);
            txb_Valor.Location = new Point(185, 158);
            txb_Valor.Name = "txb_Valor";
            txb_Valor.ReadOnly = true;
            txb_Valor.Size = new Size(191, 29);
            txb_Valor.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(55, 166);
            label1.Name = "label1";
            label1.Size = new Size(125, 21);
            label1.TabIndex = 6;
            label1.Text = "Valor a ser pago:";
            // 
            // btn_CalculaValor
            // 
            btn_CalculaValor.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CalculaValor.Location = new Point(416, 103);
            btn_CalculaValor.Name = "btn_CalculaValor";
            btn_CalculaValor.Size = new Size(136, 40);
            btn_CalculaValor.TabIndex = 7;
            btn_CalculaValor.Text = "Calcular Valor";
            btn_CalculaValor.UseVisualStyleBackColor = true;
            btn_CalculaValor.Click += btn_CalculaValor_Click;
            // 
            // btn_Cadastrar
            // 
            btn_Cadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Cadastrar.Location = new Point(416, 149);
            btn_Cadastrar.Name = "btn_Cadastrar";
            btn_Cadastrar.Size = new Size(136, 40);
            btn_Cadastrar.TabIndex = 8;
            btn_Cadastrar.Text = "Cadastrar";
            btn_Cadastrar.UseVisualStyleBackColor = true;
            btn_Cadastrar.Click += btn_Cadastrar_Click_1;
            // 
            // Carro_det
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 213);
            Controls.Add(btn_Cadastrar);
            Controls.Add(btn_CalculaValor);
            Controls.Add(label1);
            Controls.Add(txb_Valor);
            Controls.Add(txb_Tempo);
            Controls.Add(txb_Placa);
            Controls.Add(lb_TempoEstacionado);
            Controls.Add(lb_Placa);
            Name = "Carro_det";
            Text = "Cadastro carro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_Placa;
        private Label lb_TempoEstacionado;
        private TextBox txb_Placa;
        private TextBox txb_Tempo;
        private TextBox txb_Valor;
        private Label label1;
        private Button btn_CalculaValor;
        private Button btn_Cadastrar;
    }
}