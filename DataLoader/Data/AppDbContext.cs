using Microsoft.EntityFrameworkCore;
using DataLoader.Models;

namespace DataLoader.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tablas
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;
        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<TipoFuente> TiposFuente { get; set; } = null!;
        public DbSet<Fuente> Fuentes { get; set; } = null!;
        public DbSet<Clasificacion> Clasificaciones { get; set; } = null!;
        public DbSet<Comentario> Comentarios { get; set; } = null!;
        public DbSet<Encuesta> Encuestas { get; set; } = null!;
        public DbSet<WebReview> WebReviews { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Comentarios: PK compuesta y FK
            modelBuilder.Entity<Comentario>()
                .HasKey(c => new { c.IdComment, c.Fecha });

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Cliente)
                .WithMany(cl => cl.Comentarios)
                .HasForeignKey(c => c.IdCliente);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Producto)
                .WithMany(p => p.Comentarios)
                .HasForeignKey(c => c.IdProducto);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Fuente)
                .WithMany(f => f.Comentarios)
                .HasForeignKey(c => c.IdFuente);

            // Encuestas: PK compuesta y FK
            modelBuilder.Entity<Encuesta>()
                .HasKey(e => new { e.IdOpinion, e.Fecha });

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.Cliente)
                .WithMany(c => c.Encuestas)
                .HasForeignKey(e => e.IdCliente);

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.Producto)
                .WithMany(p => p.Encuestas)
                .HasForeignKey(e => e.IdProducto);

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.Clasificacion)
                .WithMany(cl => cl.Encuestas)
                .HasForeignKey(e => e.IdClasificacion);

            modelBuilder.Entity<Encuesta>()
                .HasOne(e => e.Fuente)
                .WithMany(f => f.Encuestas)
                .HasForeignKey(e => e.IdFuente);

            // WebReviews: PK compuesta y FK
            modelBuilder.Entity<WebReview>()
                .HasKey(w => new { w.IdReview, w.Fecha });

            modelBuilder.Entity<WebReview>()
                .HasOne(w => w.Cliente)
                .WithMany(c => c.WebReviews)
                .HasForeignKey(w => w.IdCliente);

            modelBuilder.Entity<WebReview>()
                .HasOne(w => w.Producto)
                .WithMany(p => p.WebReviews)
                .HasForeignKey(w => w.IdProducto);

            modelBuilder.Entity<WebReview>()
                .HasOne(w => w.Fuente)
                .WithMany(f => f.WebReviews)
                .HasForeignKey(w => w.IdFuente);

            // Productos -> Categoria (opcional)
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.IdCategoria);

            // Fuente -> TipoFuente (opcional)
            modelBuilder.Entity<Fuente>()
                .HasOne(f => f.TipoFuente)
                .WithMany(t => t.Fuentes)
                .HasForeignKey(f => f.IdTipoFuente);

            // Campos obligatorios
            modelBuilder.Entity<Cliente>().Property(c => c.Nombre).IsRequired();
            modelBuilder.Entity<Cliente>().Property(c => c.Email).IsRequired();

            modelBuilder.Entity<Producto>().Property(p => p.Nombre).IsRequired();
            modelBuilder.Entity<Categoria>().Property(c => c.Nombre).IsRequired();
            modelBuilder.Entity<TipoFuente>().Property(t => t.Nombre).IsRequired();
            modelBuilder.Entity<Clasificacion>().Property(c => c.Nombre).IsRequired();
        }
    }
}
