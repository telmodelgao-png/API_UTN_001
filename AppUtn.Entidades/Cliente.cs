using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class Cliente
    {
        [Key]
        public int CodigoCliente { get; set; }
        public String RazonSocial { get; set; }
        public String Email { get; set; }
        public String Telefono { get; set; }
        public String Direccion { get; set; }
        public string CedulaRuc { get; set; }
    }
}
