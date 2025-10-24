using Obligatorio.LogicaNegocio.Entidades;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public record AnularPedidoViewModel
    {
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateOnly FechaDePedido { get; set; }
        public IEnumerable<Pedido> listaDePedidos { get; set; }
    }
}
