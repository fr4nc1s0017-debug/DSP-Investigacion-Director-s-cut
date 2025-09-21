using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DSP.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; }  // PK

        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un libro")]
        public int LibroId { get; set; }
        public Libro Libro { get; set; }

        [Required(ErrorMessage = "Debe ingresar una cantidad")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0")]
        public int Cantidad { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha del Pedido")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El estado del pedido es obligatorio")]
        [RegularExpression("Pendiente|Entregado|Cancelado", ErrorMessage = "Estado inválido")]
        public string Estado { get; set; } = "Pendiente";

        [DataType(DataType.Currency)]
        public decimal PrecioUnitario { get; set; }

        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

        public ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();
    }
}