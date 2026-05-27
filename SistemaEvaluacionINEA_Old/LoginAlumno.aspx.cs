using System;
using System.Web.Security;
using SistemaEvaluacionINEA.Repositories;
using SistemaEvaluacionINEA.Services;

namespace SistemaEvaluacionINEA
{
    public partial class LoginAlumno : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null && Session["Rol"]?.ToString() == "Alumno")
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected async void btnLoginCurp_Click(object sender, EventArgs e)
        {
            string curp = txtCurp.Text.Trim().ToUpper();

            if (curp.Length != 18)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "showWarningAlert('Error', 'La CURP debe tener 18 caracteres.');", true);
                return;
            }

            // Validar CURP con servicio externo (Mock)
            var curpService = new CurpValidationService();
            bool curpValidaExterna = await curpService.ValidarCurpExternaAsync(curp);

            if (!curpValidaExterna)
            {
                // Solo registramos el error, no bloqueamos el acceso al alumno
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "Swal.fire({ toast: true, position: 'top-end', icon: 'info', title: 'Aviso: No se pudo validar la CURP externamente, procediendo con validación interna.', showConfirmButton: false, timer: 4000 });", true);
            }

            // Validar en base de datos
            var repo = new AlumnoRepository();
            var alumno = repo.ObtenerPorCurp(curp);

            if (alumno != null)
            {
                Session["Usuario"] = alumno.NombreCompleto;
                Session["Rol"] = "Alumno";
                Session["IdAlumno"] = alumno.IdAlumno;
                
                FormsAuthentication.SetAuthCookie(alumno.CURP, false);
                Response.Redirect("Default.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "showErrorAlert('Acceso denegado', 'La CURP ingresada no se encuentra registrada en el sistema.');", true);
            }
        }
    }
}
