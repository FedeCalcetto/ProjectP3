using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.ValueObjects;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public record CrearViewModel
    {

        [Required(ErrorMessage = "El nombre es requerido.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El apellido es requerido.")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "El email es requerido.")]
        public Email Email { get; set; }
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 100 y 6 caracteres")]
        [Required(ErrorMessage = "La conntraseña es requerida.")]
        [DisplayName("Contraseña")]
        public string Contrasena { get; set; }
    }
}
