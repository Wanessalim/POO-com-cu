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
    public partial class Moto_det : Form
    {
        private Moto objmoto = new Moto();

        public Moto_det()
        {
            InitializeComponent();
        }

        public Moto_det(Moto motorecebida): this()
        {
            this.objmoto = motorecebida;
        }

        private void btn_CalculaValor_Click(object sender, EventArgs e)
        {
            objmoto.Gravar(txb_Placa.Text, double.Parse(txb_Tempo.Text));
            txb_Valor.Text = objmoto.CalculaValor().ToString();

        }

        private void btn_Cadastrar_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(txb_Placa.Text) &&
                double.TryParse(txb_Tempo.Text, out double tempo))
            {
                objmoto.Gravar(txb_Placa.Text, tempo);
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
