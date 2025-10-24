using Obligatorio.LogicaNegocio.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Programacion3_Obligatorio.Models
{
    public class LoginUsuarioViewModel
    {
        [Required]
        //[EmailAddress(ErrorMessage = "El valor ingresado no cumple con el formato esperado.")]
        public string Email { get; init; }
        [Required]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "La contraseña no cumple con los requisitos mínimos.")]
        public string Password { get; init; }
    }
}
