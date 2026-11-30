using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    public class Estacionamento
    {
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
        
        public void RegistraVeiculo(Veiculo v)
        {
            this.Veiculos.Add(v);
            this.AcumulaSaldo(v);
        }

        public void RemoveVeiculo(Veiculo v)
        {
            this.Veiculos.Remove(v);
        }

        public void RetornaVeiculos()
        {
            foreach (Veiculo v in Veiculos)
            {
                Console.WriteLine("Placa:" + v.Placa + " Valor: " + v.CalculaValor());
            }
        }

        public void AcumulaSaldo(Veiculo v)
        {
            this.Saldo += v.CalculaValor();
        }

    }
}
