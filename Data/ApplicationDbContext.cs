using Microsoft.EntityFrameworkCore;
using SistemaAlquilerVehiculos.Models;

namespace SistemaAlquilerVehiculos.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Alquiler> Alquileres => Set<Alquiler>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.ToTable("Vehiculos");
            entity.HasKey(vehiculo => vehiculo.VehiculoId);

            entity.Property(vehiculo => vehiculo.VehiculoId).HasColumnName("vehiculo_id");
            entity.Property(vehiculo => vehiculo.Marca).HasColumnName("marca").HasMaxLength(60).IsRequired();
            entity.Property(vehiculo => vehiculo.Modelo).HasColumnName("modelo").HasMaxLength(60).IsRequired();
            entity.Property(vehiculo => vehiculo.Anio).HasColumnName("anio").IsRequired();
            entity.Property(vehiculo => vehiculo.Categoria).HasColumnName("categoria").HasMaxLength(80).IsRequired();
            entity.Property(vehiculo => vehiculo.TipoVehiculo).HasColumnName("tipo_vehiculo").HasMaxLength(80).IsRequired();
            entity.Property(vehiculo => vehiculo.CaracteristicasPrincipales).HasColumnName("caracteristicas_principales").HasMaxLength(220).IsRequired();
            entity.Property(vehiculo => vehiculo.UsosComunes).HasColumnName("usos_comunes").HasMaxLength(160).IsRequired();
            entity.Property(vehiculo => vehiculo.ImagenUrl).HasColumnName("imagen_url").HasMaxLength(180).IsRequired();
            entity.Property(vehiculo => vehiculo.Disponible).HasColumnName("disponible").IsRequired();
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.HasKey(cliente => cliente.ClienteId);

            entity.Property(cliente => cliente.ClienteId).HasColumnName("cliente_id");
            entity.Property(cliente => cliente.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
            entity.Property(cliente => cliente.Apellido).HasColumnName("apellido").HasMaxLength(80).IsRequired();
            entity.Property(cliente => cliente.Licencia).HasColumnName("licencia").HasMaxLength(30).IsRequired();
            entity.Property(cliente => cliente.Telefono).HasColumnName("telefono").HasMaxLength(20).IsRequired();

            entity.HasIndex(cliente => cliente.Licencia).IsUnique();
        });

        modelBuilder.Entity<Alquiler>(entity =>
        {
            entity.ToTable("Alquileres");
            entity.HasKey(alquiler => alquiler.AlquilerId);

            entity.Property(alquiler => alquiler.AlquilerId).HasColumnName("alquiler_id");
            entity.Property(alquiler => alquiler.VehiculoId).HasColumnName("vehiculo_id").IsRequired();
            entity.Property(alquiler => alquiler.ClienteId).HasColumnName("cliente_id").IsRequired();
            entity.Property(alquiler => alquiler.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date").IsRequired();
            entity.Property(alquiler => alquiler.FechaFin).HasColumnName("fecha_fin").HasColumnType("date").IsRequired();
            entity.Property(alquiler => alquiler.Estado).HasColumnName("estado").HasMaxLength(20).IsRequired();
            entity.Property(alquiler => alquiler.Total).HasColumnName("total").HasColumnType("decimal(10,2)").IsRequired();

            entity.HasOne(alquiler => alquiler.Vehiculo)
                .WithMany(vehiculo => vehiculo.Alquileres)
                .HasForeignKey(alquiler => alquiler.VehiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(alquiler => alquiler.Cliente)
                .WithMany(cliente => cliente.Alquileres)
                .HasForeignKey(alquiler => alquiler.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
