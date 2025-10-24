using Obligatorio.DataTransferObject;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public class MovimientoPaginacionViewModel
    {
        public int paginaActual { get; set; }
        public int cantidad { get; set; }
        public IEnumerable<MovimientoStockDTO> ListaDeMovimientos { get; set; }
    }
}
