using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Conta
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        private double saldo;

        public double Saldo{
           get{ return saldo; }
            protected set { saldo = value; }
        }

        public void Depositar(double valor){
             if (valor > 0)
                saldo += valor;
        }

         public virtual void Sacar(double valor){
            if (valor > 0 && valor <= saldo)
                saldo -= valor;
        }
    }
}