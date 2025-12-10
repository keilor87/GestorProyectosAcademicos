using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
using System.Security.Claims; 

namespace GestorProyectoAcademico.Controllers
{
    // [Authorize] obliga a que solo entren usuarios logueados
    [Authorize]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            ViewBag.Nombre = User.FindFirst(ClaimTypes.Name)?.Value;
            ViewBag.Rol = User.FindFirst(ClaimTypes.Role)?.Value;

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}