using System;
using LectorCsv.Models;
using CsvHelper.Configuration;


namespace LectorCsv.Repositories.Interfaces
{
    public interface ICsvRepository<T>
    {
        IEnumerable<T> LeerEntidadesFlexible(string? rutaArchivo = null);
        IEnumerable<T> LeerEntidadesEstrictas(string? rutaArchivo = null);
    }
}