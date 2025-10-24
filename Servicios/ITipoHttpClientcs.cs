using Obligatorio.DataTransferObject;

namespace Programacion3_Obligatorio.Servicios
{
    public interface ITipoHttpClientcs
    {
        IEnumerable<ObtenerTiposDTO> ObtenerTipos();
    }
}
