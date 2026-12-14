using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm10 : System.Web.UI.Page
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

        }

        protected void btnPacientes_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoPacientes.aspx");
        }

        protected void btnFormPacientes_Click(object sender, EventArgs e)
        {
            Response.Redirect("FormularioPaciente.aspx");
        }

        protected void btnMedicos_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoMedicos.aspx");
        }

        protected void btnFormMedicos_Click(object sender, EventArgs e)
        {
            Response.Redirect("FormularioMedico.aspx");
        }

        protected void btnTurnos_Click(object sender, EventArgs e)
        {
            Response.Redirect("AsignarTurno.aspx");
        }

        protected void btnInformes_Click(object sender, EventArgs e)
        {
            Response.Redirect("Informes.aspx");
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Login.aspx");
        }
    }
}