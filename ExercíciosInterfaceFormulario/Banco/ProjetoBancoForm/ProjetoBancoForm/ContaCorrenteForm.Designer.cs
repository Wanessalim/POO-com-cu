namespace ProjetoBancoForm
{
    partial class ContaCorrenteForm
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
            this.lb_saldo = new System.Windows.Forms.Label();
            this.txt_Saldo = new System.Windows.Forms.TextBox();
            this.lb_ValorMov = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn_Depositar = new System.Windows.Forms.Button();
            this.btn_Sacar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_saldo
            // 
            this.lb_saldo.AutoSize = true;
            this.lb_saldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_saldo.Location = new System.Drawing.Point(35, 34);
            this.lb_saldo.Name = "lb_saldo";
            this.lb_saldo.Size = new System.Drawing.Size(54, 20);
            this.lb_saldo.TabIndex = 0;
            this.lb_saldo.Text = "Saldo:";
            // 
            // txt_Saldo
            // 
            this.txt_Saldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Saldo.Location = new System.Drawing.Point(95, 28);
            this.txt_Saldo.Name = "txt_Saldo";
            this.txt_Saldo.ReadOnly = true;
            this.txt_Saldo.Size = new System.Drawing.Size(223, 26);
            this.txt_Saldo.TabIndex = 1;
            // 
            // lb_ValorMov
            // 
            this.lb_ValorMov.AutoSize = true;
            this.lb_ValorMov.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_ValorMov.Location = new System.Drawing.Point(35, 76);
            this.lb_ValorMov.Name = "lb_ValorMov";
            this.lb_ValorMov.Size = new System.Drawing.Size(179, 20);
            this.lb_ValorMov.TabIndex = 2;
            this.lb_ValorMov.Text = "Valor da Movimentação:";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(211, 73);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(107, 26);
            this.textBox1.TabIndex = 3;
            // 
            // btn_Depositar
            // 
            this.btn_Depositar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Depositar.Location = new System.Drawing.Point(338, 28);
            this.btn_Depositar.Name = "btn_Depositar";
            this.btn_Depositar.Size = new System.Drawing.Size(129, 42);
            this.btn_Depositar.TabIndex = 4;
            this.btn_Depositar.Text = "Depositar";
            this.btn_Depositar.UseVisualStyleBackColor = true;
            // 
            // btn_Sacar
            // 
            this.btn_Sacar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Sacar.Location = new System.Drawing.Point(338, 76);
            this.btn_Sacar.Name = "btn_Sacar";
            this.btn_Sacar.Size = new System.Drawing.Size(129, 42);
            this.btn_Sacar.TabIndex = 5;
            this.btn_Sacar.Text = "Sacar";
            this.btn_Sacar.UseVisualStyleBackColor = true;
            // 
            // ContaCorrenteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(529, 144);
            this.Controls.Add(this.btn_Sacar);
            this.Controls.Add(this.btn_Depositar);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lb_ValorMov);
            this.Controls.Add(this.txt_Saldo);
            this.Controls.Add(this.lb_saldo);
            this.Name = "ContaCorrenteForm";
            this.Text = "ContaCorrenteForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_saldo;
        private System.Windows.Forms.TextBox txt_Saldo;
        private System.Windows.Forms.Label lb_ValorMov;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn_Depositar;
        private System.Windows.Forms.Button btn_Sacar;
    }
}