using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using Obligatorio.DataTransferObject;
using Obligatorio.LogicaNegocio.Entidades;
using System.Net.Http;
using System.Text;

namespace Programacion3_Obligatorio.Servicios
{
    public class MovimientoStockHttpClient : IMovimientoStockHttpClient
    {
        private readonly HttpClient _httpClient;

        public MovimientoStockHttpClient(IHttpClientFactory factory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = factory.CreateClient("MovimientoStockWebApi");
            var accessToken = httpContextAccessor.HttpContext?.Session.GetString("AccessToken");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
        }
        public void Alta(int ArticuloId, int TipoMovimientoId,string email, int Cantidad)
        {
            
            var payload = new AgregarMovimientoStockDTO
            {
                
                articuloId = ArticuloId,
                tipoId = TipoMovimientoId,
                email=email,
                cantidad=Cantidad

            };
            var json = JsonConvert.SerializeObject(payload);
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            var respuesta = _httpClient.PostAsync("Alta", data);

            respuesta.Wait();

            if (!respuesta.Result.IsSuccessStatusCode)
            {
                throw new Exception("Error al agregar el movimiento");
            }
        }

        public ListadoMovimientoDTO<MovimientoStockDTO> ListadoMovimientos(int articuloId, int tipoId)
        {
            var respuesta = _httpClient.GetAsync($"ListadoMovimientos?articuloId={articuloId}&tipoId={tipoId}");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return Newtonsoft.Json.JsonConvert.DeserializeObject<ListadoMovimientoDTO<MovimientoStockDTO>>(contenidoRespuesta);
            }
            return null;
        }

        public PaginacionMovimientoDTO<MovimientoStockDTO> MovimientosPaginacion(int pagina, int cantidad)
        {
            var respuesta = _httpClient.GetAsync($"MovimientosPaginacion?pagina={pagina}&cantidad={cantidad}");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return Newtonsoft.Json.JsonConvert.DeserializeObject<PaginacionMovimientoDTO<MovimientoStockDTO>>(contenidoRespuesta);
            }
            return null;
        }

        public IEnumerable<ListadoResumenDTO> ResumenAnual()
        {
            var respuesta = _httpClient.GetAsync($"ResumenAnual");
            respuesta.Wait();

            if (respuesta.Result.IsSuccessStatusCode)
            {
                string contenidoRespuesta = respuesta.Result.Content.ReadAsStringAsync().Result;
                return Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<ListadoResumenDTO>>(contenidoRespuesta);
            }
            return null;
        }
    }
}
