using System.Collections.Generic;
using System.Reflection.Emit;
using DSP.Models;
using Microsoft.EntityFrameworkCore;

namespace DSP.Data
{
    public class LibreriaDbContext : DbContext
    {
        public LibreriaDbContext(DbContextOptions<LibreriaDbContext> options)
            : base(options)
        { }

        // DbSets para las entidades
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Pedido -> DetallePedido: Desactivamos la eliminación en cascada
            modelBuilder.Entity<DetallePedido>()
                .HasOne(dp => dp.Pedido)
                .WithMany(p => p.DetallePedidos)
                .HasForeignKey(dp => dp.PedidoId)
                .OnDelete(DeleteBehavior.Restrict); // No eliminación en cascada

            // Relación DetallePedido -> Libro: Desactivamos la eliminación en cascada
            modelBuilder.Entity<DetallePedido>()
                .HasOne(dp => dp.Libro)
                .WithMany(l => l.DetallePedidos)
                .HasForeignKey(dp => dp.LibroId)
                .OnDelete(DeleteBehavior.Restrict); // No eliminación en cascada
        }
    }

}