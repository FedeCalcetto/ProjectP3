using Obligatorio.DataTransferObject;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public class ArticulosEnMovimientosViewModel
    {
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime fechaDesde { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime fechaHasta { get; set; }

        public IEnumerable<ArticuloDTO> ListaDeArticulos { get; set; }
    }
}
