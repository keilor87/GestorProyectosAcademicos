using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Data;
using GestorProyectoAcademico.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestorProyectoAcademico.Controllers
{
    [Authorize]
    public class ProyectosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProyectosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LISTAR PROYECTOS (INDEX)
        public async Task<IActionResult> Index()
        {
            string usuarioIdTexto = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            int usuarioIdNumero = int.Parse(usuarioIdTexto);

            string rol = User.FindFirst(ClaimTypes.Role)?.Value ?? "Estudiante";

            if (rol == "Profesor")
            {
                // El profesor ve los proyectos que creó
                var misProyectos = await _context.Proyectos
                                             .Where(p => p.CreadorId == usuarioIdNumero)
                                             .Include(p => p.Tareas)
                                             .ToListAsync();
                return View(misProyectos);
            }
            else
            {
                // El estudiante ve proyectos donde participa
                var proyectosAsignados = await _context.UsuarioProyectos
                                             .Where(up => up.UsuarioId == usuarioIdNumero)
                                             .Include(up => up.Proyecto)
                                             .ThenInclude(p => p.Tareas)
                                             .Select(up => up.Proyecto)
                                             .ToListAsync();
                return View(proyectosAsignados);
            }
        }

        // 2. CREAR (GET) - SOLO PROFESOR
        [Authorize(Roles = "Profesor")]
        public IActionResult Create()
        {
            return View();
        }

        // 3. CREAR (POST) - SOLO PROFESOR
        [HttpPost]
        [Authorize(Roles = "Profesor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proyecto proyecto)
        {
            ModelState.Remove("Creador");
            ModelState.Remove("Tareas");
            ModelState.Remove("Participantes");

            proyecto.CreadorId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            if (proyecto.FechaFin < proyecto.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin no puede ser antes que la de inicio.");
            }

            if (ModelState.IsValid)
            {
                _context.Proyectos.Add(proyecto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(proyecto);
        }

        // 4. EDITAR (GET) - SOLO PROFESOR
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto == null) return NotFound();

            return View(proyecto);
        }

        // 5. EDITAR (POST) - SOLO PROFESOR
        [HttpPost]
        [Authorize(Roles = "Profesor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proyecto proyecto)
        {
            if (id != proyecto.Id) return NotFound();

            ModelState.Remove("Creador");
            ModelState.Remove("Tareas");
            ModelState.Remove("Participantes");

            if (ModelState.IsValid)
            {
                try
                {
                    
                    var creadorIdOriginal = await _context.Proyectos
                        .Where(p => p.Id == id)
                        .Select(p => p.CreadorId)
                        .FirstOrDefaultAsync();

                    proyecto.CreadorId = creadorIdOriginal;

                    _context.Update(proyecto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Proyectos.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(proyecto);
        }

        
        
        

        
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var proyecto = await _context.Proyectos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (proyecto == null) return NotFound();

            return View(proyecto);
        }

        
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Profesor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto != null)
            {
                _context.Proyectos.Remove(proyecto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}