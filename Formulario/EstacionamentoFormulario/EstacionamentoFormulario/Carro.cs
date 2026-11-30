using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    public class Carro: Veiculo
    {
        public override double CalculaValor()
        {
            return ValorFixo * TempoEstacionamento;
        }
    }
}
