using System;

namespace SistemaEvaluacionINEA.Models
{
    public class Alumno
    {
        public int IdAlumno { get; set; }
        public string NombreCompleto { get; set; }
        public string CURP { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int IdNivel { get; set; }
        public string NombreNivel { get; set; }
    }
}
