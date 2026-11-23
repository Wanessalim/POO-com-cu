using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoBanco
{
    abstract class Conta
    {
        public double Saldo { get; set; }
        public Conta()
        {
            this.Saldo = 0;
        }
        public void Depositar(double valor)
        {
            this.Saldo = valor;
        }

        public void Sacar(double valor)
        {
            if(valor <= this.Saldo)
            {
                this.Saldo -= valor;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente");
            }
        }
    }
}
