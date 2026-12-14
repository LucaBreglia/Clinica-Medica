using Negocio;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm7 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null ||
                Session["Rol"] == null ||
                Session["Rol"].ToString() != "administrador")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lblUsuarioActual.Text = "Usuario: " + Session["NombreUsuario"];

            if (!IsPostBack)
            {
                DateTime hoy = DateTime.Today;

                txtDese.Text = new DateTime(hoy.Year, hoy.Month, 1)
                    .ToString("yyyy-MM-dd");

                txtHasta.Text = hoy.ToString("yyyy-MM-dd");

                AplicarPeriodo();
            }
        }

        private void AplicarPeriodo()
        {
            NegocioInforme negocio = new NegocioInforme();
            string mensaje;

            if (!negocio.ValidarFechas(
                txtDese.Text, txtHasta.Text, out mensaje))
            {
                lblMensaje.Text = mensaje;
                return;
            }

            ViewState["Desde"] = DateTime.Parse(txtDese.Text)
                .ToString("yyyy-MM-dd");

            ViewState["Hasta"] = DateTime.Parse(txtHasta.Text)
                .ToString("yyyy-MM-dd");

            gvTurnos.PageIndex = 0;
            gvEspecialidad.PageIndex = 0;

            CargarInformes();
        }

        private void CargarInformes()
        {
            NegocioInforme negocio = new NegocioInforme();

            string desde = Convert.ToString(ViewState["Desde"]);
            string hasta = Convert.ToString(ViewState["Hasta"]);

            lblMensaje.Text = "";

            try
            {
                DataTable asistencia =
                    negocio.ObtenerAsistencia(desde, hasta);

                DataTable especialidades =
                    negocio.ObtenerPorEspecialidad(desde, hasta);

                gvTurnos.DataSource = asistencia;
                gvTurnos.DataBind();

                int total = asistencia.Rows.Count;

                int presentes =
                    negocio.ContarAsistencias(asistencia, "Presente");

                int ausentes =
                    negocio.ContarAsistencias(asistencia, "Ausente");

                Label6.Text = total.ToString();

                Label7.Text = presentes + " (" +
                    negocio.CalcularPorcentaje(presentes, total)
                    .ToString("0.00") + "%)";

                Label8.Text = ausentes + " (" +
                    negocio.CalcularPorcentaje(ausentes, total)
                    .ToString("0.00") + "%)";

                gvEspecialidad.DataSource = especialidades;
                gvEspecialidad.DataBind();

                Label9.Text =
                    negocio.ObtenerTotalTurnos(especialidades).ToString();
            }
            catch (SqlException)
            {
                lblMensaje.Text = "No se pudieron cargar los informes. " +
                    "Revisá la conexión con la base de datos.";
            }
        }

        protected void GenerarInformes(object sender, EventArgs e)
        {
            AplicarPeriodo();
        }

        protected void CambiarPaginaAsistencia(
            object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            CargarInformes();
        }

        protected void CambiarPaginaEspecialidades(
            object sender, GridViewPageEventArgs e)
        {
            gvEspecialidad.PageIndex = e.NewPageIndex;
            CargarInformes();
        }
    }
}