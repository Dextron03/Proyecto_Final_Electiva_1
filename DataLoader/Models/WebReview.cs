namespace DataLoader.Models
{
    public class WebReview
    {
        public string IdReview { get; set; } = null!;
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public DateTime Fecha { get; set; }
        public string? Comentario { get; set; }
        public int Rating { get; set; }
        public string IdFuente { get; set; } = null!;

        // Navegación
        public Cliente Cliente { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
        public Fuente Fuente { get; set; } = null!;
    }
}
