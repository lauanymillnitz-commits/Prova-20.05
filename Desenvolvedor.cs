using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Desenvolvedor : Funcionario
    {
         public override double CalcularBonus(){
            return Salario * 0.10;
        }
    }
}