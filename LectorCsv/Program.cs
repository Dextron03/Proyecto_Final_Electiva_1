using LectorCsv.Models;
using LectorCsv.Repositories;
using LectorCsv.Services.Interfaces;

namespace LectorCsv;

class Program
{
    static void Main(string[] args)
    {
        var repo = new CsvRepository<Encuesta>("./csv/surveys_part1.csv");
        var service = new CsvService<Encuesta>(repo);

        foreach (var item in service.GetEntidades())
        {
            Console.WriteLine($@"
            IdOpinion: {item.IdOpinion} 
            IdCliente: {item.IdCliente} 
            IdProducto: {item.IdProducto} 
            Fecha: {item.Fecha} 
            Comentario: {item.Comentario} 
            Clasificacion: {item.Clasificacion} 
            Puntaje de Satisfaccion: {item.PuntajeSatisfaccion} 
            Fuente: {item.Fuente}");
        }
    }
}
