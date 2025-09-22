using System.ComponentModel.DataAnnotations;

// Representa un libro disponible en la librería.
public class Libro
{
    public int LibroId { get; set; } // Clave primaria del libro

    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(150, ErrorMessage = "El título no puede tener más de 150 caracteres")]
    public string Titulo { get; set; } // Título del libro

    [Required(ErrorMessage = "El autor es obligatorio")]
    public int AutorId { get; set; } // Clave foránea hacia Autor

    public Autor Autor { get; set; } // Navegación al autor del libro

    [Range(1000, 2100, ErrorMessage = "El año debe estar entre 1000 y 2100")]
    [Display(Name = "Año de Publicación")]
    public int Anio { get; set; } // Año de publicación

    [StringLength(20, ErrorMessage = "El ISBN no puede tener más de 20 caracteres")]
    public string ISBN { get; set; } // Código ISBN del libro

    [Range(1, 10000, ErrorMessage = "La cantidad debe estar entre 1 y 10,000")]
    public int Cantidad { get; set; } // Cantidad de ejemplares disponibles

    [Range(0.01, 9999.99, ErrorMessage = "El precio debe ser mayor que 0 y menor a 10,000")]
    [DataType(DataType.Currency)]
    public decimal Precio { get; set; } // Precio unitario del libro

    // Relación uno a muchos: Un libro puede estar en varios detalles de pedido.
    public ICollection<DetallePedido> DetallePedidos { get; set; }
}