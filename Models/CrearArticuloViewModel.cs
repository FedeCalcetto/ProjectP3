using Obligatorio.LogicaNegocio.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public record CrearArticuloViewModel
    {
        [StringLength(200, MinimumLength = 10, ErrorMessage = "El nombre debe tener entre 200 y 10 caracteres")]
        public string Nombre { get; set; }
        [StringLength(500, MinimumLength = 3, ErrorMessage = "La descripción debe tener entre 500 y 3 caracteres")]
        public string Descripcion { get; set; }
        public int PrecioDeVenta { get; set; }
        [StringLength(13, MinimumLength = 13, ErrorMessage = "El codigo debe tener entre 13 caracteres")]
        [Required(ErrorMessage = "El codigo es requerido.")]
        public string Codigo { get; set; }
        public int Stock { get; set; }
    }
}
