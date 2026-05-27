using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaEvaluacionINEA.Models;
using SistemaEvaluacionINEA.Repositories;
using SistemaEvaluacionINEA.Services;

namespace SistemaEvaluacionINEA.Pages
{
    [Authorize(Roles = "Admin")]
    public class AlumnosModel : PageModel
    {
        private readonly AlumnoRepository _alumnoRepository;
        private readonly CurpValidationService _curpValidationService;

        public AlumnosModel()
        {
            _alumnoRepository = new AlumnoRepository();
            _curpValidationService = new CurpValidationService();
        }

        public List<Alumno> ListaAlumnos { get; set; } = new List<Alumno>();

        [BindProperty]
        public int IdAlumno { get; set; }

        [BindProperty]
        public string NombreCompleto { get; set; }

        [BindProperty]
        public string CURP { get; set; }

        [BindProperty]
        public int IdNivel { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
            ListaAlumnos = _alumnoRepository.ObtenerTodos();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ListaAlumnos = _alumnoRepository.ObtenerTodos(); // Cargar siempre la lista para renderizado

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                bool curpValida = await _curpValidationService.ValidarCurpAsync(CURP);
                if (!curpValida)
                {
                    ErrorMessage = "La CURP proporcionada no es válida en el sistema externo simulado.";
                    return Page();
                }

                Alumno alumno = new Alumno
                {
                    IdAlumno = IdAlumno,
                    NombreCompleto = NombreCompleto,
                    CURP = CURP,
                    IdNivel = IdNivel,
                    FechaRegistro = DateTime.Now
                };

                bool success;
                if (IdAlumno == 0)
                {
                    success = _alumnoRepository.Insertar(alumno);
                }
                else
                {
                    success = _alumnoRepository.Actualizar(alumno);
                }

                if (success)
                {
                    SuccessMessage = "Los datos se guardaron correctamente.";
                    ListaAlumnos = _alumnoRepository.ObtenerTodos(); // Actualizar lista
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ocurrió un error: {ex.Message.Replace("'", "")}";
            }

            return Page();
        }
    }
}
