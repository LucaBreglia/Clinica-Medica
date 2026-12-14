using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        NegocioMedico negocio = new NegocioMedico();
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
                CargarEspecialidades();
                CargarMedicos();

                if (Session["MensajeMedico"] != null)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = Session["MensajeMedico"].ToString();

                    Session.Remove("MensajeMedico");
                }
            }
        }

        private void CargarMedicos()
        {

            int idEspecialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue);
            int estado;
            if (!int.TryParse(ddlEstado.SelectedValue, out estado))
            {
                estado = -1;
            }
            string diaSemana = ddlDia.SelectedValue == "0" ? "" : ddlDia.SelectedValue;
            string busqueda = TextBox1.Text.Trim();

            DataTable tabla = negocio.BuscarMedicos(busqueda, idEspecialidad, estado, diaSemana);

            tabla.Columns["Estado"].ColumnName = "EstadoOriginal";
            tabla.Columns.Add("Estado", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["Estado"] = Convert.ToBoolean(fila["EstadoOriginal"]) ? "Activo" : "Inactivo";
            }

            gvMedicos.DataSource = tabla;
            gvMedicos.DataBind();
        }

        protected void CambiarPagina(object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            CargarMedicos();
        }

        protected void gvMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gvMedicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            e.Cancel = true;

            int idMedico = Convert.ToInt32(
                gvMedicos.DataKeys[e.RowIndex].Value);

            bool resultado = negocio.DarDeBajaMedico(idMedico);

            if (resultado)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Medico dado de baja correctamente.";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text =
                    "El Medico ya está inactivo o no se encontró.";
            }

            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        private void CargarEspecialidades()
        {
            NegocioEspecialidad negocio = new NegocioEspecialidad();
            ddlEspecialidad.DataSource = negocio.ObtenerEspecialidades();
            ddlEspecialidad.DataTextField = "descripcionEspecialidad_E";
            ddlEspecialidad.DataValueField = "idEspecialidad_E";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Items.Insert(0, new ListItem("-- Todas las especialidades --", "0"));
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblEspecialidad.Text = "";
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            ddlEspecialidad.SelectedIndex = 0;
            ddlEstado.SelectedValue = "-1";
            ddlDia.SelectedIndex = 0;
            lblMensaje.Text = "";
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void gvMedicos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;
            int idMedico = Convert.ToInt32(gvMedicos.DataKeys[e.NewEditIndex].Value);
            Response.Redirect("~/FormularioMedico.aspx?id=" + idMedico);
        }

        protected void ddlDia_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            btnLimpiar_Click(sender, e);
        }


    }
}