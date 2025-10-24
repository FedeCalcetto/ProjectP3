using Obligatorio.DataTransferObject;

namespace Programacion3_Obligatorio.Servicios
{
    public interface IArticuloHttpClient
    {
        ListadoArticulosDTO<ArticuloDTO> ArticulosEnMovimientos(DateTime fechaDesde, DateTime fechaHasta);
        IEnumerable<ObtenerArticulosDTO> ObtenerArticulos();
    }
}
