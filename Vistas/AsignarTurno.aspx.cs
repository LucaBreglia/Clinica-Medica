using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class WebForm6 : System.Web.UI.Page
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
                CargarEspecialidades();
                CargarPacientes();
                CargarMedicos();
                LimpiarHorarios();
            }
        }

        private void CargarEspecialidades()
        {
            NegocioEspecialidad negocio = new NegocioEspecialidad();

            ddlEsp.DataSource = negocio.ObtenerEspecialidades();
            ddlEsp.DataTextField = "descripcionEspecialidad_E";
            ddlEsp.DataValueField = "idEspecialidad_E";
            ddlEsp.DataBind();

            ddlEsp.Items.Insert(
                0, new ListItem("--Seleccionar especialidad--", "0"));
        }

        private void CargarPacientes()
        {
            NegocioPaciente negocio = new NegocioPaciente();

            DataTable tabla = negocio.BuscarPacientes("", 1);
            tabla.Columns.Add("DatosPaciente", typeof(string));

            foreach (DataRow fila in tabla.Rows)
            {
                fila["DatosPaciente"] =
                    fila["Apellido"] + ", " +
                    fila["Nombre"] + " - DNI: " + fila["DNI"];
            }

            ddlPaciente.DataSource = tabla;
            ddlPaciente.DataTextField = "DatosPaciente";
            ddlPaciente.DataValueField = "IdPaciente";
            ddlPaciente.DataBind();

            ddlPaciente.Items.Insert(
                0, new ListItem("--Seleccionar paciente--", "0"));
        }

        private void CargarMedicos()
        {
            ddlMed.Items.Clear();

            int especialidad =
                Convert.ToInt32(ddlEsp.SelectedValue);

            if (especialidad > 0)
            {
                NegocioMedico negocio = new NegocioMedico();

                DataTable tabla =
                    negocio.ObtenerMedicosPorEspecialidad(especialidad);

                tabla.Columns.Add("DatosMedico", typeof(string));

                foreach (DataRow fila in tabla.Rows)
                {
                    fila["DatosMedico"] =
                        fila["Apellido"] + ", " +
                        fila["Nombre"] + " - Legajo: " + fila["Legajo"];
                }

                ddlMed.DataSource = tabla;
                ddlMed.DataTextField = "DatosMedico";
                ddlMed.DataValueField = "IdMedico";
                ddlMed.DataBind();
            }

            ddlMed.Items.Insert(
                0, new ListItem("--Seleccionar médico--", "0"));

            ddlMed.Enabled = especialidad > 0;
        }

        private void LimpiarHorarios()
        {
            ddlHorario.Items.Clear();

            ddlHorario.Items.Add(
                new ListItem("--Seleccionar horario--", ""));

            ddlHorario.Enabled = false;
        }

        private void CargarHorarios()
        {
            LimpiarHorarios();

            int idMedico =
                Convert.ToInt32(ddlMed.SelectedValue);

            if (idMedico <= 0 || txtDia.Text == "")
                return;

            DateTime fecha;

            if (!DateTime.TryParse(txtDia.Text, out fecha) ||
                fecha.Date < DateTime.Today)
            {
                MostrarMensaje(
                    "Seleccioná una fecha válida desde hoy.", false);

                return;
            }

            NegocioTurno negocio = new NegocioTurno();

            DataTable tabla =
                negocio.ObtenerHorariosDisponibles(idMedico, fecha);

            ddlHorario.DataSource = tabla;
            ddlHorario.DataTextField = "Horario";
            ddlHorario.DataValueField = "Hora";
            ddlHorario.DataBind();

            ddlHorario.Items.Insert(
                0, new ListItem("--Seleccionar horario--", ""));

            ddlHorario.Enabled = tabla.Rows.Count > 0;

            if (tabla.Rows.Count == 0)
            {
                MostrarMensaje(
                    "El médico no tiene horarios disponibles para esa fecha.",
                    false);
            }
        }

        protected void ddlEsp_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            CargarMedicos();
            LimpiarHorarios();
        }

        protected void ddlMed_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            CargarHorarios();
        }

        protected void txtDia_TextChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            CargarHorarios();
        }

        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            int idEspecialidad;
            int idMedico;
            int idPaciente;
            DateTime fecha;
            TimeSpan hora;

            if (!int.TryParse(ddlEsp.SelectedValue, out idEspecialidad) ||
                !int.TryParse(ddlMed.SelectedValue, out idMedico) ||
                !int.TryParse(ddlPaciente.SelectedValue, out idPaciente) ||
                idEspecialidad <= 0 ||
                idMedico <= 0 ||
                idPaciente <= 0)
            {
                MostrarMensaje(
                    "Seleccioná especialidad, médico y paciente.", false);

                return;
            }

            if (!DateTime.TryParse(txtDia.Text, out fecha))
            {
                MostrarMensaje("Seleccioná una fecha válida.", false);
                return;
            }

            if (!TimeSpan.TryParse(ddlHorario.SelectedValue, out hora))
            {
                MostrarMensaje("Seleccioná un horario disponible.", false);
                return;
            }

            Turno turno = new Turno();

            turno.idPaciente_T = idPaciente;
            turno.idMedico_T = idMedico;
            turno.fechaTurno_T = fecha.Date;
            turno.horaTurno_T = hora;

            try
            {
                NegocioTurno negocio = new NegocioTurno();
                string mensaje;

                if (negocio.AsignarTurno(
                    turno, idEspecialidad, out mensaje))
                {
                    LimpiarCampos();
                    MostrarMensaje(mensaje, true);
                }
                else
                {
                    CargarHorarios();
                    MostrarMensaje(mensaje, false);
                }
            }
            catch (SqlException error)
            {
                if (error.Number == 2601 || error.Number == 2627)
                {
                    CargarHorarios();

                    MostrarMensaje(
                        "Ese horario ya fue ocupado. Seleccioná otro.",
                        false);
                }
                else
                {
                    MostrarMensaje(
                        "No se pudo guardar. Revisá la conexión y los datos.",
                        false);
                }
            }
        }

        private void LimpiarCampos()
        {
            ddlEsp.SelectedIndex = 0;
            CargarMedicos();

            txtDia.Text = "";
            LimpiarHorarios();

            ddlPaciente.SelectedIndex = 0;
            lblMensaje.Text = "";
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void MostrarMensaje(string mensaje, bool correcto)
        {
            lblMensaje.ForeColor =
                correcto ? Color.Green : Color.Red;

            lblMensaje.Text = mensaje;
        }
    }
}