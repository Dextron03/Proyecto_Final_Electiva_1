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
            Console.WriteLine(item.Comentario);
        }
    }
}
