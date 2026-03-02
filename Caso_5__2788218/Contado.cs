using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso_5__2788218
{
    public class Contado:Venta
    {
        public static int n;

        public Contado()
        {
            n++;
        }

        public int getN()
        {
            return n;
        }

        // Métodos de la clase Contado
        public double calculaDescuento(double subtotal)
        {
            if (subtotal < 1000)
                return 2.0 / 100 * subtotal;
            else if (subtotal >= 1000 && subtotal <= 3000)
                return 5.0 / 100 * subtotal;
            else if (subtotal > 3000)
                return 10.0 / 100 * subtotal;
            else
                return 12.0 / 100 * subtotal;
        }

        public double calculaNeto(double subtotal, double descuento)
        {
            return subtotal - descuento;
        }
    }
}

