using System.ComponentModel.DataAnnotations;

// Representa un autor de libros en la librería.
public class Autor
{
    public int AutorId { get; set; } // Clave primaria del autor

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } // Nombre del autor

    public string? Nacionalidad { get; set; } // Nacionalidad del autor (opcional)

    // Relación uno a muchos: Un autor puede tener varios libros.
    public ICollection<Libro> Libros { get; set; }
}