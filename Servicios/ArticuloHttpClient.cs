using Newtonsoft.Json;
using Obligatorio.DataTransferObject;
using Obligatorio.LogicaNegocio.Entidades;
using System.Net.Http;

namespace Programacion3_Obligatorio.Servicios
{
    public class ArticuloHttpClient :IArticuloHttpClient
    {
        private readonly HttpClient _httpClient;

        public ArticuloHttpClient(IHttpClientFactory factory, IHttpContextAccessor httpContextAccessor) 
        {
            _httpClient = factory.CreateClient("ArticuloWebApi");
            var accessToken = httpContextAccessor.HttpContext?.Session.GetString("AccessToken");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
        }

        public ListadoArticulosDTO<ArticuloDTO> ArticulosEnMovimientos(DateTime fechaDesde, DateTime fechaHasta)
        {
            var respuesta = _httpClient.GetAsync($"GetMovimientos?fechaDesde={fechaDesde.ToString("MM/dd/yyyy")}&fechaHasta={fechaHasta.ToString("MM/dd/yyyy")}");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return Newtonsoft.Json.JsonConvert.DeserializeObject<ListadoArticulosDTO<ArticuloDTO>> (contenidoRespuesta);
            }
            return null;
        }

        public IEnumerable<ObtenerArticulosDTO> ObtenerArticulos()
        {
            var respuesta = _httpClient.GetAsync($"GetArticulos");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<IEnumerable<ObtenerArticulosDTO>>(contenidoRespuesta);
            }
            return null;
        }
    }
}
