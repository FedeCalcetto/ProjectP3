using Obligatorio.DataTransferObject;
using Obligatorio.LogicaNegocio.Entidades;

namespace Programacion3_Obligatorio.Servicios
{
    public interface IMovimientoStockHttpClient
    {
        void Alta(int ArticuloId, int TipoMovimientoId, string email, int Cantidad);
        ListadoMovimientoDTO<MovimientoStockDTO> ListadoMovimientos(int articuloId, int tipoId);

        IEnumerable<ListadoResumenDTO> ResumenAnual();
        PaginacionMovimientoDTO<MovimientoStockDTO> MovimientosPaginacion( int pagina, int cantidad);
    }
}
