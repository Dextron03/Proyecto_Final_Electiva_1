using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LectorCsv.Models
{
    public class Fuente
    {
        public string IdFuente { get; set; }
        public string? TipoFuente { get; set; }
        public DateTime FechaCarga { get; set; }
    }
}