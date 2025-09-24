namespace DataLoader.Models
{
    public class Clasificacion
    {
        public int IdClasificacion { get; set; }
        public string Nombre { get; set; } = null!;

        public ICollection<Encuesta> Encuestas { get; set; } = new List<Encuesta>();
    }
}
