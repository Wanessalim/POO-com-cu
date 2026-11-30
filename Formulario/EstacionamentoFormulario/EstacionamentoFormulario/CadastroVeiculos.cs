using ConsoleEstacionamento;

namespace EstacionamentoFormulario
{
    public partial class CadastroVeiculos : Form
    {
        Estacionamento ListaVeiculos = new Estacionamento();

        public CadastroVeiculos()
        {
            InitializeComponent();

        }

        public CadastroVeiculos(Estacionamento Lista) : this()
        {
            this.ListaVeiculos = Lista;
        }//metodo que inicia a lista

        private void CadastroVeiculos_Load(object sender, EventArgs e)
        {

        }

        public void MostrarDados(Veiculo veiculo)
        {

            LB_ListaDeVeiculos.Items.Add(veiculo);
        }

        private void btn_entrada_Click(object sender, EventArgs e)
        {
            Veiculo objveiculo;

            if (Rb_carro.Checked)
            {
                objveiculo = new Carro();
                Carro_det janelaC = new Carro_det((Carro)objveiculo);

                var resultado = janelaC.ShowDialog();
                MessageBox.Show("Resultado: " + resultado);
                if (resultado == DialogResult.OK)
                {
                    this.ListaVeiculos.RegistraVeiculo(objveiculo);
                    this.MostrarDados(objveiculo);
                    txb_Saldo.Text = ListaVeiculos.Saldo.ToString();
                }
            }
            else
            {
                if (Rb_moto.Checked)
                {
                    objveiculo = new Moto();
                    Moto_det JanelaM = new Moto_det((Moto)objveiculo);

                    var resultado = JanelaM.ShowDialog();
                    MessageBox.Show("Resultado: " + resultado);
                    if (resultado == DialogResult.OK)
                    {
                        this.ListaVeiculos.RegistraVeiculo(objveiculo);
                        this.MostrarDados(objveiculo);
                        txb_Saldo.Text = ListaVeiculos.Saldo.ToString();
                    }

                }
                else
                {
                    objveiculo = new Caminhao();
                    Caminhao_det janelaCA = new Caminhao_det();
                    janelaCA.ShowDialog();
                }
            }
        }

        private void txb_Saldo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
