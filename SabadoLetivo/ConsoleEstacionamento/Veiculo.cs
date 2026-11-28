using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    abstract class Veiculo
    {
        private string placa;
        public string Placa
        {
            get
            {
                return this.placa;
            }
            set
            {
                if(value != null)
                {
                    this.placa = value;
                }
                else
                {
                    throw new Exception("Placa não deve ser nula");
                }
            }
        }

        private double minutos;
        public double MinutosEstacionados
        {
            get
            {
                return this.minutos;
            }
            set
            {
                if(value < 0)
                {
                    throw new Exception("Tempo não deve ser negativo");
                }
                else
                {
                    this.minutos = value;
                }
            }
        }
        //método gravar, para todo mundo puxar gravar

        public double ValorFixo { get; } = 40; // propriedade!
        public virtual double CalculaValor() //metodo abstrato pra força os outrs
        {
            double horas = MinutosEstacionados / 60; //proriedade
            return ValorFixo * horas; // a hora
        }
    }
}
