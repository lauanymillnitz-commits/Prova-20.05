using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class PedidoInternacional : Pedido
    {
    public override double CalcularEntrega()
    {
        return 50;
    }
    }
}