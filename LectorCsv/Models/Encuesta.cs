using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LectorCsv.Models
{
    public class Encuesta
    {
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public DateTime Fecha { get; set; }
        public string? Comentario { get; set; }
        public string? Clasificacion { get; set; }
        public int Puntaje { get; set; }
    }
}