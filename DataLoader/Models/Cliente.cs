namespace DataLoader.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Navegación
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Encuesta> Encuestas { get; set; } = new List<Encuesta>();
        public ICollection<WebReview> WebReviews { get; set; } = new List<WebReview>();
    }
}
