using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Data;
using GestorProyectoAcademico.Models;
using GestorProyectoAcademico.ViewModels; 
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GestorProyectoAcademico.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------
        // REPORTE 1: AVANCE DE PROYECTOS (Solo Profesor)
        // ---------------------------------------------------------
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> ReporteProyectos()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var datos = await _context.Proyectos
                .Where(p => p.CreadorId == userId)
                .Include(p => p.Tareas)
                .Select(p => new ReporteProyectoVM
                {
                    NombreProyecto = p.Nombre,
                    TotalTareas = p.Tareas.Count,
                    TareasCompletadas = p.Tareas.Count(t => t.Estado == EstadoTarea.Completada)
                })
                .ToListAsync();

            return View(datos);
        }

        // ---------------------------------------------------------
        // REPORTE 2: RENDIMIENTO DE ESTUDIANTES (Solo Profesor)
        // ---------------------------------------------------------
        [Authorize(Roles = "Profesor")]
        public async Task<IActionResult> ReporteEstudiantes()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            
            var proyectos = await _context.Proyectos
                .Where(p => p.CreadorId == userId)
                .Include(p => p.Tareas).ThenInclude(t => t.UsuarioAsignado)
                .Include(p => p.Participantes).ThenInclude(up => up.Usuario)
                .ToListAsync();

            var reporte = new List<ReporteEstudiantesVM>();

            foreach (var proy in proyectos)
            {
                var fila = new ReporteEstudiantesVM
                {
                    NombreProyecto = proy.Nombre
                };

                
                foreach (var participacion in proy.Participantes)
                {
                    var estudiante = participacion.Usuario;
                    
                    var total = proy.Tareas.Count(t => t.UsuarioAsignadoId == estudiante.Id);
                    var completas = proy.Tareas.Count(t => t.UsuarioAsignadoId == estudiante.Id && t.Estado == EstadoTarea.Completada);

                    fila.Estudiantes.Add(new DetalleEstudianteVM
                    {
                        NombreEstudiante = estudiante.Nombre,
                        TareasAsignadas = total,
                        TareasCompletadas = completas
                    });
                }
                reporte.Add(fila);
            }

            return View(reporte);
        }

        // ---------------------------------------------------------
        // REPORTE 3: MI AVANCE PERSONAL (Solo Estudiante)
        // ---------------------------------------------------------
        [Authorize(Roles = "Estudiante")]
        public async Task<IActionResult> MiReporte()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Buscamos proyectos donde participa el estudiante
            var misProyectos = await _context.UsuarioProyectos
                .Where(up => up.UsuarioId == userId)
                .Include(up => up.Proyecto).ThenInclude(p => p.Tareas)
                .Select(up => up.Proyecto)
                .ToListAsync();

            var reporte = new List<ReportePersonalVM>();

            foreach (var proy in misProyectos)
            {
                // Filtramos solo las tareas ASIGNADAS A MÍ en ese proyecto
                var misTareas = proy.Tareas.Where(t => t.UsuarioAsignadoId == userId).ToList();

                reporte.Add(new ReportePersonalVM
                {
                    NombreProyecto = proy.Nombre,
                    MisTareasTotales = misTareas.Count,
                    MisTareasCompletadas = misTareas.Count(t => t.Estado == EstadoTarea.Completada),
                    ListaTareasPendientes = misTareas
                                            .Where(t => t.Estado != EstadoTarea.Completada)
                                            .Select(t => t.Titulo)
                                            .ToList()
                });
            }

            return View(reporte);
        }
    }
}