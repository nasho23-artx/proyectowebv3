using System;
using System.Collections.Generic;

namespace SistemaEvaluacionINEA.Models
{
    public class RespuestaPayload
    {
        public int IdExamen { get; set; }
        public int IdAlumno { get; set; }
        public List<RespuestaAlumno> Respuestas { get; set; }
    }

    public class RespuestaAlumno
    {
        public int IdPregunta { get; set; }
        public int IdOpcion { get; set; }
    }

    public class CalificacionInfo
    {
        public int IdCalificacion { get; set; }
        public decimal Calificacion { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public int IdAlumno { get; set; }
        public int IdExamen { get; set; }
        public string RespuestasDetalle { get; set; }
    }
}
