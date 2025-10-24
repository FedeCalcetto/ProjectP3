using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Obligatorio.DataTransferObject;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Configuracion;
using Obligatorio.LogicaNegocio.Entidades;
using Programacion3_Obligatorio.Models;
using Programacion3_Obligatorio.Servicios;

namespace Programacion3_Obligatorio.Controllers
{
    public class MovimientoStockController : Controller
    {
        private readonly IObtenerArticulos _obtenerArticulos;
        private readonly IObtenerTodosTipoMovimiento _obtenerTipos;
        private readonly IMovimientoStockHttpClient _movimientoStockHttpClient;
        private readonly IArticuloHttpClient _articuloHttpClient;
        private readonly ITipoHttpClientcs _tipoHttpClientcs; 
        public MovimientoStockController(IObtenerArticulos obtenerArticulos, IObtenerTodosTipoMovimiento obtenerTipos, 
            IMovimientoStockHttpClient movimientoStockHttpClient, IArticuloHttpClient articuloHttpClient, ITipoHttpClientcs tipoHttpClientcs)
        {
            _obtenerArticulos = obtenerArticulos;
            _obtenerTipos = obtenerTipos;
            _movimientoStockHttpClient = movimientoStockHttpClient;
            _articuloHttpClient = articuloHttpClient;
            _tipoHttpClientcs = tipoHttpClientcs;
        }
        public IActionResult Alta()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") &&
                HttpContext.Session.GetString("AccessToken") != null)
            {

                var articulos = _articuloHttpClient.ObtenerArticulos();
                var tipos = _tipoHttpClientcs.ObtenerTipos();
                var elementos = articulos.Select(a => new SelectListItem
                {
                    Value = a.ArticuloId.ToString(),
                    Text = $"{a.Nombre}"
                }).ToList();
                var elementosTipo = tipos.Select(t => new SelectListItem
                {
                    Value = t.TipoId.ToString(),
                    Text = $"{t.Nombre}"
                }).ToList();
                ViewBag.Elementos = new SelectList(elementos, "Value", "Text");
                ViewBag.ElementosTipo = new SelectList(elementosTipo, "Value", "Text");
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
            
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Alta(AltaMovimientoViewModel modelo)
        {
            
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && HttpContext.Session.GetString("AccessToken")!=null)
            {
                var articulos = _articuloHttpClient.ObtenerArticulos();
                var tipos = _obtenerTipos.Ejecutar();
                var elementos = articulos.Select(a => new SelectListItem
                {
                    Value = a.ArticuloId.ToString(),
                    Text = $"{a.Nombre}"
                }).ToList();
                var elementosTipo = tipos.Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = $"{t.Nombre}"
                }).ToList();
                ViewBag.Elementos = new SelectList(elementos, "Value", "Text");
                ViewBag.ElementosTipo = new SelectList(elementosTipo, "Value", "Text");
                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                try
                {
                    _movimientoStockHttpClient.Alta(modelo.ArticuloId, modelo.TipoMovimientoId, modelo.email, modelo.Cantidad);
                    return RedirectToAction("AdminIndex", "Admin");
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

        public IActionResult ListadoMovimientos()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && HttpContext.Session.GetString("AccessToken") != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
                

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ListadoMovimientos(ListadoMovimientosViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && 
                HttpContext.Session.GetString("AccessToken") != null)
            {

                    try
                    {


                        ListadoMovimientoDTO<MovimientoStockDTO> listaDeMovimientos = _movimientoStockHttpClient.ListadoMovimientos
                        (modelo.ArticuloId, modelo.TipoId);

                        var viewModel = new ListadoMovimientosViewModel
                        {
                            ListaDeMovimientos = listaDeMovimientos.Items
                        };

                        return View(viewModel);
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                        return RedirectToAction("ListadoMovimientos");
                    }
                
                    
                
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

                
        }

        public IActionResult MovimientosPaginado(int paginaActual = 1, int cantidad = 10)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && HttpContext.Session.GetString("AccessToken") != null)
            {
                var resultadoPaginacion = _movimientoStockHttpClient.MovimientosPaginacion(paginaActual, cantidad);

                var modelo = new MovimientoPaginacionViewModel
                {
                    paginaActual = paginaActual,
                    cantidad = cantidad,
                    ListaDeMovimientos = resultadoPaginacion.Items
                };

                ViewBag.TotalPaginas = resultadoPaginacion.TotalPaginas;
                ViewBag.PaginaActual = resultadoPaginacion.PaginaActual;

                return View(modelo);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MovimientosPaginados(MovimientoPaginacionViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO") && HttpContext.Session.GetString("AccessToken") != null)
            {
                string? tope = ConfigurationHelper.Obtener(ConfigurationHelper.TopePaginacion);
                if (tope != null && int.TryParse(tope, out int topeparseado))
                {
                    if (modelo.cantidad > topeparseado)
                    {
                        return BadRequest("el tope maximo es 11");
                    }

                }
                try
                {
                    PaginacionMovimientoDTO<MovimientoStockDTO> listaDeMovimientos = _movimientoStockHttpClient.MovimientosPaginacion
                        (modelo.paginaActual, modelo.cantidad);

                    modelo.ListaDeMovimientos = listaDeMovimientos.Items;
                    ViewBag.TotalPaginas = listaDeMovimientos.TotalPaginas;
                    ViewBag.PaginaActual = listaDeMovimientos.PaginaActual;

                    return View("MovimientosPaginado", modelo);
                }
                catch (Exception ex)
                {
                    TempData["error"] = true;
                    TempData["MensajeError"] = ex.Message;
                    return RedirectToAction("MovimientosPaginado");
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
                
        }

        public IActionResult ResumenAnual()
        {
            var resumen = _movimientoStockHttpClient.ResumenAnual();
            return View(resumen);
        }
    }
}
