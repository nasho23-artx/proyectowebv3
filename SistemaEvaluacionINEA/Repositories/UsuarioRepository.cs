using System;
using Npgsql;
using SistemaEvaluacionINEA.Models;

namespace SistemaEvaluacionINEA.Repositories
{
    public class UsuarioRepository
    {
        public Usuario Autenticar(string username, string passwordHash)
        {
            Usuario usuario = null;
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT IdUsuario, NombreUsuario, Rol FROM Usuarios WHERE NombreUsuario = @user AND PasswordHash = @pass LIMIT 1;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", passwordHash);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = reader.GetInt32(0),
                                NombreUsuario = reader.GetString(1),
                                Rol = reader.GetString(2)
                            };
                        }
                    }
                }
            }
            return usuario;
        }
    }
}
