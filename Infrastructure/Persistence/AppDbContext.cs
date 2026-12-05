using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<CategoriaIncidencia> Categorias => Set<CategoriaIncidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaIncidencia>(e =>
        {
            e.ToTable("CategoriasIncidencia");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(60);
            e.HasIndex(c => c.Nombre).IsUnique();
        });

        modelBuilder.Entity<Incidencia>(e =>
        {
            e.ToTable("Incidencias", t =>
                t.HasCheckConstraint("CK_Incidencias_Descripcion_Min10", "LEN([Descripcion]) >= 10"));
            e.HasKey(i => i.Id);
            e.Property(i => i.Titulo).IsRequired().HasMaxLength(100);
            e.Property(i => i.Descripcion).IsRequired().HasMaxLength(1000);
            e.Property(i => i.Edificio).IsRequired().HasMaxLength(50);
            e.Property(i => i.Aula).IsRequired().HasMaxLength(50);
            e.Property(i => i.Prioridad).IsRequired().HasMaxLength(10);
            e.Property(i => i.Estado).IsRequired().HasMaxLength(15);
            e.Property(i => i.ReportadoPor).IsRequired().HasMaxLength(100);
            e.Property(i => i.FotoRuta).HasMaxLength(300);
            e.Property(i => i.VideoRuta).HasMaxLength(300);

            e.HasOne(i => i.Categoria)
             .WithMany(c => c.Incidencias)
             .HasForeignKey(i => i.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(i => i.CategoriaId);
            e.HasIndex(i => i.Estado);
            e.HasIndex(i => i.Prioridad);
            e.HasIndex(i => i.FechaReporte).IsDescending();
        });

        modelBuilder.Entity<CategoriaIncidencia>().HasData(
            new CategoriaIncidencia { Id = 1, Nombre = "Eléctrica" },
            new CategoriaIncidencia { Id = 2, Nombre = "Aire acondicionado" },
            new CategoriaIncidencia { Id = 3, Nombre = "Red e Internet" },
            new CategoriaIncidencia { Id = 4, Nombre = "Equipo audiovisual" },
            new CategoriaIncidencia { Id = 5, Nombre = "Mobiliario" },
            new CategoriaIncidencia { Id = 6, Nombre = "Limpieza" },
            new CategoriaIncidencia { Id = 7, Nombre = "Seguridad" }
        );
    }
}