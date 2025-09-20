using System;
using System.Collections.Generic;
using System.Linq;
using LectorCsv.Repositories.Interfaces;

namespace LectorCsv.Services.Interfaces
{
    public class CsvService<T> : ICsvService<T>
    {
        private readonly ICsvRepository<T> _repository;

        public CsvService(ICsvRepository<T> repository)
        {
            _repository = repository;
        }

        public IEnumerable<T> GetEntidades(bool lecturaFlexible = true, string? rutaArchivo = null)
        {
            return lecturaFlexible
                ? _repository.LeerEntidadesFlexible(rutaArchivo)
                : _repository.LeerEntidadesEstrictas(rutaArchivo);
        }

        public IEnumerable<T> ObtenerEntidadesValidas(Func<T, bool> criterioValidacion, bool lecturaFlexible = true, string? rutaArchivo = null)
        {
            var entidades = GetEntidades(lecturaFlexible, rutaArchivo);
            return entidades.Where(criterioValidacion);
        }
    }
}
