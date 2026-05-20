using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class ContaCorrente : Conta
    {
        public double TaxaSaque { get; set; }

        public override void Sacar(double valor){
            base.Sacar(valor + TaxaSaque);
        }
    }
}