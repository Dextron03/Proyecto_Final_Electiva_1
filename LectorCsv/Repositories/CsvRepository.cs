using System;
using CsvHelper;
using System.Globalization;
using LectorCsv.Models;
using CsvHelper.Configuration;
using LectorCsv.Repositories.Interfaces;

namespace LectorCsv.Repositories
{
    public class CsvRepository<T> : ICsvRepository<T>
    {
        private string _rutaArchivo;
        public string RutaArchivo
        {
            get => _rutaArchivo;
            set => _rutaArchivo = value;
        }

        public CsvRepository(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }

        private IEnumerable<T> LeerEntidadesInterno(CsvConfiguration? config = null)
        {
            try
            {
                using var reader = new StreamReader(_rutaArchivo);
                using var csv = config is null
                    ? new CsvReader(reader, CultureInfo.InvariantCulture)
                    : new CsvReader(reader, config);

                return csv.GetRecords<T>().ToList();
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine($"Error: No se encontró el archivo '{_rutaArchivo}'. {e.Message}");
            }
            catch (HeaderValidationException ex)
            {
                Console.WriteLine($"Error: El CSV no tiene el formato esperado. {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo CSV: {ex.Message}");
            }

            return new List<T>();
        }

        public IEnumerable<T> LeerEntidadesFlexible(string? rutaArchivo = null)
        {
            if (!string.IsNullOrEmpty(rutaArchivo))
                _rutaArchivo = rutaArchivo;

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };

            return LeerEntidadesInterno(config);
        }

        public IEnumerable<T> LeerEntidadesEstrictas(string? rutaArchivo = null)
        {
            if (!string.IsNullOrEmpty(rutaArchivo))
                _rutaArchivo = rutaArchivo;

            return LeerEntidadesInterno();
        }
    }
}
