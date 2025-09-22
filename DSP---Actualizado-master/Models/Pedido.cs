using System.ComponentModel.DataAnnotations;

// Representa un pedido realizado por un usuario.
public class Pedido
{
    public int PedidoId { get; set; } // Clave primaria del pedido

    [Required(ErrorMessage = "Debe seleccionar un cliente")]
    public int UsuarioId { get; set; } // Clave foránea hacia Usuario

    public Usuario Usuario { get; set; } // Navegación al usuario que realizó el pedido

    [Required(ErrorMessage = "Debe seleccionar un libro")]
    public int LibroId { get; set; } // Clave foránea hacia Libro

    public Libro Libro { get; set; } // Navegación al libro pedido

    [Required(ErrorMessage = "Debe ingresar una cantidad")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0")]
    public int Cantidad { get; set; } // Cantidad de ejemplares pedidos

    [DataType(DataType.Date)]
    [Display(Name = "Fecha del Pedido")]
    public DateTime Fecha { get; set; } // Fecha en que se realizó el pedido

    [Required(ErrorMessage = "El estado del pedido es obligatorio")]
    [RegularExpression("Pendiente|Entregado|Cancelado", ErrorMessage = "Estado inválido")]
    public string Estado { get; set; } // Estado actual del pedido

    [DataType(DataType.Currency)]
    public decimal PrecioUnitario { get; set; } // Precio unitario del libro en el pedido

    [DataType(DataType.Currency)]
    public decimal Total { get; set; } // Total del pedido

    // Relación uno a muchos: Un pedido puede tener varios detalles.
    public ICollection<DetallePedido> DetallePedidos { get; set; }
}