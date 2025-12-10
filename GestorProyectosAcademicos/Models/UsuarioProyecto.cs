using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestorProyectoAcademico.Models
{
    public class UsuarioProyecto
    {
        [Key]
        public int Id { get; set; }

        // PROPIEDADES LIMPIAS (Sin atributos [ForeignKey])
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int ProyectoId { get; set; }
        public Proyecto? Proyecto { get; set; }

        public DateTime FechaAsignacion { get; set; } = DateTime.Now;
    }
}