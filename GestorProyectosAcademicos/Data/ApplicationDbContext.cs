using Microsoft.EntityFrameworkCore;
using GestorProyectoAcademico.Models;

namespace GestorProyectoAcademico.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<UsuarioProyecto> UsuarioProyectos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- CONFIGURACIÓN DE LA TABLA INTERMEDIA (CORREGIDA) ---

            // 1. Relación: Un Usuario tiene muchos ProyectosParticipados
            modelBuilder.Entity<UsuarioProyecto>()
                .HasOne(up => up.Usuario)
                .WithMany(u => u.ProyectosParticipados) // <--- ¡AQUÍ ESTABA LA CLAVE!
                .HasForeignKey(up => up.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Relación: Un Proyecto tiene muchos Participantes
            modelBuilder.Entity<UsuarioProyecto>()
                .HasOne(up => up.Proyecto)
                .WithMany(p => p.Participantes) // <--- ¡AQUÍ ESTABA LA OTRA CLAVE!
                .HasForeignKey(up => up.ProyectoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}