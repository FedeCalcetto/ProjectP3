using Obligatorio.LogicaNegocio.Entidades;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Programacion3_Obligatorio.Models
{
    public record CrearPedidoViewModel
    {
        public int ClienteID { get; set; }
        [DisplayName("Fecha de entrega")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime FechaDeEntrega { get; set; }
        public decimal Distancia { get; set; }
        public List<ItemViewModel> Items { get; set; }



        public record ItemViewModel
        {
            public int ArticuloId { get; set; }
            public int PedidoId { get; set; }
            public decimal PrecioUnitario { get; set; }
            public int CantidadUnidades { get; set; }
            public decimal PrecioTotal { get; set; } 
        }
    }
}
