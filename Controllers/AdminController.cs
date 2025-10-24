using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Obligatorio.LogicaNegocio.ValueObjects;
using Programacion3_Obligatorio.Models;

namespace Programacion3_Obligatorio.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IObtenerUsuarios _obtenerUsuarios;
        private readonly IEliminarUsuario _eliminarUsuario;
        private readonly IObtenerUsuario _obtenerUsuario;
        private readonly IEditarUsuario _editarUsuario;


        public AdminController(IUsuarioRepositorio usuarioRepositorio, IObtenerUsuarios obtenerUsuarios, IEliminarUsuario eliminarUsuario,
            IObtenerUsuario obtenerUsuario, IEditarUsuario editarUsuario)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _obtenerUsuarios = obtenerUsuarios;
            _eliminarUsuario = eliminarUsuario;
            _obtenerUsuario = obtenerUsuario;
            _editarUsuario = editarUsuario;
        }

        public IActionResult EliminarUsuario(int id)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO"))
            {
                var entidad = _obtenerUsuario.Ejecutar(id);
                var modelo = new EliminarUsuarioViewModel()
                {

                    id = entidad.Id
                };
                return View(modelo);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id, EliminarUsuarioViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO"))
            {
                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                try
                {
                    _eliminarUsuario.Ejecutar(id);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return View("EliminarUsuario");
                }

                return RedirectToAction("AdminIndex");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult EditarUsuario(int id)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO"))
            {
                var entidad = _obtenerUsuario.Ejecutar(id);
                var modelo = new EditarUsuarioViewModel()
                {
                    Nombre = entidad.Nombre,
                    Apellido = entidad.Apellido,
                    Email = entidad.Email,
                    Contrasena = entidad.Contrasena,
                    Rol = entidad.Rol
                };
                return View(modelo);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarUsuario(int id,Usuario u, EditarUsuarioViewModel modelo)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO"))
            {
                if (id != u.Id)
                {
                    ViewBag.Error = "El identificador de instancia no coincide.";
                    return View(u);
                }
                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                try
                {
                    _editarUsuario.Ejecutar(u);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return View("EditarUsuario");
                }

                return RedirectToAction("AdminIndex"); 
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        public IActionResult AdminIndex()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ENCARGADO"))
            {
                
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}

