using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    public abstract class Veiculo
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
                if(value != null && value is string)
                {
                    this.placa = value;
                }
                else
                {
                    throw new Exception("Placa não deve ser nula");
                }
            }
        }

        private double tempo;
        public double TempoEstacionamento
        {
            get
            {
                return this.tempo;
            }
            set
            {
                if(value < 0)
                {
                    throw new Exception("Tempo não deve ser negativo");
                }
                else
                {
                    this.tempo = value/60;
                }
            }
        }
        //método gravar, para todo mundo puxar gravar
        public virtual void Gravar(string _placa, double _tempo)
        {
            this.Placa = _placa;
            this.TempoEstacionamento = _tempo;
        }

        public double ValorFixo { get; } = 40; // propriedade!
        public abstract double CalculaValor(); //metodo abstrato pra força os outros

        public override string ToString()
        {
            return GetType().Name +"placa: " + this.Placa + "- Tempo: " + this.TempoEstacionamento + "Valor: " + this.CalculaValor();
        }
    }
}
