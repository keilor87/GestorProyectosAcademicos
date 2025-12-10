namespace GestorProyectoAcademico.ViewModels
{
    // 1. Para el reporte de PROYECTOS del Profesor
    public class ReporteProyectoVM
    {
        public string NombreProyecto { get; set; }
        public int TotalTareas { get; set; }
        public int TareasCompletadas { get; set; }
        public double PorcentajeAvance => TotalTareas == 0 ? 0 : (double)TareasCompletadas / TotalTareas * 100;
    }

    // 2. Para el reporte de ESTUDIANTES del Profesor
    public class ReporteEstudiantesVM
    {
        public string NombreProyecto { get; set; }
        public List<DetalleEstudianteVM> Estudiantes { get; set; } = new List<DetalleEstudianteVM>();
    }

    public class DetalleEstudianteVM
    {
        public string NombreEstudiante { get; set; }
        public int TareasAsignadas { get; set; }
        public int TareasCompletadas { get; set; }
    }

    // 3. Para el reporte PERSONAL del Estudiante
    public class ReportePersonalVM
    {
        public string NombreProyecto { get; set; }
        public int MisTareasTotales { get; set; }
        public int MisTareasCompletadas { get; set; }
        public double MiAvance => MisTareasTotales == 0 ? 0 : (double)MisTareasCompletadas / MisTareasTotales * 100;
        public List<string> ListaTareasPendientes { get; set; } = new List<string>();
    }
}
