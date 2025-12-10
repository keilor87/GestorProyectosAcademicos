using Microsoft.AspNetCore.Mvc;
using GestorProyectoAcademico.Data;
using GestorProyectoAcademico.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace GestorProyectoAcademico.Controllers
{
    public class AccesoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccesoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. VISTA DE LOGIN (GET)
        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // 2. PROCESAR LOGIN (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string correo, string contrasena)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Contrasena == contrasena);

            if (usuario != null)
            {
                // Crear los datos de la sesión (Claims)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Role, usuario.Rol.ToString())
                };

                
                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");

                // Iniciar sesión (Crear la Cookie)
                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Correo o contraseña incorrectos";
                return View();
            }
        }

        // 3. VISTA DE REGISTRO (GET)
        public IActionResult Registrarse()
        {
            return View();
        }

        // 4. PROCESAR REGISTRO (POST)
        [HttpPost]
        public async Task<IActionResult> Registrarse(Usuario usuario)
        {
            // Validar si el correo ya existe
            bool existeUsuario = await _context.Usuarios.AnyAsync(u => u.Correo == usuario.Correo);

            if (existeUsuario)
            {
                ViewBag.Error = "El correo ya está registrado";
                return View();
            }

            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }

            return View(usuario);
        }

        // 5. CERRAR SESIÓN (Salir)
        public async Task<IActionResult> Salir()
        {
            
            await HttpContext.SignOutAsync("CookieAuth");

            return RedirectToAction("Login", "Acceso");
        }
    }
}