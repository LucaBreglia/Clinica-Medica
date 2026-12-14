using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Vistas;

namespace Vistas
{
    public partial class WebForm5 : System.Web.UI.Page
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
                CargarProvincias();
                CargarLocalidades();
                CargarEspecialidades();
                CargarHoras();

                if (Request.QueryString["id"] != null)
                {
                    int idMedico;

                    if (!int.TryParse(Request.QueryString["id"], out idMedico) ||
                        idMedico <= 0)
                    {
                        lblMensaje.Text = "El identificador del médico no es válido.";
                        btnGuardar.Enabled = false;
                        return;
                    }

                    CargarMedico(idMedico);
                    lblTitulo.Text = "Modificar médico";

                }
            }

            if (IsPostBack && ViewState["ContrasenaActual"] != null)
            {
                if (string.IsNullOrEmpty(txtContr.Text))
                {
                    txtContr.Attributes.Add("value", ViewState["ContrasenaActual"].ToString());
                }
                if (string.IsNullOrEmpty(txtContr2.Text))
                {
                    txtContr2.Attributes.Add("value", ViewState["ContrasenaActual"].ToString());
                }
            }
        }

        private void CargarMedico(int idMedico)
        {
            NegocioMedico negMedico = new NegocioMedico();
            Medico medico = negMedico.ObtenerMedico(idMedico);

            if (medico == null)
            {
                lblMensaje.Text = "No se encontró el médico.";
                btnGuardar.Enabled = false;
                return;
            }

            ViewState["IdMedico"] = medico.IdPersona_Per;
            ViewState["IdUsuario"] = medico.IdUsuario_M;

            txtDni.Text = medico.Dni_Per;
            txtNombre.Text = medico.Nombre_Per;
            txtApellido.Text = medico.Apellido_Per;
            ddlSexo.SelectedValue = medico.Sexo_Per;
            TextBox4.Text = medico.Nacionalidad_Per;
            TextBox5.Text = medico.FechaNacimiento_Per.ToString("yyyy-MM-dd");
            TextBox6.Text = medico.Direccion_Per;

            ddlProvincia.SelectedValue = medico.IdProvincia_Per.ToString();
            CargarLocalidades();
            ddlLocalidad.SelectedValue = medico.IdLocalidad_Per.ToString();

            TextBox7.Text = medico.Email_Per;
            TextBox8.Text = medico.Telefono_Per;

            ddlEspecialidad.SelectedValue = medico.IdEspecialidad_M.ToString();
            ddlEstado.SelectedValue = medico.Estado_M ? "1" : "0";

            txtUsu.Text = medico.Usuario_M.nombreUsuario_U;
            ViewState["ContrasenaActual"] = medico.Usuario_M.contraseña_U;
            txtContr.Attributes.Add("value", medico.Usuario_M.contraseña_U);
            txtContr2.Attributes.Add("value", medico.Usuario_M.contraseña_U);

            NegocioHorarioMedico negHorario = new NegocioHorarioMedico();
            DataTable tablaHorarios = negHorario.ListarHorariosPorMedico(idMedico);

            if (tablaHorarios.Rows.Count > 0)
            {
                TimeSpan entrada = (TimeSpan)tablaHorarios.Rows[0]["horaDesde_HM"];
                TimeSpan salida = (TimeSpan)tablaHorarios.Rows[0]["horaHasta_HM"];

                ddlEntrada.SelectedValue = entrada.ToString(@"hh\:mm");
                ddlSalida.SelectedValue = salida.ToString(@"hh\:mm");

                foreach (DataRow fila in tablaHorarios.Rows)
                {
                    string dia = fila["diaSemana_HM"].ToString();
                    ListItem item = CheckBoxList1.Items.FindByValue(dia);
                    if (item != null)
                    {
                        item.Selected = true;
                    }
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtContr.Text != txtContr2.Text)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            DateTime fechaNacimiento;
            if (!DateTime.TryParse(TextBox5.Text, out fechaNacimiento))
            {
                lblMensaje.Text = "Ingresá una fecha de nacimiento válida.";
                return;
            }

            if (string.IsNullOrEmpty(ddlEntrada.SelectedValue) ||
                string.IsNullOrEmpty(ddlSalida.SelectedValue))
            {
                lblMensaje.Text = "Seleccioná hora de entrada y salida.";
                return;
            }

            TimeSpan horaEntrada = TimeSpan.Parse(ddlEntrada.SelectedValue);
            TimeSpan horaSalida = TimeSpan.Parse(ddlSalida.SelectedValue);

            if (horaSalida <= horaEntrada)
            {
                lblMensaje.Text = "La hora de salida debe ser mayor a la de entrada.";
                return;
            }

            int idMedico = ViewState["IdMedico"] != null
                ? Convert.ToInt32(ViewState["IdMedico"])
                : 0;

            int idUsuario = ViewState["IdUsuario"] != null
                ? Convert.ToInt32(ViewState["IdUsuario"])
                : 0;

            Medico medico = new Medico();
            medico.IdPersona_Per = idMedico;
            medico.IdUsuario_M = idUsuario;

            medico.Dni_Per = txtDni.Text.Trim();
            medico.Nombre_Per = txtNombre.Text.Trim();
            medico.Apellido_Per = txtApellido.Text.Trim();
            medico.Sexo_Per = ddlSexo.SelectedValue;
            medico.Nacionalidad_Per = TextBox4.Text.Trim();
            medico.FechaNacimiento_Per = fechaNacimiento;
            medico.Direccion_Per = TextBox6.Text.Trim();
            medico.IdProvincia_Per = Convert.ToInt32(ddlProvincia.SelectedValue);
            medico.IdLocalidad_Per = Convert.ToInt32(ddlLocalidad.SelectedValue);
            medico.Email_Per = TextBox7.Text.Trim();
            medico.Telefono_Per = TextBox8.Text.Trim();

            medico.IdEspecialidad_M = Convert.ToInt32(ddlEspecialidad.SelectedValue);
            medico.Estado_M = ddlEstado.SelectedValue == "1";

            medico.Usuario_M.idUsuario_U = idUsuario;
            medico.Usuario_M.nombreUsuario_U = txtUsu.Text.Trim();
            medico.Usuario_M.contraseña_U = txtContr.Text.Trim();
            medico.Usuario_M.rol_U = "medico";

            medico.Horarios_M = new List<HorarioMedico>();

            foreach (ListItem item in CheckBoxList1.Items)
            {
                if (item.Selected)
                {
                    HorarioMedico horario = new HorarioMedico();
                    horario.idMedico_M = idMedico;
                    horario.diaSemana_HM = item.Value;
                    horario.horaDesde_HM = horaEntrada;
                    horario.horaHasta_HM = horaSalida;

                    medico.Horarios_M.Add(horario);
                }
            }

            NegocioMedico negMedico = new NegocioMedico();
            string mensaje;

            if (negMedico.GuardarMedico(medico, out mensaje))
            {

                if (idMedico == 0)
                {
                    lblMensaje.Text = mensaje;
                    LimpiarCampos();
                }
                else
                {
                    Session["MensajeMedico"] = "Médico modificado correctamente.";

                    Response.Redirect("~/ListadoMedicos.aspx");
                }
            }
            else
            {
                lblMensaje.Text = mensaje;
            }
        }

        private void CargarProvincias()
        {
            NegocioProvincia negocio = new NegocioProvincia();

            ddlProvincia.DataSource = negocio.ObtenerProvincias();
            ddlProvincia.DataTextField = "nombreProvincia_Prov";
            ddlProvincia.DataValueField = "idProvincia_Prov";
            ddlProvincia.DataBind();

            ddlProvincia.Items.Insert(
                0, new ListItem("--Seleccionar provincia--", "0"));

            ddlProvincia.SelectedIndex = 0;
        }

        private void CargarLocalidades()
        {
            ddlLocalidad.Items.Clear();

            if (ddlProvincia.SelectedValue != "0")
            {
                NegocioLocalidad negocio = new NegocioLocalidad();

                int idProvincia = Convert.ToInt32(
                    ddlProvincia.SelectedValue);

                ddlLocalidad.DataSource =
                    negocio.ObtenerLocalidadPorProvincia(idProvincia);

                ddlLocalidad.DataTextField = "nombreLocalidad_L";
                ddlLocalidad.DataValueField = "idLocalidad_L";
                ddlLocalidad.DataBind();
            }

            ddlLocalidad.Items.Insert(
                0, new ListItem("--Seleccionar localidad--", "0"));

            ddlLocalidad.SelectedIndex = 0;
        }

        private void CargarEspecialidades()
        {
            NegocioEspecialidad negocio = new NegocioEspecialidad();

            ddlEspecialidad.DataSource = negocio.ObtenerEspecialidades();
            ddlEspecialidad.DataTextField = "descripcionEspecialidad_E";
            ddlEspecialidad.DataValueField = "idEspecialidad_E";
            ddlEspecialidad.DataBind();

            ddlEspecialidad.Items.Insert(
                0, new ListItem("--Seleccionar Especialidad--", "0"));

            ddlEspecialidad.SelectedIndex = 0;
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarLocalidades();
        }

        private void CargarHoras()
        {
            ddlEntrada.Items.Clear();
            ddlSalida.Items.Clear();

            ddlEntrada.Items.Add(
                new ListItem("--Seleccionar--", ""));

            ddlSalida.Items.Add(
                new ListItem("--Seleccionar--", ""));

            for (int hora = 8; hora < 20; hora++)
            {
                string entrada = hora.ToString("00") + ":00";
                string salida = (hora + 1).ToString("00") + ":00";

                ddlEntrada.Items.Add(
                    new ListItem(entrada, entrada));

                ddlSalida.Items.Add(
                    new ListItem(salida, salida));
            }
        }

        private void LimpiarCampos()
        {
            txtDni.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            ddlSexo.SelectedIndex = 0;
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            ddlProvincia.SelectedIndex = 0;
            CargarLocalidades();
            TextBox7.Text = "";
            TextBox8.Text = "";
            ddlEspecialidad.SelectedIndex = 0;
            ddlEstado.SelectedIndex = 0;
            txtUsu.Text = "";
            txtContr.Text = "";
            txtContr2.Text = "";
            ddlEntrada.SelectedIndex = 0;
            ddlSalida.SelectedIndex = 0;

            foreach (ListItem item in CheckBoxList1.Items)
            {
                item.Selected = false;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ListadoMedicos.aspx");
        }

    }
}