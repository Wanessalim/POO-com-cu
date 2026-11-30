using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    class Caminhao : Veiculo
    {
        private int eixo;
        public int Eixo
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
 
        public override double CalculaValor()
        {
            return (ValorFixo * TempoEstacionamento) + (Eixo * 10); //Tamanho do eixo determina tamanho do caminhão, portanto quanto maior mais caro?
        }

        public void Gravar(string _placa, double _tempo, int _eixo)
        {
            this.Placa = _placa;
            this.TempoEstacionamento = _tempo;
            this.Eixo = _eixo;
        }
    }
}
