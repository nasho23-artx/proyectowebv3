using System;
using System.IO;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;
using SistemaEvaluacionINEA.Models;
using SistemaEvaluacionINEA.Repositories;
using Npgsql;
using System.Collections.Generic;

namespace SistemaEvaluacionINEA.api
{
    public class Preguntas : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            string action = context.Request.QueryString["action"];

            if (action == "get")
            {
                int idExamen;
                if (int.TryParse(context.Request.QueryString["idExamen"], out idExamen))
                {
                    var repo = new ExamenRepository();
                    var preguntas = repo.ObtenerPreguntasDeExamen(idExamen);
                    context.Response.Write(JsonConvert.SerializeObject(preguntas));
                }
            }
            else if (action == "post" && context.Request.HttpMethod == "POST")
            {
                try
                {
                    string json;
                    using (var reader = new StreamReader(context.Request.InputStream))
                    {
                        json = reader.ReadToEnd();
                    }

                    var payload = JsonConvert.DeserializeObject<RespuestaPayload>(json);
                    
                    // Lógica para calificar (Simplificada para demostración: 1 acierto = 1 punto, luego a base 10)
                    int aciertos = 0;
                    var repo = new ExamenRepository();
                    var preguntas = repo.ObtenerPreguntasDeExamen(payload.IdExamen);
                    
                    foreach (var resp in payload.Respuestas)
                    {
                        var preg = preguntas.Find(p => p.IdPregunta == resp.IdPregunta);
                        if (preg != null)
                        {
                            var opcionCorrecta = preg.Opciones.Find(o => o.EsCorrecta);
                            if (opcionCorrecta != null && opcionCorrecta.IdOpcion == resp.IdOpcion)
                            {
                                aciertos += preg.Puntaje;
                            }
                        }
                    }

                    // Calcular calificación base 10
                    decimal calificacionFinal = 0;
                    if (preguntas.Count > 0)
                    {
                        calificacionFinal = ((decimal)aciertos / preguntas.Count) * 10;
                    }

                    bool guardado = repo.RegistrarCalificacion(payload.IdAlumno, payload.IdExamen, calificacionFinal, json);

                    if (guardado)
                    {
                        // Para la demo, necesitamos obtener el IdCalificacion insertado, 
                        // pero devolveremos un id dummy para la redirección.
                        // En un escenario real se retornaría el RETURNING IdCalificacion del INSERT.
                        int dummyId = GetLastCalificacionId(payload.IdAlumno);
                        
                        var result = new { success = true, idCalificacion = dummyId };
                        context.Response.Write(JsonConvert.SerializeObject(result));
                    }
                    else
                    {
                        context.Response.Write("{\"success\": false, \"message\": \"Error al guardar en DB.\"}");
                    }
                }
                catch (Exception ex)
                {
                    context.Response.StatusCode = 500;
                    context.Response.Write($"{{\"success\": false, \"message\": \"{ex.Message}\"}}");
                }
            }
        }

        private int GetLastCalificacionId(int idAlumno)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT IdCalificacion FROM Calificaciones WHERE IdAlumno = @id ORDER BY IdCalificacion DESC LIMIT 1;", conn))
                {
                    cmd.Parameters.AddWithValue("@id", idAlumno);
                    var res = cmd.ExecuteScalar();
                    if (res != null) return Convert.ToInt32(res);
                }
            }
            return 0;
        }

        public bool IsReusable => false;
    }
}
