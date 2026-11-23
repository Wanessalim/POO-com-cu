using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoBanco
{
    class ContaPoupanca: Conta, ITributos
    {
        public double CalculaTributos()
        {
            return this.Saldo * 0.02;
        }

        public ContaPoupanca(double saldo)
        {
            this.Saldo = saldo;
        }
    }
}
