using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Obligatorio.LogicaNegocio.ValueObjects;

namespace Programacion3_Obligatorio.Models
{
    public record EditarUsuarioViewModel
    {
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El apellido es requerido.")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "El email es requerido.")]
        public Email Email { get; set; }
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 100 y 6 caracteres")]
        [Required(ErrorMessage = "La conntraseña es requerida.")]
        public string Contrasena { get; set; }
        public string Rol { get; set; }
    }
}
