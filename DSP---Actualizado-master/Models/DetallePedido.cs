// Representa el detalle de un pedido, es decir, cada línea de productos en el pedido.
public class DetallePedido
{
    public int DetallePedidoId { get; set; } // Clave primaria del detalle

    public int PedidoId { get; set; } // Clave foránea hacia Pedido
    public Pedido Pedido { get; set; } // Navegación al pedido

    public int LibroId { get; set; } // Clave foránea hacia Libro
    public Libro Libro { get; set; } // Navegación al libro

    public int Cantidad { get; set; } // Cantidad de ejemplares de este libro en el pedido
}