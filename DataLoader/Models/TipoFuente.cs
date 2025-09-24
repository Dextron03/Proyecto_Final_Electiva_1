namespace DataLoader.Models
{
    public class TipoFuente
    {
        public int IdTipoFuente { get; set; }
        public string Nombre { get; set; } = null!;

        public ICollection<Fuente> Fuentes { get; set; } = new List<Fuente>();
    }
}
