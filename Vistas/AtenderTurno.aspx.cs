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
    public partial class WebForm9 : System.Web.UI.Page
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

            lblUsuario.Text = "Usuario: " + Session["NombreUsuario"];

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                {
                    lblMensaje.Text = "No se especificó un turno.";
                    btnGuardar.Enabled = false;
                    return;
                }

                int idTurno;
                if (!int.TryParse(Request.QueryString["id"], out idTurno) || idTurno <= 0)
                {
                    lblMensaje.Text = "El identificador del turno no es válido.";
                    btnGuardar.Enabled = false;
                    return;
                }

                CargarTurno(idTurno);
            }

        }

        private void CargarTurno(int idTurno)
        {
            NegocioTurno negTurno = new NegocioTurno();
            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);

            DataTable tabla = negTurno.ObtenerTurnoPorId(idTurno, idUsuario);

            if (tabla.Rows.Count == 0)
            {
                lblMensaje.Text = "No se encontró el turno o no pertenece al médico logueado.";
                btnGuardar.Enabled = false;
                return;
            }

            DataRow fila = tabla.Rows[0];

            ViewState["IdTurno"] = idTurno;
            lblPaciente1.Text = fila["Apellido"].ToString() + ", " + fila["Nombre"].ToString();

            DateTime fecha = Convert.ToDateTime(fila["Fecha"]);
            TimeSpan hora = (TimeSpan)fila["Hora"];
            lblFecha1.Text = fecha.ToString("dd/MM/yyyy") + " " + hora.ToString(@"hh\:mm");

            string estadoActual = fila["Estado"].ToString();
            if (estadoActual == "Presente")
            {
                ddlAsistencia.SelectedValue = "1";
            }
            else if (estadoActual == "Ausente")
            {
                ddlAsistencia.SelectedValue = "0";
            }

            txtObservaciones.Text = fila["Observaciones"].ToString();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ddlAsistencia.SelectedIndex == 0)
            {
                lblMensaje.Text = "Seleccioná una opción en Asistencia.";
                return;
            }

            string estadoTexto = "";
            if (ddlAsistencia.SelectedValue == "1")
            {
                estadoTexto = "Presente";
            }
            else if (ddlAsistencia.SelectedValue == "0")
            {
                estadoTexto = "Ausente";
            }

            if (estadoTexto == "Presente" &&
                string.IsNullOrWhiteSpace(txtObservaciones.Text))
            {
                lblMensaje.Text = "Ingresá una observación para el turno atendido.";
                return;
            }
            if (txtObservaciones.Text.Trim().Length > 500)
            {
                lblMensaje.Text = "Las observaciones admiten hasta 500 caracteres.";
                return;
            }
            int idTurno = Convert.ToInt32(ViewState["IdTurno"]);
            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);

            NegocioTurno negTurno = new NegocioTurno();
            bool guardado = negTurno.AtenderTurno(
                idTurno,
                idUsuario,
                estadoTexto,
                txtObservaciones.Text.Trim()
            );

            if (guardado)
            {
                Session["MensajeTurno"] = "Atención registrada correctamente.";

                Response.Redirect("~/MisTurnos.aspx");
            }
            else
            {
                lblMensaje.Text = "No se pudo guardar la atención del turno.";
            }
        }
    }
}
