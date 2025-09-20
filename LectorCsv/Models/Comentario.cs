using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LectorCsv.Models
{
    public class Comentario
    {
        public int IdComentario { get; set; }
        public string? RedSocial { get; set; }
        public string? comentario { get; set; }
        public DateTime FechaComentario { get; set; }
    }
}