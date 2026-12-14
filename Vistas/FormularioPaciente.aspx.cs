using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class WebForm3 : System.Web.UI.Page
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
                ViewState["IdPaciente"] = 0;

                CargarProvincias();
                CargarLocalidades();

                lblTitulo.Text = "Nuevo paciente";

                if (Request.QueryString["id"] != null)
                {
                    int idPaciente;

                    if (!int.TryParse(
                        Request.QueryString["id"], out idPaciente) ||
                        idPaciente <= 0)
                    {
                        ViewState["IdPaciente"] = -1;
                        btnGuardar.Enabled = false;

                        MostrarError(
                            "El identificador del paciente no es válido.");

                        return;
                    }

                    CargarPaciente(idPaciente);
                }

                if (Request.QueryString["guardado"] == "1")
                {
                    lblMensaje.ForeColor = Color.Green;
                    lblMensaje.Text = "Paciente guardado correctamente.";
                }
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

                int idProvincia =
                    Convert.ToInt32(ddlProvincia.SelectedValue);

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

        protected void ddlProvincia_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CargarLocalidades();
        }

        private void CargarPaciente(int idPaciente)
        {
            NegocioPaciente negocio = new NegocioPaciente();

            Paciente paciente = negocio.ObtenerPaciente(idPaciente);

            if (paciente == null)
            {
                ViewState["IdPaciente"] = -1;
                btnGuardar.Enabled = false;

                MostrarError("El paciente no existe.");
                return;
            }

            ViewState["IdPaciente"] = paciente.IdPaciente_P;

            lblTitulo.Text = "Modificar paciente";

            txtDni.Text = paciente.Dni_Per;
            txtNombre.Text = paciente.Nombre_Per;
            txtApellido.Text = paciente.Apellido_Per;

            if (ddlSexo.Items.FindByValue(paciente.Sexo_Per) != null)
            {
                ddlSexo.SelectedValue = paciente.Sexo_Per;
            }

            TextBox4.Text = paciente.Nacionalidad_Per;

            TextBox5.Text =
                paciente.FechaNacimiento_Per.ToString("yyyy-MM-dd");

            TextBox6.Text = paciente.Direccion_Per;

            ddlProvincia.SelectedValue =
                paciente.IdProvincia_Per.ToString();

            CargarLocalidades();

            ddlLocalidad.SelectedValue =
                paciente.IdLocalidad_Per.ToString();

            TextBox7.Text = paciente.Email_Per;
            TextBox8.Text = paciente.Telefono_Per;

            ddlEstado.SelectedValue =
                Convert.ToInt32(paciente.Estado_P).ToString();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["IdPaciente"]) < 0)
            {
                return;
            }

            DateTime fecha;

            if (!DateTime.TryParseExact(
                TextBox5.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fecha))
            {
                MostrarError("Ingresá una fecha de nacimiento válida.");
                return;
            }

            Paciente paciente = new Paciente();

            paciente.IdPaciente_P =
                Convert.ToInt32(ViewState["IdPaciente"]);

            paciente.IdPersona_Per = paciente.IdPaciente_P;
            paciente.Dni_Per = txtDni.Text.Trim();
            paciente.Nombre_Per = txtNombre.Text.Trim();
            paciente.Apellido_Per = txtApellido.Text.Trim();
            paciente.Sexo_Per = ddlSexo.SelectedValue;
            paciente.Nacionalidad_Per = TextBox4.Text.Trim();
            paciente.FechaNacimiento_Per = fecha;
            paciente.Direccion_Per = TextBox6.Text.Trim();

            paciente.IdProvincia_Per =
                Convert.ToInt32(ddlProvincia.SelectedValue);

            paciente.IdLocalidad_Per =
                Convert.ToInt32(ddlLocalidad.SelectedValue);

            paciente.Email_Per = TextBox7.Text.Trim();
            paciente.Telefono_Per = TextBox8.Text.Trim();
            paciente.Estado_P = ddlEstado.SelectedValue == "1";

            try
            {
                NegocioPaciente negocio = new NegocioPaciente();

                string mensaje;

                if (negocio.GuardarPaciente(paciente, out mensaje))
                {
                    Response.Redirect(
                        "~/FormularioPaciente.aspx?guardado=1");

                    return;
                }

                MostrarError(mensaje);
            }
            catch (SqlException error)
            {
                if (error.Number == 2601 || error.Number == 2627)
                {
                    MostrarError(
                        "El DNI o el correo ya está registrado.");
                }
                else
                {
                    MostrarError(
                        "No se pudo guardar. Revisá la conexión y los datos ingresados.");
                }
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ListadoPacientes.aspx");
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = mensaje;
        }
    }
}