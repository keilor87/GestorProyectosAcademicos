using GestorProyectoAcademico.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading;

namespace GestorProyectoAcademico.Models
{
    public class Proyecto
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        // RELACIONES

        // 1. El Creador (Profesor)
        public int CreadorId { get; set; }
        [ForeignKey("CreadorId")]
        public Usuario Creador { get; set; }

        // 2. Las tareas del proyecto
        public ICollection<Tarea> Tareas { get; set; }

        // 3. Los estudiantes participantes
        public ICollection<UsuarioProyecto> Participantes { get; set; }
    }
}
