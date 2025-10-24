using Microsoft.AspNetCore.Mvc;
using Obligatorio.EntityFrameWork;
using Obligatorio.EntityFrameWork.Repositorios;
using Obligatorio.LogicaAplication.Interface;
using Obligatorio.LogicaNegocio.Configuracion;
using Obligatorio.LogicaNegocio.Entidades;
using Obligatorio.LogicaNegocio.Interface.Repositorio;
using Obligatorio.LogicaNegocio.ValueObjects;
using Programacion3_Obligatorio.Models;
using Programacion3_Obligatorio.Servicios;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Programacion3_Obligatorio.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IBuscarUsuarios _buscarUsuarios;
        private readonly IUsuarioHttpClient _usuarioHttpClient;

        public LoginController(IUsuarioRepositorio usuarioRepositorio, IBuscarUsuarios buscarUsuarios, IUsuarioHttpClient usuarioHttpClient)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _buscarUsuarios = buscarUsuarios;
            _usuarioHttpClient = usuarioHttpClient;
        }




        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginUsuarioViewModel modelo)
        {

            //var ContrasenaEncriptada = Encriptacion.EncriptarContrasena(modelo.Password);
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            var token = _usuarioHttpClient.Login(modelo.Email, modelo.Password);
            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError(string.Empty, "Las credenciales no son correctas.");
                return View(modelo);
            }

            var tokenS = new JwtSecurityTokenHandler().ReadToken(token) as JwtSecurityToken;
            var rol = tokenS?.Claims.First(claim => claim.Type == ClaimTypes.Role).Value;

            if (string.IsNullOrEmpty(rol))
            {
                ModelState.AddModelError(string.Empty, "No se pudo obtener el rol del usuario, intente nuevamente");
                return View(modelo);
            }


            HttpContext.Session.SetString("Rol", rol);
            HttpContext.Session.SetString("email", modelo.Email);
            HttpContext.Session.SetString("AccessToken", token);

            return RedirectToAction("AdminIndex","Admin");
        }
    }

    //[HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public IActionResult ValidarLogin(Usuario u, Email email,string contrasena) 
    //    {

    //       var ContrasenaEncriptada =  Encriptacion.EncriptarContrasena(contrasena);
    //        try
    //        {
    //            if (u.Email!=null && u.Email.email.Length>0 && u.Contrasena != null && u.Contrasena.Length > 5)
    //            {
    //                Usuario usuario = _buscarUsuarios.Ejecutar(email);
                    
    //                if (usuario != null && Encriptacion.VerificarContrasena(usuario.Contrasena, ContrasenaEncriptada))
    //                {
    //                    HttpContext.Session.SetString("loginUsuario", usuario.Email.email);
    //                    HttpContext.Session.SetString("Rol", usuario.Rol);
    //                    if (usuario.Rol.Trim().ToUpper().Equals("ADMIN") )
    //                    {
    //                        return RedirectToAction("AdminIndex", "Admin");
    //                    }
    //                    else if (usuario.Rol.Trim().ToUpper().Equals("USUARIO"))
    //                    {
    //                        return RedirectToAction("UsuarioIndex","Usuario");
    //                    }
    //                    else
    //                    {
    //                        ViewBag.Mensaje = "Datos incorrectos";
    //                    }
    //                }

    //            }else
    //            {
    //                ViewBag.Mensaje = "Datos incorrectos";
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ViewBag.Error = ex.Message;
    //            return RedirectToAction("Login");
    //        }
    //        return RedirectToAction("Login");
    //    }
    }

