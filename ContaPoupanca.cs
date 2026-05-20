using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class ContaPoupanca : Conta
    {
         public double RendimentoMensal { get; set; }

        public void AplicarRendimento() 
        {            double rendimento = Saldo * (RendimentoMensal / 100);
            Depositar(rendimento);
        }
    }
}