namespace EstacionamentoFormulario
{
    partial class Moto_det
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
            btn_Cadastrar = new Button();
            btn_CalculaValor = new Button();
            label1 = new Label();
            txb_Valor = new TextBox();
            txb_Tempo = new TextBox();
            txb_Placa = new TextBox();
            lb_TempoEstacionado = new Label();
            lb_Placa = new Label();
            SuspendLayout();
            // 
            // btn_Cadastrar
            // 
            btn_Cadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Cadastrar.Location = new Point(404, 138);
            btn_Cadastrar.Name = "btn_Cadastrar";
            btn_Cadastrar.Size = new Size(136, 40);
            btn_Cadastrar.TabIndex = 16;
            btn_Cadastrar.Text = "Cadastrar";
            btn_Cadastrar.UseVisualStyleBackColor = true;
            btn_Cadastrar.Click += btn_Cadastrar_Click;
            // 
            // btn_CalculaValor
            // 
            btn_CalculaValor.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_CalculaValor.Location = new Point(404, 92);
            btn_CalculaValor.Name = "btn_CalculaValor";
            btn_CalculaValor.Size = new Size(136, 40);
            btn_CalculaValor.TabIndex = 15;
            btn_CalculaValor.Text = "Calcular Valor";
            btn_CalculaValor.UseVisualStyleBackColor = true;
            btn_CalculaValor.Click += btn_CalculaValor_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(43, 155);
            label1.Name = "label1";
            label1.Size = new Size(125, 21);
            label1.TabIndex = 14;
            label1.Text = "Valor a ser pago:";
            // 
            // txb_Valor
            // 
            txb_Valor.Font = new Font("Segoe UI", 12F);
            txb_Valor.Location = new Point(173, 147);
            txb_Valor.Name = "txb_Valor";
            txb_Valor.ReadOnly = true;
            txb_Valor.Size = new Size(191, 29);
            txb_Valor.TabIndex = 13;
            // 
            // txb_Tempo
            // 
            txb_Tempo.Font = new Font("Segoe UI", 12F);
            txb_Tempo.Location = new Point(101, 76);
            txb_Tempo.Name = "txb_Tempo";
            txb_Tempo.Size = new Size(263, 29);
            txb_Tempo.TabIndex = 12;
            // 
            // txb_Placa
            // 
            txb_Placa.Font = new Font("Segoe UI", 12F);
            txb_Placa.Location = new Point(101, 37);
            txb_Placa.Name = "txb_Placa";
            txb_Placa.Size = new Size(263, 29);
            txb_Placa.TabIndex = 11;
            // 
            // lb_TempoEstacionado
            // 
            lb_TempoEstacionado.AutoSize = true;
            lb_TempoEstacionado.Font = new Font("Segoe UI", 12F);
            lb_TempoEstacionado.Location = new Point(43, 81);
            lb_TempoEstacionado.Name = "lb_TempoEstacionado";
            lb_TempoEstacionado.Size = new Size(59, 21);
            lb_TempoEstacionado.TabIndex = 10;
            lb_TempoEstacionado.Text = "Tempo:";
            // 
            // lb_Placa
            // 
            lb_Placa.AutoSize = true;
            lb_Placa.Font = new Font("Segoe UI", 12F);
            lb_Placa.Location = new Point(43, 42);
            lb_Placa.Name = "lb_Placa";
            lb_Placa.Size = new Size(49, 21);
            lb_Placa.TabIndex = 9;
            lb_Placa.Text = "Placa:";
            // 
            // Moto_det
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 229);
            Controls.Add(btn_Cadastrar);
            Controls.Add(btn_CalculaValor);
            Controls.Add(label1);
            Controls.Add(txb_Valor);
            Controls.Add(txb_Tempo);
            Controls.Add(txb_Placa);
            Controls.Add(lb_TempoEstacionado);
            Controls.Add(lb_Placa);
            Name = "Moto_det";
            Text = "Moto_det";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Cadastrar;
        private Button btn_CalculaValor;
        private Label label1;
        private TextBox txb_Valor;
        private TextBox txb_Tempo;
        private TextBox txb_Placa;
        private Label lb_TempoEstacionado;
        private Label lb_Placa;
    }
}