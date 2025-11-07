using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Entidades
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal TotalVenta { get; set; }
    }
}
