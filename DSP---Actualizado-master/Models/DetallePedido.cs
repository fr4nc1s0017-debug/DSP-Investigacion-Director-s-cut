namespace DSP.Models
{
    public class DetallePedido
    {
        public int DetallePedidoId { get; set; }

        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }

        public int LibroId { get; set; }
        public Libro Libro { get; set; }

        public int Cantidad { get; set; }
    }
}