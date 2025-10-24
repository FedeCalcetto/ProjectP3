using Obligatorio.LogicaNegocio.Entidades;

namespace Programacion3_Obligatorio.Models
{
    public record BuscarClienteViewModel
    {
        public string? RazonSocial { get; set; }
        public IEnumerable<Cliente> ListaClientes { get; set; }
    }
}
