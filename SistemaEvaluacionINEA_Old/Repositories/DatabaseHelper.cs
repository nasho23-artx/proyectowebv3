using System;
using System.Configuration;
using Npgsql;

namespace SistemaEvaluacionINEA.Repositories
{
    public static class DatabaseHelper
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["SupabaseConnection"]?.ConnectionString;
        }

        public static NpgsqlConnection GetConnection()
        {
            string connectionString = GetConnectionString();
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception("La cadena de conexión 'SupabaseConnection' no está configurada.");
            }
            return new NpgsqlConnection(connectionString);
        }
    }
}
