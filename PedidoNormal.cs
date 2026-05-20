using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class PedidoNormal : Pedido
    {
    public override double CalcularEntrega()
    {
        return 10;
    }
    }
}