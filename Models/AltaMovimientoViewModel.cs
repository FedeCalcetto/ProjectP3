
using Obligatorio.LogicaNegocio.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public class AltaMovimientoViewModel
    {
        [Required(ErrorMessage = "El articulo es requerido.")]
        public int ArticuloId { get; set; }
        [Required(ErrorMessage = "El movimiento es requerido.")]
        public int TipoMovimientoId { get; set; }
        [Required(ErrorMessage = "El usuario es requerido.")]
        public string email { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa ni 0")]
        [Required(ErrorMessage = "La cantidad es requerida.")]
        public int Cantidad { get; set; }
    }
}
