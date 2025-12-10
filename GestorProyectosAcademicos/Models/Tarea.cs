using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestorProyectoAcademico.Models
{


    public class Tarea
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        public string? Descripcion { get; set; }

        // AQUÍ ESTÁ LA CLAVE: Nos aseguramos que se llame FechaVencimiento
        [DataType(DataType.Date)]
        public DateTime FechaVencimiento { get; set; }

        public EstadoTarea Estado { get; set; }

        // Relación con Proyecto
        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }

        // Relación con Usuario (Responsable)
        public int? UsuarioAsignadoId { get; set; } // Puede ser nulo si no se ha asignado
        [ForeignKey("UsuarioAsignadoId")]
        public Usuario? UsuarioAsignado { get; set; }
    }
}