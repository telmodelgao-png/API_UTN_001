using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class FacturaDetalle
    {
        public int id { get; set; }
        public int Cantidad { get; set; }
        public double PU { get; set; }
        public double ST { get; set; }
        public double  IVA { get; set; }
        public double Total { get; set; }
        public int FacturaId { get; set; }
        public int ProductoId { get; set; }
        public Factura? Factura { get; set; }
        public Producto? Producto { get; set; }
    }
}
