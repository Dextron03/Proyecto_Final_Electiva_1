namespace DataLoader.Models
{
    public class Encuesta
    {
        public int IdOpinion { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public DateTime Fecha { get; set; }
        public string? Comentario { get; set; }
        public int? IdClasificacion { get; set; }
        public int PuntajeSatisfaccion { get; set; }
        public string IdFuente { get; set; } = null!;

        // Navegación
        public Cliente Cliente { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
        public Clasificacion? Clasificacion { get; set; }
        public Fuente Fuente { get; set; } = null!;
    }
}
