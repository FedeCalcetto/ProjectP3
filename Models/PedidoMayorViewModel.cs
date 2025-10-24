using Obligatorio.LogicaNegocio.Entidades;

namespace Programacion3_Obligatorio.Models
{
    public record PedidoMayorViewModel
    {
        //public Cliente Cliente { get; set; }
        public decimal Monto { get; set; }
        public IEnumerable<Pedido> ListaClientesMonto { get; set; }
    }
}
