using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Entidades;

namespace Vistas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            NegocioUsuario negocio = new NegocioUsuario();

            Usuario usuario = negocio.Login(
                txtUsuario.Text, txtContrasena.Text);

            if (usuario == null)
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            if (usuario.rol_U != "administrador" &&
                usuario.rol_U != "medico")
            {
                lblMensaje.Text = "El usuario tiene un rol incorrecto.";
                return;
            }

            Session["IdUsuario"] = usuario.idUsuario_U;
            Session["NombreUsuario"] = usuario.nombreUsuario_U;
            Session["Rol"] = usuario.rol_U;

            if (usuario.rol_U == "administrador")
            {
                Response.Redirect("MenuAdministrador.aspx");
            }
            else
            {
                Response.Redirect("MisTurnos.aspx");
            }
        }
    }
    }
