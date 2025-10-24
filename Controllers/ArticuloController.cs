using Microsoft.AspNetCore.Mvc;
using Obligatorio.DataTransferObject;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Programacion3_Obligatorio.Models;
using Programacion3_Obligatorio.Servicios;

namespace Programacion3_Obligatorio.Controllers
{
    public class ArticuloController : Controller
    {
        private readonly IArticuloRepositorio _articuloRepositorio;
        private readonly IAgregarArticulo _agregarArticulo;
        private readonly IArticuloHttpClient _articuloHttpClient;

        public ArticuloController(IAgregarArticulo agregarArticulo, IArticuloRepositorio articuloRepositorio,IArticuloHttpClient articuloHttpClient)
        {
            _agregarArticulo = agregarArticulo;
            _articuloRepositorio = articuloRepositorio;
            _articuloHttpClient = articuloHttpClient;
        }

        public IActionResult CrearArticulo()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearArticulo(CrearArticuloViewModel modelo)
        {

            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                try
                {
                    if (modelo == null)
                    {
                        return BadRequest("El articulo es nulo, no podemos seguir adelante");
                    }
                    if (!ModelState.IsValid)
                    {

                        return RedirectToAction("CrearArticulo");
                    }
                    else
                    {

                        var entidad = new Articulo
                        {
                            Nombre = modelo.Nombre,
                            Descripcion = modelo.Descripcion,
                            PrecioDeVenta = modelo.PrecioDeVenta,
                            Codigo = modelo.Codigo,
                            Stock = modelo.Stock

                        };

                        _articuloRepositorio.CodigoExiste(entidad.Codigo);
                        _articuloRepositorio.NombreExiste(entidad.Nombre);
                        _agregarArticulo.Ejecutar(entidad);
                        return RedirectToAction("Index", "Home");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return View(modelo);
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        public IActionResult ArticulosEnMovimientos()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArticulosEnMovimientos(ArticulosEnMovimientosViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && 
                HttpContext.Session.GetString("AccessToken") != null)
            {

                try
                {


                    ListadoArticulosDTO<ArticuloDTO> listaDeArticulos = _articuloHttpClient.ArticulosEnMovimientos(modelo.fechaDesde, modelo.fechaHasta);

                    var viewModel = new ArticulosEnMovimientosViewModel
                    {
                        ListaDeArticulos = listaDeArticulos.Items
                    };

                    return View(viewModel);
                }
                catch (Exception ex)
                {
                    TempData["error"] = true;
                    TempData["MensajeError"] = ex.Message;
                    return RedirectToAction("ArticulosEnMovimientos");
                }



            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
