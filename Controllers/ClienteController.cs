using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Programacion3_Obligatorio.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Programacion3_Obligatorio.Controllers
{
    public class ClienteController : Controller
    {

        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IClienteFiltradoPorNombre _clienteFiltradoPorNombre;

        public ClienteController(IClienteRepositorio clienteRepositorio, IClienteFiltradoPorNombre clienteFiltradoPorNombre)
        {
            _clienteRepositorio = clienteRepositorio;
            _clienteFiltradoPorNombre = clienteFiltradoPorNombre;
  
        }

        public IActionResult Consulta()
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
        public IActionResult Consulta(string? RazonSocial) 
        {

            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                if (ModelState.IsValid)
                {
                    try
                    {

                        IEnumerable<Cliente> listaClientes = _clienteFiltradoPorNombre.Ejecutar(RazonSocial);


                        var viewModel = new BuscarClienteViewModel
                        {
                            ListaClientes = listaClientes
                        };


                        return View(viewModel);
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = "Los datos no pueden ser nulos";
                        ViewBag.Error = ex.Message;
                        return RedirectToAction("Consulta");
                    }

                }
                return RedirectToAction("Consulta");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }
    }
}
