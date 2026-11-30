using ConsoleEstacionamento;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstacionamentoFormulario
{
    public partial class Carro_det : Form
    {
        private Carro objCarro = new Carro();
        public Carro_det()
        {
            InitializeComponent();
        }

        public Carro_det(Carro CarroRecebido) : this()
        {
            this.objCarro = CarroRecebido;
        }

        private void btn_CalculaValor_Click(object sender, EventArgs e)
        {
            objCarro.Gravar(txb_Placa.Text, double.Parse(txb_Tempo.Text));
            txb_Valor.Text = objCarro.CalculaValor().ToString();
        }

       

        private void btn_Cadastrar_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txb_Placa.Text) &&
                double.TryParse(txb_Tempo.Text, out double tempo))
            {
                objCarro.Gravar(txb_Placa.Text, tempo);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Preencha a placa e um tempo válido.");
            }
            this.Close();
        }
    }
}
