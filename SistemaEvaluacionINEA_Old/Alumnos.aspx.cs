using System;
using SistemaEvaluacionINEA.Models;
using SistemaEvaluacionINEA.Repositories;

namespace SistemaEvaluacionINEA
{
    public partial class Alumnos : System.Web.UI.Page
    {
        AlumnoRepository _repo = new AlumnoRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || (Session["Rol"].ToString() != "Admin" && Session["Rol"].ToString() != "Asesor"))
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                CargarAlumnos();
            }
        }

        private void CargarAlumnos()
        {
            rptAlumnos.DataSource = _repo.ObtenerTodos();
            rptAlumnos.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int idAlumno = int.Parse(hdfIdAlumno.Value);
            Alumno alumno = new Alumno
            {
                IdAlumno = idAlumno,
                NombreCompleto = txtNombre.Text.Trim(),
                CURP = txtCurp.Text.Trim().ToUpper(),
                IdNivel = int.Parse(ddlNivel.SelectedValue)
            };

            bool success = false;
            try
            {
                if (idAlumno == 0)
                {
                    success = _repo.Insertar(alumno);
                }
                else
                {
                    success = _repo.Actualizar(alumno);
                }

                if (success)
                {
                    CargarAlumnos();
                    ScriptManager.RegisterStartupScript(this, GetType(), "success", "showSuccessAlert('¡Éxito!', 'Los datos se guardaron correctamente.');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error", $"showErrorAlert('Error', 'Ocurrió un error: {ex.Message.Replace("'", "")}');", true);
            }
        }

        protected string GetEditCall(object id, object nombre, object curp, object idNivel)
        {
            return string.Format("editarAlumno({0}, '{1}', '{2}', {3})", id, nombre, curp, idNivel);
        }
    }
}
