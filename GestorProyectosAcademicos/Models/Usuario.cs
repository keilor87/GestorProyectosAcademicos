using GestorProyectoAcademico.Models;
using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace GestorProyectoAcademico.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Contrasena { get; set; }

        public Rol Rol { get; set; }

        // RELACIONES
        // Proyectos que el profesor ha creado
        public ICollection<Proyecto> ProyectosCreados { get; set; }

        // Tareas que tiene asignadas este usuario
        public ICollection<Tarea> TareasAsignadas { get; set; }

        // Proyectos en los que participa (muchos a muchos)
        public ICollection<UsuarioProyecto> ProyectosParticipados { get; set; }
    }
}
