using ErrorProtectionEval.Models;
using Microsoft.EntityFrameworkCore;

namespace ErrorProtectionEval.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Evaluacion> Evaluaciones => Set<Evaluacion>();
    public DbSet<Paso> Pasos => Set<Paso>();
    public DbSet<ErrorItem> Errores => Set<ErrorItem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Evaluacion>(e =>
        {
            e.ToTable("Evaluaciones");
            e.Property(x => x.Nombre).IsRequired();
            e.HasMany(x => x.Pasos).WithOne().HasForeignKey(p => p.EvaluacionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Errores).WithOne().HasForeignKey(p => p.EvaluacionId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Paso>(e =>
        {
            e.ToTable("Pasos");
            e.HasIndex(x => new { x.EvaluacionId, x.PasoId });
        });

        mb.Entity<ErrorItem>(e =>
        {
            e.ToTable("Errores");
            e.HasIndex(x => new { x.EvaluacionId, x.ErrorId });
        });
    }
}
