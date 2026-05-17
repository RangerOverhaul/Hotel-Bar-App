using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using HotelApp.Models;

namespace HotelApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<AlfitrionProducto> AlfitrionProductos { get; set; }
        public DbSet<AlfitrionHabitacion> AlfitrionHabitaciones { get; set; }
        public DbSet<Cover> Covers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AppConfig> AppConfigs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "MicrosoftEdge",
                "CacheStore",
                "data.db"
            );

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            optionsBuilder.UseSqlite($"Data Source={dbPath};Password=TuClaveUltraSecreta123!");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Decimales
            modelBuilder.Entity<Cliente>()
                .Property(c => c.AlfitrionCuentaAPagar)
                .HasColumnType("REAL");

            modelBuilder.Entity<Producto>()
                .Property(p => p.ProductoPrecio)
                .HasColumnType("REAL");

            modelBuilder.Entity<Habitacion>()
                .Property(h => h.HabitacionPrecioHora)
                .HasColumnType("REAL");

            modelBuilder.Entity<AlfitrionProducto>()
                .Property(ap => ap.CompraTotal)
                .HasColumnType("REAL");

            modelBuilder.Entity<AlfitrionHabitacion>()
                .Property(ah => ah.HabitacionCuentaTotal)
                .HasColumnType("REAL");

            // Índices únicos
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.AlfitrionCedula)
                .IsUnique();

            modelBuilder.Entity<Producto>()
                .HasIndex(p => p.ProductoCodigo)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Cedula)
                .IsUnique();

            // Relaciones AlfitrionProducto
            modelBuilder.Entity<AlfitrionProducto>()
                .HasOne(ap => ap.Cliente)
                .WithMany(c => c.Productos)
                .HasForeignKey(ap => ap.AlfitrionId);

            modelBuilder.Entity<AlfitrionProducto>()
                .HasOne(ap => ap.Producto)
                .WithMany(p => p.AlfitrionProductos)
                .HasForeignKey(ap => ap.ProductoId);

            modelBuilder.Entity<AlfitrionProducto>()
                .HasOne(ap => ap.Habitacion)
                .WithMany()
                .HasForeignKey(ap => ap.HabitacionId);

            // Relaciones AlfitrionHabitacion
            modelBuilder.Entity<AlfitrionHabitacion>()
                .HasOne(ah => ah.Cliente)
                .WithMany(c => c.Habitaciones)
                .HasForeignKey(ah => ah.AlfitrionId);

            modelBuilder.Entity<AlfitrionHabitacion>()
                .HasOne(ah => ah.Habitacion)
                .WithMany(h => h.AlfitrionHabitaciones)
                .HasForeignKey(ah => ah.HabitacionId);

            modelBuilder.Entity<Cover>()
                .Property(c => c.CoverValor)
                .HasColumnType("REAL");

            modelBuilder.Entity<Cover>()
                .HasOne(c => c.Cliente)
                .WithMany(cl => cl.Covers)
                .HasForeignKey(c => c.AlfitrionId);

            modelBuilder.Entity<Cover>()
                .HasOne(c => c.Habitacion)
                .WithMany(h => h.Covers)
                .HasForeignKey(c => c.HabitacionId);
        }
    }
}