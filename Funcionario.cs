using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }

        public virtual double CalcularBonus(){
            return 0;
        }
    }
}