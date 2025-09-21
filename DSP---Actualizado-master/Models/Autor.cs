using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DSP.Models
{
    public class Autor
    {
        public int AutorId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = null!;

        public string? Nacionalidad { get; set; }

        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}