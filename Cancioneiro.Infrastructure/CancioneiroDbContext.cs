using Cancioneiro.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cancioneiro.Infrastructure;

public class CancioneiroDbContext : DbContext
{
    public CancioneiroDbContext(DbContextOptions<CancioneiroDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Composicao> Composicoes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }

}


