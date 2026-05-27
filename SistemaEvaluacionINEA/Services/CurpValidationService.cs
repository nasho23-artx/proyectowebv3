using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace SistemaEvaluacionINEA.Services
{
    public class CurpValidationService
    {
        public async Task<bool> ValidarCurpExternaAsync(string curp)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Mock endpoint para simular validación externa
                    string url = "https://jsonplaceholder.typicode.com/posts/1";
                    HttpResponseMessage response = await client.GetAsync(url);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        // Simulamos que la CURP es válida si la API responde 200 OK
                        return true;
                    }
                    else
                    {
                        // Registrar en log interno y fallar de manera segura
                        System.Diagnostics.Debug.WriteLine($"Error al validar CURP en API externa: {response.StatusCode}");
                        return false; // Retornamos falso, la UI puede manejar el fallo no bloqueante
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallo de red u otro error
                System.Diagnostics.Debug.WriteLine($"Excepción al validar CURP: {ex.Message}");
                return false;
            }
        }
    }
}
