using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Diretor : Professor
    {
        public double Salario { get; set; }
      
           public override void Apresentar(){
            Console.WriteLine($"Meu nome é {Nome} minha idade é {Idade} e meu salario é :{Salario}");

        }
    }
}