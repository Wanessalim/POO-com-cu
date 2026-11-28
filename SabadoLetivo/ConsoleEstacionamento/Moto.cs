using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleEstacionamento
{
    class Moto : Veiculo
    {
        public override double CalculaValor()
        {
            return base.CalculaValor()* 0.5; 
        }
    }
}
