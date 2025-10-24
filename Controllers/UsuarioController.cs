using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Configuracion;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Obligatorio.LogicaNegocio.ValueObjects;
using Programacion3_Obligatorio.Models;

namespace Programacion3_Obligatorio.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IAgregarUsuario _agregarUsuario;
        private readonly IEliminarUsuario _eliminarUsuario;
        private readonly IEditarUsuario _editarUsuario;
        private readonly IObtenerUsuario _obtenerUsuario;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio, IAgregarUsuario agregarUsuario,IEliminarUsuario eliminarUsuario, IEditarUsuario editarUsuario, IObtenerUsuario obtenerUsuario)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _agregarUsuario = agregarUsuario;
            _eliminarUsuario = eliminarUsuario;
            _editarUsuario = editarUsuario;
            _obtenerUsuario = obtenerUsuario;
        }

        public IActionResult Crear()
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
        public IActionResult Crear(CrearViewModel model)
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("ADMIN"))
            {
                try
                {
                    if (model == null)
                    {
                        return BadRequest("El Usuario es nulo, no podemos seguir adelante");
                    }
                    if (!ModelState.IsValid)
                    {

                        return RedirectToAction("Crear");
                    }
                    else
                    {

                        var entidad = new Usuario
                        {
                            Nombre = model.Nombre,
                            Apellido = model.Apellido,
                            Email = model.Email,
                            Contrasena = model.Contrasena,
                            Rol = "Usuario"
                        };

                        _agregarUsuario.Ejecutar(entidad);
                        
                        return RedirectToAction("Index", "Home");
                    }
                }
                catch (Exception ex)
                {
                    // Aquí sería útil registrar la excepción para propósitos de depuración y monitoreo
                    ViewBag.Error = ex.Message;
                    return View(model);
                }
            }
            else {
                return RedirectToAction("Index", "Home");
            }
        }

        

        

        public IActionResult UsuarioIndex()
        {
            if (HttpContext.Session.GetString("Rol") != null && HttpContext.Session.GetString("Rol").Trim().ToUpper().Equals("USUARIO"))
            {
                return View();
            }
            else
            {
                return RedirectToAction("AdminIndex", "Admin");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
    }

