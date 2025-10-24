using Newtonsoft.Json;
using Obligatorio.DataTransferObject;
using Obligatorio.LogicaNegocio.ValueObjects;
using System.Text;

namespace Programacion3_Obligatorio.Servicios
{
    public class UsuarioHttpClient : IUsuarioHttpClient
    {

        private readonly HttpClient _httpClient;

        public UsuarioHttpClient(IHttpClientFactory factory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = factory.CreateClient("UsuarioWebApi");
            //var accessToken = httpContextAccessor.HttpContext?.Session.GetString("AccessToken");
            //_httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
        }

        public void Alta(UsuarioDTO entidad)
        {

            var json = JsonConvert.SerializeObject(entidad);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var respuesta = _httpClient.PostAsync("", data);
            respuesta.Wait();
        }

        public void Eliminar(int id)
        {
            throw new NotImplementedException();
        }

        public void Modificacion(int id, UsuarioDTO entidad)
        {
            throw new NotImplementedException();
        }

        public UsuarioDTO? ObtenerAutor(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<UsuarioDTO> ObtenerAutores()
        {
            throw new NotImplementedException();
        }
        public string Login(string email, string password)
        {
            var payload = new LoginUsuarioDTO
            {
                Email = email,
                Contrasena = password
            };
            var json = JsonConvert.SerializeObject(payload);
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            var respuesta = _httpClient.PostAsync("login", data);

            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string token = respuesta.Result.Content.ReadAsStringAsync().Result;
                return token;
            }
            return string.Empty;
        }

        //public string Login(Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage.Email email, string password)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
