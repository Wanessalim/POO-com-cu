using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    class Caminhao : Veiculo
    {
        private double eixo;
        public double Eixo
        {
            get
            {
                return this.eixo;
            }
            set
            {
                if (value > 2) // Caminhão tem no mínimo 2 eixos
                {
                    this.eixo = value;
                }
                else
                {
                    throw new Exception("O caminhão deve ter no mínimo 2 eixos.");
                }
            }
        }
 
        override public double CalculaValor()
        {
            return base.CalculaValor() + (Eixo * 10); //Tamanho do eixo determina tamanho do caminhão, portanto quanto maior mais caro?
        }
    }
}
