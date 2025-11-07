using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Entidades
{
    public class Compra
    {
        [Key]
        public int IdCompra { get; set; }

        public int IdProveedor { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal TotalCompra { get; set; }
    }
}
