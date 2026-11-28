using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    class Estacionamento
    {
        //metodos de entrada de veiculo
        public List<Veiculo> Veiculos = new List<Veiculo>();
        private double saldo;
        public double Saldo
        {
            get
            {
                return this.saldo;
            }
            set
            {
                if(value < 0)
                {
                    throw new Exception("Saldo não deve ser nula");
                }
                else
                {
                    this.saldo = value;
                }
            }
        }
        //em algum lugar têm que mostrar 
        public void AcumulaSaldo(Veiculo v)
        {
            this.Saldo += v.CalculaValor();
        }
    }
}
