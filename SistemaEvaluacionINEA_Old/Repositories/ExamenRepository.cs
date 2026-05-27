using System;
using System.Collections.Generic;
using Npgsql;
using SistemaEvaluacionINEA.Models;

namespace SistemaEvaluacionINEA.Repositories
{
    public class ExamenRepository
    {
        public List<Examen> ObtenerExamenesAsignadosPendientes(int idAlumno)
        {
            var lista = new List<Examen>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT e.IdExamen, e.Titulo, e.FechaCreacion, e.Activo, m.IdMateria, m.NombreMateria
                    FROM ExamenesAsignados ea
                    INNER JOIN Examenes e ON ea.IdExamen = e.IdExamen
                    INNER JOIN Materias m ON e.IdMateria = m.IdMateria
                    WHERE ea.IdAlumno = @idAlumno AND ea.Realizado = FALSE AND e.Activo = TRUE;";
                
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idAlumno", idAlumno);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Examen
                            {
                                IdExamen = reader.GetInt32(0),
                                Titulo = reader.GetString(1),
                                FechaCreacion = reader.GetDateTime(2),
                                Activo = reader.GetBoolean(3),
                                IdMateria = reader.GetInt32(4),
                                NombreMateria = reader.GetString(5)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public List<Pregunta> ObtenerPreguntasDeExamen(int idExamen)
        {
            var preguntasDict = new Dictionary<int, Pregunta>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Join para traer preguntas y opciones en una sola consulta
                string query = @"
                    SELECT p.IdPregunta, p.TextoPregunta, p.Puntaje, o.IdOpcion, o.TextoOpcion, o.EsCorrecta
                    FROM Preguntas p
                    LEFT JOIN OpcionesRespuestas o ON p.IdPregunta = o.IdPregunta
                    WHERE p.IdExamen = @idExamen
                    ORDER BY p.IdPregunta, o.IdOpcion;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idExamen", idExamen);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idPregunta = reader.GetInt32(0);
                            if (!preguntasDict.ContainsKey(idPregunta))
                            {
                                preguntasDict[idPregunta] = new Pregunta
                                {
                                    IdPregunta = idPregunta,
                                    TextoPregunta = reader.GetString(1),
                                    Puntaje = reader.GetInt32(2),
                                    IdExamen = idExamen
                                };
                            }

                            if (!reader.IsDBNull(3))
                            {
                                preguntasDict[idPregunta].Opciones.Add(new OpcionRespuesta
                                {
                                    IdOpcion = reader.GetInt32(3),
                                    TextoOpcion = reader.GetString(4),
                                    EsCorrecta = reader.GetBoolean(5),
                                    IdPregunta = idPregunta
                                });
                            }
                        }
                    }
                }
            }
            return new List<Pregunta>(preguntasDict.Values);
        }

        public bool RegistrarCalificacion(int idAlumno, int idExamen, decimal calificacion, string respuestasJson)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Insertar calificación
                        string queryInsert = "INSERT INTO Calificaciones (Calificacion, IdAlumno, IdExamen, RespuestasDetalle) VALUES (@calif, @idAlumno, @idExamen, @json);";
                        using (var cmd = new NpgsqlCommand(queryInsert, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@calif", calificacion);
                            cmd.Parameters.AddWithValue("@idAlumno", idAlumno);
                            cmd.Parameters.AddWithValue("@idExamen", idExamen);
                            cmd.Parameters.AddWithValue("@json", respuestasJson ?? (object)DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        // Marcar asignación como realizada
                        string queryUpdate = "UPDATE ExamenesAsignados SET Realizado = TRUE WHERE IdAlumno = @idAlumno AND IdExamen = @idExamen;";
                        using (var cmd2 = new NpgsqlCommand(queryUpdate, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@idAlumno", idAlumno);
                            cmd2.Parameters.AddWithValue("@idExamen", idExamen);
                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
