using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<PaisDestino> PaisesDestino { get; set; }
    public DbSet<CidadeDestino> CidadesDestino { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId);

        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(c => c.Pacotes)
            .UsingEntity(j => j.HasData(
                new { PacotesId = 1, DestinosId = 1 },
                new { PacotesId = 1, DestinosId = 2 },
                new { PacotesId = 2, DestinosId = 3 },
                new { PacotesId = 2, DestinosId = 4 },
                new { PacotesId = 2, DestinosId = 5 },
                new { PacotesId = 3, DestinosId = 3 }
            ));

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId);

        modelBuilder.Entity<PacoteTuristico>()
            .Property(p => p.Preco)
            .HasPrecision(10, 2);

        modelBuilder.Entity<PaisDestino>().HasData(
            new PaisDestino { Id = 1, Nome = "Brasil" },
            new PaisDestino { Id = 2, Nome = "Portugal" },
            new PaisDestino { Id = 3, Nome = "França" }
        );

        modelBuilder.Entity<CidadeDestino>().HasData(
            new CidadeDestino { Id = 1, Nome = "Rio de Janeiro", PaisDestinoId = 1 },
            new CidadeDestino { Id = 2, Nome = "Salvador", PaisDestinoId = 1 },
            new CidadeDestino { Id = 3, Nome = "Lisboa", PaisDestinoId = 2 },
            new CidadeDestino { Id = 4, Nome = "Porto", PaisDestinoId = 2 },
            new CidadeDestino { Id = 5, Nome = "Paris", PaisDestinoId = 3 }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana@email.com" },
            new Cliente { Id = 2, Nome = "Bruno Lima", Email = "bruno@email.com" },
            new Cliente { Id = 3, Nome = "Carla Dias", Email = "carla@email.com" }
        );

        modelBuilder.Entity<PacoteTuristico>().HasData(
            new PacoteTuristico { Id = 1, Titulo = "Rio e Salvador", DataInicio = new DateTime(2027, 1, 15), CapacidadeMaxima = 2, Preco = 350 },
            new PacoteTuristico { Id = 2, Titulo = "Europa Clássica", DataInicio = new DateTime(2027, 3, 10), CapacidadeMaxima = 10, Preco = 800 },
            new PacoteTuristico { Id = 3, Titulo = "Lisboa no Verão", DataInicio = new DateTime(2026, 7, 1), CapacidadeMaxima = 5, Preco = 500 }
        );
    }
}
