using System.Collections.Generic;

namespace SistemaEvaluacionINEA.Models
{
    public class Pregunta
    {
        public int IdPregunta { get; set; }
        public string TextoPregunta { get; set; }
        public int Puntaje { get; set; }
        public int IdExamen { get; set; }
        public List<OpcionRespuesta> Opciones { get; set; }

        public Pregunta()
        {
            Opciones = new List<OpcionRespuesta>();
        }
    }

    public class OpcionRespuesta
    {
        public int IdOpcion { get; set; }
        public string TextoOpcion { get; set; }
        public bool EsCorrecta { get; set; }
        public int IdPregunta { get; set; }
    }
}
