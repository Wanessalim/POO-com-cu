using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    public class Moto : Veiculo
    {
        public override double CalculaValor()
        {
            return (ValorFixo * TempoEstacionamento) * 0.5; 
        }
    }
}
