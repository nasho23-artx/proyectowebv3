using System;

namespace SistemaEvaluacionINEA
{
    public partial class AplicacionExamen : System.Web.UI.Page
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
                    hdfIdExamen.Value = Request.QueryString["id"];
                    hdfIdAlumno.Value = Session["IdAlumno"].ToString();
                    // La UI se dibuja vacía, el JS carga las preguntas por AJAX.
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }
    }
}
