using Newtonsoft.Json;
using Obligatorio.DataTransferObject;
using System.Net.Http;

namespace Programacion3_Obligatorio.Servicios
{
    public class TipoHttpClient : ITipoHttpClientcs
    {
        private readonly HttpClient _httpClient;

        public TipoHttpClient(IHttpClientFactory factory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = factory.CreateClient("TipoWebApi");
            var accessToken = httpContextAccessor.HttpContext?.Session.GetString("AccessToken");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
        }

        public IEnumerable<ObtenerTiposDTO> ObtenerTipos()
        {
            var respuesta = _httpClient.GetAsync($"GetTipos");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<IEnumerable<ObtenerTiposDTO>>(contenidoRespuesta);
            }
            return null;
        }
    }
}
