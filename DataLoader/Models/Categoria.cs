namespace DataLoader.Models
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = null!;

        // Navegación
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
