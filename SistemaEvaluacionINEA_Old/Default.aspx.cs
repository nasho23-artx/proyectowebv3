using System;
using Npgsql;
using SistemaEvaluacionINEA.Repositories;

namespace SistemaEvaluacionINEA
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string rol = Session["Rol"].ToString();
                lblBienvenida.InnerText = $"Hola, {Session["Usuario"].ToString()}";

                if (rol == "Admin" || rol == "Asesor")
                {
                    pnlAdmin.Visible = true;
                    CargarEstadisticasAdmin();
                }
                else if (rol == "Alumno")
                {
                    pnlAlumno.Visible = true;
                    CargarExamenesPendientesAlumno();
                }
            }
        }

        private void CargarEstadisticasAdmin()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    
                    // Total Alumnos
                    using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM Alumnos;", conn))
                    {
                        lblTotalAlumnos.InnerText = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Examenes Activos
                    using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM Examenes WHERE Activo = TRUE;", conn))
                    {
                        lblExamenesActivos.InnerText = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Promedio General
                    using (var cmd = new NpgsqlCommand("SELECT AVG(Calificacion) FROM Calificaciones;", conn))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal prom = Convert.ToDecimal(result);
                            lblPromedio.InnerText = prom.ToString("0.0");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void CargarExamenesPendientesAlumno()
        {
            if (Session["IdAlumno"] != null)
            {
                int idAlumno = Convert.ToInt32(Session["IdAlumno"]);
                var repo = new ExamenRepository();
                var examenes = repo.ObtenerExamenesAsignadosPendientes(idAlumno);

                if (examenes.Count > 0)
                {
                    rptExamenesPendientes.DataSource = examenes;
                    rptExamenesPendientes.DataBind();
                }
                else
                {
                    lblSinExamenes.Visible = true;
                }
            }
        }
    }
}
