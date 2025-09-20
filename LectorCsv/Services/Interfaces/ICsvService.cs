using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LectorCsv.Models;

namespace LectorCsv.Services.Interfaces
{
    public interface ICsvService<T>
    {
        IEnumerable<T> ObtenerEntidadesValidas(Func<T, bool> criterioValidacion, bool lecturaFlexible = true, string? rutaArchivo = null);
        IEnumerable<T> GetEntidades(bool lecturaFlexible = true, string? rutaArchivo = null);

    }
}