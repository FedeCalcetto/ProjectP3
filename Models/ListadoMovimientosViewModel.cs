using Obligatorio.DataTransferObject;
using Obligatorio.LogicaNegocio.Entidades;

namespace Programacion3_Obligatorio.Models
{
    public class ListadoMovimientosViewModel
    {
        public int ArticuloId { get; set; }
        public int TipoId { get; set; }
        public IEnumerable<MovimientoStockDTO> ListaDeMovimientos { get; set; }
    }
}
