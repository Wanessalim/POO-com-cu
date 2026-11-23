using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoBanco
{
    class ContaInvestimento: Conta, ITributos
    {
        public double CalculaTributos()
        {
            return this.Saldo * 0.03;
        }
        public ContaInvestimento(double saldo)
        {
            this.Saldo = saldo;
        }
    }
}
