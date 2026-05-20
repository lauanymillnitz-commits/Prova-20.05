using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Pedido
    {
        public double valorTotal;

    public virtual double CalcularEntrega()
    {
        return 0;
    }
}
}