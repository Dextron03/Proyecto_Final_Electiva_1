namespace DataLoader.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = null!;
        public int? IdCategoria { get; set; }

        // Navegación
        public Categoria? Categoria { get; set; }
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Encuesta> Encuestas { get; set; } = new List<Encuesta>();
        public ICollection<WebReview> WebReviews { get; set; } = new List<WebReview>();
    }
}
