using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LectorCsv.Models
{
    public class Comentario
    {
        public string IdComment { get; set; }
        public string IdCliente { get; set; }
        public string IdProducto { get; set; }
        public string Fuente { get; set; }
        public DateTime Fecha { get; set; }
        public string? comentario { get; set; }
    }
}