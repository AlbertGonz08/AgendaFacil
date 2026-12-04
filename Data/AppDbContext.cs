using AgendaFacil.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Estilista> Estilistas => Set<Estilista>();
    public DbSet<HorarioEstilista> Horarios => Set<HorarioEstilista>();
    public DbSet<Cita> Citas => Set<Cita>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Teléfono único: evita clientes duplicados (HU-01)
        mb.Entity<Cliente>().HasIndex(c => c.Telefono).IsUnique();
        // Un solo usuario por nombre
        mb.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
        // Precisión del precio
        mb.Entity<Servicio>().Property(s => s.Precio).HasPrecision(10, 2);
    }
}