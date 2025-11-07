using System;

namespace Laboratorio.Data
{
    public class CompraDto
    {
        public int IdCompra { get; set; }
        public int IdProveedor { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal TotalCompra { get; set; }
    }


}
