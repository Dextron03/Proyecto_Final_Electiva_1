namespace DataLoader.Models
{
    public class Comentario
    {
        public string IdComment { get; set; } = null!;
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public string IdFuente { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public string? Texto { get; set; }

        // Navegación
        public Cliente Cliente { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
        public Fuente Fuente { get; set; } = null!;
    }
}
