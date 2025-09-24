namespace DataLoader.Models
{
    public class Fuente
    {
        public string IdFuente { get; set; } = null!;
        public DateTime FechaCarga { get; set; }
        public int? IdTipoFuente { get; set; }

        // Navegación
        public TipoFuente? TipoFuente { get; set; }
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
        public ICollection<Encuesta> Encuestas { get; set; } = new List<Encuesta>();
        public ICollection<WebReview> WebReviews { get; set; } = new List<WebReview>();
    }
}
