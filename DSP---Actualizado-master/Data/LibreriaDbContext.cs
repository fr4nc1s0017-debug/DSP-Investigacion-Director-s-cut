using Microsoft.EntityFrameworkCore;

namespace DSP.Data
{
    public class LibreriaDbContext : DbContext
    {
        public LibreriaDbContext(DbContextOptions<LibreriaDbContext> options)
            : base(options)
        { }

        // DbSets representan las tablas de la base de datos.
        // Cada propiedad permite consultar y modificar la entidad correspondiente.
        public DbSet<Usuario> Usuarios { get; set; }      // Tabla de usuarios/clientes
        public DbSet<Libro> Libros { get; set; }          // Tabla de libros
        public DbSet<Autor> Autores { get; set; }         // Tabla de autores
        public DbSet<Pedido> Pedidos { get; set; }        // Tabla de pedidos
        public DbSet<DetallePedido> DetallePedidos { get; set; } // Tabla de detalles de pedido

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