using System;
using System.Collections.Generic;
using Npgsql;
using SistemaEvaluacionINEA.Models;

namespace SistemaEvaluacionINEA.Repositories
{
    public class AlumnoRepository
    {
        public Alumno ObtenerPorCurp(string curp)
        {
            Alumno alumno = null;
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT IdAlumno, NombreCompleto, CURP, FechaRegistro, IdNivel FROM Alumnos WHERE CURP = @curp LIMIT 1;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@curp", curp);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            alumno = new Alumno
                            {
                                IdAlumno = reader.GetInt32(0),
                                NombreCompleto = reader.GetString(1),
                                CURP = reader.GetString(2),
                                FechaRegistro = reader.GetDateTime(3),
                                IdNivel = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                            };
                        }
                    }
                }
            }
            return alumno;
        }

        public List<Alumno> ObtenerTodos()
        {
            var lista = new List<Alumno>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT a.IdAlumno, a.NombreCompleto, a.CURP, a.FechaRegistro, a.IdNivel, n.NombreNivel 
                    FROM Alumnos a 
                    LEFT JOIN NivelesEducativos n ON a.IdNivel = n.IdNivel 
                    ORDER BY a.IdAlumno DESC;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Alumno
                            {
                                IdAlumno = reader.GetInt32(0),
                                NombreCompleto = reader.GetString(1),
                                CURP = reader.GetString(2),
                                FechaRegistro = reader.GetDateTime(3),
                                IdNivel = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                                NombreNivel = reader.IsDBNull(5) ? "Sin Nivel" : reader.GetString(5)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Alumno alumno)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Alumnos (NombreCompleto, CURP, IdNivel) VALUES (@nombre, @curp, @idnivel);";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", alumno.NombreCompleto);
                    cmd.Parameters.AddWithValue("@curp", alumno.CURP);
                    if (alumno.IdNivel > 0)
                        cmd.Parameters.AddWithValue("@idnivel", alumno.IdNivel);
                    else
                        cmd.Parameters.AddWithValue("@idnivel", DBNull.Value);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        public bool Actualizar(Alumno alumno)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Alumnos SET NombreCompleto = @nombre, CURP = @curp, IdNivel = @idnivel WHERE IdAlumno = @idalumno;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", alumno.NombreCompleto);
                    cmd.Parameters.AddWithValue("@curp", alumno.CURP);
                    if (alumno.IdNivel > 0)
                        cmd.Parameters.AddWithValue("@idnivel", alumno.IdNivel);
                    else
                        cmd.Parameters.AddWithValue("@idnivel", DBNull.Value);
                    cmd.Parameters.AddWithValue("@idalumno", alumno.IdAlumno);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        public bool Eliminar(int idAlumno)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Alumnos WHERE IdAlumno = @idalumno;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idalumno", idAlumno);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
    }
}
