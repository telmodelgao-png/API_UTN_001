using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class Factura
    {
        [Key]
        public int Id { get; set; }
        public String NumeroFactura { get; set; }
        public String Autorizacion { get; set; }
        public String ClaveAcceso { get; set; }
        public DateTime Fecha { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }


    }
}
