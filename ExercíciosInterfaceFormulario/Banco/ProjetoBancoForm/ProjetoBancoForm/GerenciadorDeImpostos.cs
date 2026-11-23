using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoBanco
{
    public class GerenciadorDeImpostos
    {
        public double Total { get; private set; }
        public void Adiciona(ITributos tributavel)
        {
            this.Total += tributavel.CalculaTributos(); 
        }
    }
}
