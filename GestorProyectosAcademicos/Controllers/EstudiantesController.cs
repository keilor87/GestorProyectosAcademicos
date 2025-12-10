using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Data;
using GestorProyectoAcademico.Models;
using Microsoft.AspNetCore.Authorization;

namespace GestorProyectoAcademico.Controllers
{
    [Authorize(Roles = "Profesor")] // Solo profesores pueden gestionar asignaciones
    public class EstudiantesController : Controller 
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------
        // 1. LISTAR PARTICIPANTES (Index)
        // ---------------------------------------------------------
        public async Task<IActionResult> Index(int proyectoId)
        {
            var proyecto = await _context.Proyectos.FindAsync(proyectoId);
            if (proyecto == null) return NotFound();

            ViewBag.ProyectoId = proyectoId;
            ViewBag.NombreProyecto = proyecto.Nombre;

            // Busca los registros de asignación en la tabla intermedia
            var participantes = await _context.UsuarioProyectos
                .Include(up => up.Usuario) // Trae los datos del Estudiante
                .Where(up => up.ProyectoId == proyectoId)
                .ToListAsync();

            return View(participantes);
        }

        // ---------------------------------------------------------
        // 2. ASIGNAR ESTUDIANTE (GET - Mostrar Formulario)
        // ---------------------------------------------------------
        public async Task<IActionResult> Asignar(int proyectoId)
        {
            var proyecto = await _context.Proyectos.FindAsync(proyectoId);
            if (proyecto == null) return NotFound();

            ViewBag.ProyectoId = proyectoId;
            ViewBag.NombreProyecto = proyecto.Nombre;

            // Obtener IDs de estudiantes YA asignados
            var asignadosIds = await _context.UsuarioProyectos
                .Where(up => up.ProyectoId == proyectoId)
                .Select(up => up.UsuarioId)
                .ToListAsync();

            // Buscar estudiantes que NO están en el proyecto todavía
            var estudiantesDisponibles = await _context.Usuarios
                .Where(u => u.Rol == Rol.Estudiante && !asignadosIds.Contains(u.Id))
                .Select(u => new {
                    Id = u.Id,
                    NombreCompleto = u.Nombre + " (" + u.Correo + ")"
                })
                .ToListAsync();

            if (!estudiantesDisponibles.Any())
            {
                ViewBag.Mensaje = "No hay más estudiantes disponibles para asignar.";
            }

            // Usamos "Id" como el valor (int) y "NombreCompleto" como el texto en la lista
            ViewBag.Estudiantes = new SelectList(estudiantesDisponibles, "Id", "NombreCompleto");

            return View();
        }

        // ---------------------------------------------------------
        // 3. ASIGNAR ESTUDIANTE (POST - Guardar)
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Asignar(int proyectoId, int usuarioId)
        {
            if (usuarioId == 0)
            {
                ModelState.AddModelError("", "Debe seleccionar un estudiante.");
                return RedirectToAction(nameof(Asignar), new { proyectoId = proyectoId });
            }

            bool existe = await _context.UsuarioProyectos
                .AnyAsync(up => up.ProyectoId == proyectoId && up.UsuarioId == usuarioId);

            if (!existe)
            {
                var nuevaAsignacion = new UsuarioProyecto
                {
                    ProyectoId = proyectoId,
                    UsuarioId = usuarioId,
                    FechaAsignacion = DateTime.Now
                };

                _context.UsuarioProyectos.Add(nuevaAsignacion);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { proyectoId = proyectoId });
        }

        // ---------------------------------------------------------
        // 4. ELIMINAR PARTICIPANTE (POST)
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var asignacion = await _context.UsuarioProyectos.FindAsync(id);
            if (asignacion != null)
            {
                int proyectoId = asignacion.ProyectoId;
                _context.UsuarioProyectos.Remove(asignacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { proyectoId = proyectoId });
            }
            return NotFound();
        }
    }
}
