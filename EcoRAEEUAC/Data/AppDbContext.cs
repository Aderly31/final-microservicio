using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CampanaAmbiental> Campanas => Set<CampanaAmbiental>();
        public DbSet<Participante> Participantes => Set<Participante>();
        public DbSet<MaterialEducativo> Materiales => Set<MaterialEducativo>();
        public DbSet<RecoleccionRaee> Recolecciones => Set<RecoleccionRaee>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<CampanaAmbiental>(e =>
            {
                e.ToTable("Campanas");
                e.Ignore(c => c.Estado);
                e.HasMany(c => c.Participantes).WithOne(p => p.Campana!).HasForeignKey(p => p.CampanaId).OnDelete(DeleteBehavior.Restrict);
                e.HasMany(c => c.Recolecciones).WithOne(r => r.Campana).HasForeignKey(r => r.CampanaId).OnDelete(DeleteBehavior.SetNull);
                e.HasMany(c => c.Materiales).WithOne(m => m.Campana).HasForeignKey(m => m.CampanaId).OnDelete(DeleteBehavior.SetNull);
            });
            b.Entity<Participante>().ToTable("Participantes");
            b.Entity<MaterialEducativo>().ToTable("Materiales");
            b.Entity<RecoleccionRaee>().ToTable("Recolecciones");
        }
    }
}
