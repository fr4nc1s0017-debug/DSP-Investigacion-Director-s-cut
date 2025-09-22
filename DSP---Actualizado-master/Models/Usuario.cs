using System.ComponentModel.DataAnnotations;

// Representa un usuario/cliente de la librería.
public class Usuario
{
    public int UsuarioId { get; set; } // Clave primaria del usuario

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
    public string Nombre { get; set; } // Nombre completo del usuario

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El formato del correo es inválido")]
    [StringLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres")]
    public string Correo { get; set; } // Correo electrónico

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [RegularExpression(@"^(\d{4}[- ]?\d{4})$", ErrorMessage = "El teléfono debe tener el formato 73659158, 7365-9158 o 7365 9158")]
    public string Telefono { get; set; } // Teléfono de contacto

    [Required(ErrorMessage = "La dirección es obligatoria")]
    [StringLength(200, ErrorMessage = "La dirección no puede tener más de 200 caracteres")]
    public string Direccion { get; set; } // Dirección física

    // Relación uno a muchos: Un usuario puede tener varios pedidos.
    public ICollection<Pedido> Pedidos { get; set; }
}