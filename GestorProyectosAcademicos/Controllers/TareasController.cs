using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Data;
using GestorProyectoAcademico.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestorProyectoAcademico.Controllers
{
    [Authorize] // Requiere login para entrar a cualquier parte
    public class TareasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TareasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------
        // 1. LISTAR TAREAS (INDEX)
        // ---------------------------------------------------------
        public async Task<IActionResult> Index(int proyectoId)
        {
            ViewBag.ProyectoId = proyectoId;

            // Obtenemos el ID del usuario logueado
            string userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.Parse(userIdString);

            // Consulta base: Traer tareas del proyecto
            var tareas = _context.Tareas
                .Include(t => t.UsuarioAsignado)
                .Where(t => t.ProyectoId == proyectoId);

            // Filtro de Visibilidad
            if (User.IsInRole("Estudiante"))
            {
                // El estudiante solo ve las tareas asignadas a él
                tareas = tareas.Where(t => t.UsuarioAsignadoId == userId);
            }
            // El profesor ve todas (no aplicamos filtro extra)

            return View(await tareas.ToListAsync());
        }

        // ---------------------------------------------------------
        // 2. CREAR TAREA (GET) - Accesible para Profesor y Estudiante
        // ---------------------------------------------------------
        public IActionResult Create(int proyectoId)
        {
            ViewBag.ProyectoId = proyectoId;

            // Cargamos la lista de usuarios para asignar (Profesor o Estudiantes)
            // Filtramos para mostrar nombres y correos
            ViewBag.UsuarioAsignadoId = new SelectList(_context.Usuarios, "Id", "Nombre");

            return View();
        }

        // ---------------------------------------------------------
        // 3. CREAR TAREA (POST)
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tarea tarea)
        {
            if (ModelState.IsValid)
            {
                
                if (User.IsInRole("Estudiante") && tarea.UsuarioAsignadoId == null)
                {
                    tarea.UsuarioAsignadoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                }

                _context.Add(tarea);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { proyectoId = tarea.ProyectoId });
            }

            // Si falla, recargamos la vista
            ViewBag.ProyectoId = tarea.ProyectoId;
            ViewBag.UsuarioAsignadoId = new SelectList(_context.Usuarios, "Id", "Nombre", tarea.UsuarioAsignadoId);
            return View(tarea);
        }

        // ---------------------------------------------------------
        // 4. EDITAR TAREA (GET) - SOLO PROFESOR
        // ---------------------------------------------------------
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null) return NotFound();

            ViewBag.UsuarioAsignadoId = new SelectList(_context.Usuarios, "Id", "Nombre", tarea.UsuarioAsignadoId);
            return View(tarea);
        }

        // ---------------------------------------------------------
        // 5. EDITAR TAREA (POST) - SOLO PROFESOR
        // ---------------------------------------------------------
        [HttpPost]
        [Authorize(Roles = "Profesor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tarea tarea)
        {
            if (id != tarea.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tarea);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tareas.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index), new { proyectoId = tarea.ProyectoId });
            }
            ViewBag.UsuarioAsignadoId = new SelectList(_context.Usuarios, "Id", "Nombre", tarea.UsuarioAsignadoId);
            return View(tarea);
        }

        // ---------------------------------------------------------
        // 6. ELIMINAR TAREA (GET) - SOLO PROFESOR
        // ---------------------------------------------------------
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tarea = await _context.Tareas
                .Include(t => t.UsuarioAsignado)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tarea == null) return NotFound();

            return View(tarea);
        }

        // ---------------------------------------------------------
        // 7. ELIMINAR TAREA (POST) - SOLO PROFESOR
        // ---------------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Profesor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea != null)
            {
                int proyectoId = tarea.ProyectoId; // Guardamos ID para volver
                _context.Tareas.Remove(tarea);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { proyectoId = proyectoId });
            }
            return NotFound();
        }

        // ---------------------------------------------------------
        // 8. CAMBIAR ESTADO (GET) - PARA ESTUDIANTES
        // ---------------------------------------------------------
        public async Task<IActionResult> CambiarEstado(int? id)
        {
            if (id == null) return NotFound();

            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null) return NotFound();

            // Seguridad extra: Validar que la tarea sea del usuario logueado (si es estudiante)
            if (User.IsInRole("Estudiante"))
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (tarea.UsuarioAsignadoId != userId)
                {
                    return Forbid(); // No puede editar tareas de otros
                }
            }

            return View(tarea);
        }

        // ---------------------------------------------------------
        // 9. CAMBIAR ESTADO (POST) - PARA ESTUDIANTES
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, EstadoTarea estado)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null) return NotFound();

            // Solo actualizamos el estado
            tarea.Estado = estado;

            _context.Update(tarea);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { proyectoId = tarea.ProyectoId });
        }
    }
}