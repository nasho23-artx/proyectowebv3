using System;
using Npgsql;

namespace SistemaEvaluacionINEA.Repositories
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; set; }

        public static string GetConnectionString()
        {
            return ConnectionString;
        }

        public static NpgsqlConnection GetConnection()
        {
            if (string.IsNullOrEmpty(ConnectionString))
            {
                throw new Exception("La cadena de conexión 'SupabaseConnection' no está configurada.");
            }
            return new NpgsqlConnection(ConnectionString);
        }
    }
}
