using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;
using SistemaEvaluacionINEA.Repositories;

namespace SistemaEvaluacionINEA
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null && (Session["Rol"]?.ToString() == "Admin" || Session["Rol"]?.ToString() == "Asesor"))
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "showWarningAlert('Campos vacíos', 'Ingrese usuario y contraseña.');", true);
                return;
            }

            string hash = ComputeSha256Hash(password);
            var repo = new UsuarioRepository();
            var user = repo.Autenticar(usuario, hash);

            if (user != null)
            {
                Session["Usuario"] = user.NombreUsuario;
                Session["Rol"] = user.Rol;
                Session["IdUsuario"] = user.IdUsuario;
                
                FormsAuthentication.SetAuthCookie(usuario, false);
                Response.Redirect("Default.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "showErrorAlert('Acceso denegado', 'Credenciales incorrectas.');", true);
            }
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
