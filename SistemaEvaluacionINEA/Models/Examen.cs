using System;

namespace SistemaEvaluacionINEA.Models
{
    public class Examen
    {
        public int IdExamen { get; set; }
        public string Titulo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Activo { get; set; }
        public int IdMateria { get; set; }
        public string NombreMateria { get; set; }
    }
}
