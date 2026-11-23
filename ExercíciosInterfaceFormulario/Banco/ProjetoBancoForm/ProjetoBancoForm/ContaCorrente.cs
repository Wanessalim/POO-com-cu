using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoBanco
{
    class ContaCorrente: Conta // na vida real conta corrente não possui tributos
    {
        public ContaCorrente(double saldo)
        {
            this.Saldo = saldo;
        }
    }
}
