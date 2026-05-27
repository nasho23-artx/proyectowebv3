using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Npgsql;
using SistemaEvaluacionINEA.Models;
using SistemaEvaluacionINEA.Repositories;

namespace SistemaEvaluacionINEA
{
    public partial class Examenes : System.Web.UI.Page
    {
        ExamenRepository _repo = new ExamenRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Rol"] == null || (Session["Rol"].ToString() != "Admin" && Session["Rol"].ToString() != "Asesor"))
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                CargarExamenes();
            }
        }

        private void CargarExamenes()
        {
            var examenes = new List<Examen>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT e.IdExamen, e.Titulo, e.FechaCreacion, e.Activo, m.IdMateria, m.NombreMateria 
                               FROM Examenes e INNER JOIN Materias m ON e.IdMateria = m.IdMateria ORDER BY e.IdExamen DESC;";
                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        examenes.Add(new Examen
                        {
                            IdExamen = reader.GetInt32(0),
                            Titulo = reader.GetString(1),
                            FechaCreacion = reader.GetDateTime(2),
                            Activo = reader.GetBoolean(3),
                            IdMateria = reader.GetInt32(4),
                            NombreMateria = reader.GetString(5)
                        });
                    }
                }
            }
            rptExamenes.DataSource = examenes;
            rptExamenes.DataBind();
        }

        protected void rptExamenes_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Examen ex = (Examen)e.Item.DataItem;
                Repeater rptPreguntas = (Repeater)e.Item.FindControl("rptPreguntas");
                Label lblSinPreguntas = (Label)e.Item.FindControl("lblSinPreguntas");

                var preguntas = _repo.ObtenerPreguntasDeExamen(ex.IdExamen);
                if (preguntas.Count > 0)
                {
                    rptPreguntas.DataSource = preguntas;
                    rptPreguntas.DataBind();
                }
                else
                {
                    lblSinPreguntas.Visible = true;
                }
            }
        }
    }
}
