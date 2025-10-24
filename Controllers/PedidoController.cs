using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Programacion3_Obligatorio.Models;
using System.Linq;
using static Programacion3_Obligatorio.Models.CrearPedidoViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Programacion3_Obligatorio.Controllers
{
    public class PedidoController : Controller
    {

        private readonly IPedidosMayoresAMonto _pedidosMayoresAMonto;
        private readonly IAgregarPedido _agregarPedido;
        private readonly IObtenerCliente _obtenerCliente;
        private readonly IObtenerArticulos _obtenerArticulos;
        private readonly IPedidoRepositorio _pedidoRepositorio;
        private readonly IPedidosAanular _pedidosAanular;
        private readonly IObtenerClientes _obtenerClientes;
        private readonly IAnularPedido _anularPedido;
        private readonly IObtenerArticulo _obtenerArticulo;
        public PedidoController(IPedidosMayoresAMonto pedidosMayoresAMonto, IAgregarPedido agregarPedido, IObtenerCliente obtenerCliente,
            IObtenerArticulos obtenerArticulos, IPedidoRepositorio pedidoRepositorio, IPedidosAanular pedidosAanular,
            IObtenerClientes obtenerClientes, IAnularPedido anularPedido,IObtenerArticulo obtenerArticulo)
        {
            _pedidosMayoresAMonto = pedidosMayoresAMonto;
            _agregarPedido = agregarPedido;
            _obtenerCliente = obtenerCliente;
            _obtenerArticulos = obtenerArticulos;
            _pedidoRepositorio = pedidoRepositorio;
            _pedidosAanular = pedidosAanular;
            _obtenerClientes = obtenerClientes;
            _anularPedido = anularPedido;

        }

        public IActionResult ConsultaMonto()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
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
        public IActionResult ConsultaMonto(decimal monto)
        {

            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                if (ModelState.IsValid)
                {
                    try
                    {

                        IEnumerable<Pedido> listaClientesMonto = _pedidosMayoresAMonto.Ejecutar(monto);


                        var viewModel = new PedidoMayorViewModel
                        {
                            ListaClientesMonto = listaClientesMonto
                        };


                        return View(viewModel);
                    }
                    catch (Exception ex)
                    {
                        TempData["error"] = true;
                        TempData["MensajeError"] = ex.Message;
                        return RedirectToAction("ConsultaMonto");
                    }
                }
                return RedirectToAction("ConsultaMonto");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

                

        }
        public IActionResult AnularPedido()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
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
        public IActionResult AnularPedido(DateOnly FechaDePedido)
        {

            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                if (ModelState.IsValid)
                {
                    try
                    {


                        IEnumerable<Pedido> listaDePedidos = _pedidosAanular.Ejecutar(FechaDePedido);


                        var viewModel = new AnularPedidoViewModel
                        {
                            listaDePedidos = listaDePedidos,
                            FechaDePedido = FechaDePedido
                        };

                        return View(viewModel);
                    }
                    catch (Exception ex)
                    {
                        TempData["error"] = true;
                        TempData["MensajeError"] = ex.Message;
                        return RedirectToAction("AnularPedido");
                    }
                }
                return RedirectToAction("AnularPedido");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

                
        }

        public IActionResult PedidoAanular(int id)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                _anularPedido.Ejecutar(id);
                return RedirectToAction("AnularPedido");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
                
        }

        public IActionResult CrearPedido()
        {

            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                CrearPedidoViewModel model = new CrearPedidoViewModel
                {
                    Items = new List<ItemViewModel>()
                };


                var articulos = _obtenerArticulos.Ejecutar();
                var clientes = _obtenerClientes.Ejecutar();

                var elementosCliente = clientes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nombre
                }).ToList();

                var elementos = articulos.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Nombre},{a.PrecioDeVenta}"
                }).ToList();

                ViewBag.elementosCliente = new SelectList(elementosCliente, "Value", "Text");
                ViewBag.Elementos = new SelectList(elementos, "Value", "Text");

                return View(model);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

                
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearPedido(CrearPedidoViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                var articulos = _obtenerArticulos.Ejecutar();
                var clientes = _obtenerClientes.Ejecutar();

                var elementosCliente = clientes.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nombre
                }).ToList();

                var elementos = articulos.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = $"{a.Nombre},{a.PrecioDeVenta}"
                }).ToList();

                ViewBag.elementosCliente = new SelectList(elementosCliente, "Value", "Text");
                ViewBag.Elementos = new SelectList(elementos, "Value", "Text");


                try
                {
                    if (modelo == null)
                    {
                        return BadRequest("El Pedido es nulo, no podemos seguir adelante");
                    }

                    var cliente = _obtenerCliente.Ejecutar(modelo.ClienteID);



                    if (cliente == null)
                    {
                        return BadRequest("El Cliente es nulo, no podemos seguir adelante");
                    }

                    if (!ModelState.IsValid)
                    {
                        return View(modelo);
                    }

                    TimeSpan diferencia = modelo.FechaDeEntrega - DateTime.Now;
                    Pedido entidad;

                    if (diferencia.TotalDays >= 7)
                    {
                        entidad = new PedidoComun
                        {
                            Cliente = cliente,
                            FechaDePedido = DateOnly.FromDateTime(DateTime.Now),
                            FechaDeEntrega = modelo.FechaDeEntrega,
                            Distancia = modelo.Distancia,
                            Items = modelo.Items.Select(i => new ItemPedido
                            {
                                ArticuloId = i.ArticuloId,
                                PedidoId = i.PedidoId,
                                PrecioUnitario = i.PrecioUnitario,
                                CantidadUnidades = i.CantidadUnidades,
                            }).ToList(),
                            Anulado = false,
                            Entregado = false,
                        };
                    }
                    else
                    {
                        entidad = new PedidoExpress
                        {
                            Cliente = cliente,
                            FechaDePedido = DateOnly.FromDateTime(DateTime.Now),
                            FechaDeEntrega = modelo.FechaDeEntrega,
                            Distancia = modelo.Distancia,

                            Items = modelo.Items.Select(i => new ItemPedido
                            {
                                ArticuloId = i.ArticuloId,
                                PedidoId = i.PedidoId,
                                PrecioUnitario = i.PrecioUnitario,
                                CantidadUnidades = i.CantidadUnidades,
                            }).ToList(),
                            Anulado = false,
                            Entregado = false,
                        };
                    }



                    _agregarPedido.Ejecutar(entidad);
                    entidad.Monto = _pedidoRepositorio.CalcularMontoPedido(entidad.Id);

                    if (entidad is PedidoComun)
                    {
                        entidad.Monto = entidad.CalcularRecargo(entidad.Monto);
                    }
                    if (entidad is PedidoExpress)
                    {
                        entidad.Monto = entidad.CalcularRecargo(entidad.Monto);
                    }

                    return RedirectToAction("Index", "Home");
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
        
    }
}

