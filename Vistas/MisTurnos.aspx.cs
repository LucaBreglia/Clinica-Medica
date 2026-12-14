using Negocio;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm8 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null ||
                Session["Rol"] == null ||
                Session["Rol"].ToString() != "medico")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lblUsuarioActual.Text = "Usuario: " + Session["NombreUsuario"];

            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (!IsPostBack)
            {
                ViewState["Busqueda"] = "";
                ViewState["Fecha"] = "";
                ViewState["Estado"] = "";

                CargarTurnos();

                if (Session["MensajeTurno"] != null)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;

                    lblMensaje.Text = Session["MensajeTurno"].ToString();

                    Session.Remove("MensajeTurno");
                }
            }
        }

        protected void CambiarPagina(
            object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            CargarTurnos();
        }

        protected void lbCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Login.aspx");
        }

        private void CargarTurnos()
        {
            NegocioTurno negTurno = new NegocioTurno();

            DataTable tabla = negTurno.BuscarTurnosDelUsuario(
                Convert.ToInt32(Session["IdUsuario"]),
                Convert.ToString(ViewState["Busqueda"]),
                Convert.ToString(ViewState["Fecha"]),
                Convert.ToString(ViewState["Estado"])
            );

            gvTurnos.DataSource = tabla;
            gvTurnos.DataBind();

            if (tabla.Rows.Count == 0)
            {
                lblMensaje.Text = "No se encontraron turnos con los filtros seleccionados.";
            }
            else
            {
                lblMensaje.Text = "";
            }
        }

        private void AplicarFiltros()
        {
            string fecha = "";

            if (txtFecha.Text != "")
            {
                DateTime seleccionada;

                if (!DateTime.TryParse(txtFecha.Text, out seleccionada))
                {
                    lblMensaje.Text = "Ingresá una fecha válida.";
                    return;
                }

                fecha = seleccionada.ToString("yyyy-MM-dd");
            }

            ViewState["Busqueda"] = TextBox1.Text.Trim();
            ViewState["Fecha"] = fecha;

            ViewState["Estado"] = ddlEstado.SelectedIndex == 0
                ? ""
                : ddlEstado.SelectedValue;

            gvTurnos.PageIndex = 0;

            CargarTurnos();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFecha.Text = "";
            ddlEstado.SelectedIndex = 0;

            AplicarFiltros();
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";

            btnLimpiar_Click(sender, e);
        }
    }
}