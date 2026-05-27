using System;
using System.Web;
using SistemaEvaluacionINEA.Services;
using Npgsql;
using SistemaEvaluacionINEA.Repositories;

namespace SistemaEvaluacionINEA
{
    public partial class RevisarExamen : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "Alumno")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    CargarResultado(Request.QueryString["id"]);
                }
            }
        }

        private void CargarResultado(string idCalificacion)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT Calificacion FROM Calificaciones WHERE IdCalificacion = @id AND IdAlumno = @alumno;";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(idCalificacion));
                        cmd.Parameters.AddWithValue("@alumno", Convert.ToInt32(Session["IdAlumno"]));
                        
                        var res = cmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            decimal calif = Convert.ToDecimal(res);
                            lblCalificacion.InnerText = calif.ToString("0.0");
                            Session["UltimaCalificacion"] = calif;
                            Session["UltimoIdExamen"] = idCalificacion; // Simplificación para demo
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Manejar error
            }
        }

        protected void btnDescargarPDF_Click(object sender, EventArgs e)
        {
            string nombreAlumno = Session["Usuario"].ToString();
            string curp = HttpContext.Current.User.Identity.Name; // O desde session
            decimal calificacion = Session["UltimaCalificacion"] != null ? Convert.ToDecimal(Session["UltimaCalificacion"]) : 0;
            
            var pdfService = new PdfGeneratorService();
            byte[] pdfBytes = pdfService.GenerarReporteExamen(nombreAlumno, curp, "Examen de Acreditación (INEA)", calificacion, "");

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", $"attachment;filename=Reporte_{curp}.pdf");
            Response.Buffer = true;
            Response.BinaryWrite(pdfBytes);
            Response.End();
        }
    }
}
