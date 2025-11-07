using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio
{
    public static class ValidadorTransacciones
    {
        public static bool PrecioValido(decimal precio) => precio > 0;

        public static bool CantidadValida(int cantidad) => cantidad > 0;

        public static bool DescuentoValido(decimal descuento) => descuento >= 0 && descuento <= 100;
    }
}
