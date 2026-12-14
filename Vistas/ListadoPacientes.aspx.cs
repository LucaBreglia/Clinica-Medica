using System;
using System.Data;
using System.Drawing;
using System.Web.UI.WebControls;
using Negocio;

namespace Vistas
{
    public partial class WebForm2 : System.Web.UI.Page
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

            lblUsuarioActual.Text =
                "Usuario: " + Session["NombreUsuario"];

            if (!IsPostBack)
            {
                ViewState["Busqueda"] = "";
                ViewState["Estado"] = -1;

                CargarPacientes();
            }
        }

        private void CargarPacientes()
        {
            NegocioPaciente negocio = new NegocioPaciente();

            string texto =
                Convert.ToString(ViewState["Busqueda"]);

            int estado =
                Convert.ToInt32(ViewState["Estado"]);

            DataTable tabla =
                negocio.BuscarPacientes(texto, estado);

            tabla.Columns["Estado"].ColumnName = "EstadoOriginal";
            tabla.Columns.Add("Estado", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                if (Convert.ToBoolean(fila["EstadoOriginal"]))
                {
                    fila["Estado"] = "Activo";
                }
                else
                {
                    fila["Estado"] = "Inactivo";
                }
            }

            gvPacientes.DataSource = tabla;
            gvPacientes.DataBind();
        }

        private void AplicarFiltros()
        {
            ViewState["Busqueda"] = TextBox1.Text.Trim();

            int estado = -1;

            if (ddlEstado.SelectedIndex > 0)
            {
                estado = Convert.ToInt32(ddlEstado.SelectedValue);
            }

            ViewState["Estado"] = estado;

            gvPacientes.PageIndex = 0;
            lblMensaje.Text = "";

            CargarPacientes();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        protected void ddlEstado_SelectedIndexChanged( object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            ddlEstado.SelectedIndex = 0;

            AplicarFiltros();
        }

        protected void CambiarPagina(object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;

            CargarPacientes();
        }

        protected void gvPacientes_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            int idPaciente = Convert.ToInt32(
                gvPacientes.DataKeys[e.NewSelectedIndex].Value);

            Response.Redirect(
                "~/FormularioPaciente.aspx?id=" + idPaciente);
        }

        protected void gvPacientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            e.Cancel = true;

            int idPaciente = Convert.ToInt32(
                gvPacientes.DataKeys[e.RowIndex].Value);

            NegocioPaciente negocio = new NegocioPaciente();

            bool resultado =
                negocio.DarDeBajaPaciente(idPaciente);

            if (resultado)
            {
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text =
                    "Paciente dado de baja correctamente.";
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text =
                    "El paciente ya está inactivo o no se encontró.";
            }

            gvPacientes.PageIndex = 0;

            CargarPacientes();
        }
    }
}