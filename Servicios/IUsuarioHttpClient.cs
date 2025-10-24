using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Obligatorio.DataTransferObject;

namespace Programacion3_Obligatorio.Servicios
{
    public interface IUsuarioHttpClient
    {
        IEnumerable<UsuarioDTO> ObtenerAutores();
        void Alta(UsuarioDTO autor);
        void Modificacion(int id, UsuarioDTO autor);
        UsuarioDTO? ObtenerAutor(int id);
        void Eliminar(int id);
        string Login(string email, string password);
    }
}
