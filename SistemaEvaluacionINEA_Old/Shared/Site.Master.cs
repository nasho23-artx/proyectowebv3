using System;
using System.Web.Security;

namespace SistemaEvaluacionINEA.Shared
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuarioActivo.InnerText = "Hola, " + Session["Usuario"].ToString();
                    
                    if (Session["Rol"] != null && (Session["Rol"].ToString() == "Admin" || Session["Rol"].ToString() == "Asesor"))
                    {
                        navAlumnos.Visible = true;
                        navExamenes.Visible = true;
                    }
                }
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx");
        }
    }
}
