using Obligatorio.LogicaNegocio.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public record EliminarUsuarioViewModel
    {
        [Required(ErrorMessage = "El id es requerido.")]
        public int id { get; set; }

    }
}
