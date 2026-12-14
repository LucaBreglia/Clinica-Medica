using System;
using System.Data;
using System.Text.RegularExpressions;
using Datos;
using Entidades;

namespace Negocio
{
    public class NegocioPaciente
    {
        DatosPaciente datos = new DatosPaciente();

        public DataTable ObtenerPacientes()
        {
            return datos.ObtenerPacientes();
        }

        public DataTable BuscarPacientes(string texto, int estado)
        {
            if (texto == null)
            {
                texto = "";
            }

            return datos.BuscarPacientes(texto.Trim(), estado);
        }

        public Paciente ObtenerPaciente(int idPaciente)
        {
            if (idPaciente <= 0)
            {
                return null;
            }

            DataTable tabla = datos.ObtenerPaciente(idPaciente);

            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];

            Paciente paciente = new Paciente();

            paciente.IdPaciente_P = Convert.ToInt32(fila["idPaciente_P"]);
            paciente.IdPersona_Per = paciente.IdPaciente_P;
            paciente.Dni_Per = fila["dni_Per"].ToString();
            paciente.Nombre_Per = fila["nombre_Per"].ToString();
            paciente.Apellido_Per = fila["apellido_Per"].ToString();
            paciente.Sexo_Per = fila["sexo_Per"].ToString();
            paciente.Nacionalidad_Per = fila["nacionalidad_Per"].ToString();

            paciente.FechaNacimiento_Per =
                Convert.ToDateTime(fila["fechaNacimiento_Per"]);

            paciente.Direccion_Per = fila["direccion_Per"].ToString();
            paciente.IdLocalidad_Per = Convert.ToInt32(fila["idLocalidad_Per"]);
            paciente.IdProvincia_Per = Convert.ToInt32(fila["idProvincia_L"]);
            paciente.Email_Per = fila["correoElectronico_Per"].ToString();
            paciente.Telefono_Per = fila["telefono_Per"].ToString();
            paciente.Estado_P = Convert.ToBoolean(fila["estado_P"]);

            return paciente;
        }

        public bool GuardarPaciente(Paciente paciente, out string mensaje)
        {
            mensaje = ValidarPaciente(paciente);

            if (mensaje != "")
            {
                return false;
            }

            if (datos.ExisteDniOCorreo(paciente))
            {
                mensaje = "El DNI o el correo ya está registrado en otra persona.";
                return false;
            }

            int filas;

            if (paciente.IdPaciente_P == 0)
            {
                filas = datos.AgregarPaciente(paciente);
            }
            else
            {
                filas = datos.ModificarPaciente(paciente);
            }

            if (filas != 2)
            {
                mensaje = "No se pudo guardar el paciente. Verificá que siga existiendo.";
                return false;
            }

            mensaje = "Paciente guardado correctamente.";
            return true;
        }

        private string ValidarPaciente(Paciente paciente)
        {
            if (paciente == null || paciente.IdPaciente_P < 0)
            {
                return "El paciente no es válido.";
            }

            if (string.IsNullOrWhiteSpace(paciente.Dni_Per) ||
                string.IsNullOrWhiteSpace(paciente.Nombre_Per) ||
                string.IsNullOrWhiteSpace(paciente.Apellido_Per) ||
                string.IsNullOrWhiteSpace(paciente.Nacionalidad_Per) ||
                string.IsNullOrWhiteSpace(paciente.Direccion_Per) ||
                string.IsNullOrWhiteSpace(paciente.Email_Per) ||
                string.IsNullOrWhiteSpace(paciente.Telefono_Per))
            {
                return "Completá todos los campos.";
            }

            if (paciente.Dni_Per.Length > 25 ||
                paciente.Telefono_Per.Length > 25)
            {
                return "DNI y teléfono admiten hasta 25 caracteres.";
            }

            foreach (char caracter in paciente.Dni_Per)
            {
                if (caracter < '0' || caracter > '9')
                {
                    return "El DNI debe contener solamente números.";
                }
            }

            if (paciente.Nombre_Per.Length > 50 ||
                paciente.Apellido_Per.Length > 50 ||
                paciente.Nacionalidad_Per.Length > 50)
            {
                return "Nombre, apellido y nacionalidad admiten hasta 50 caracteres.";
            }

            if (paciente.Direccion_Per.Length > 100 ||
                paciente.Email_Per.Length > 100)
            {
                return "Dirección y correo admiten hasta 100 caracteres.";
            }

            if (paciente.Sexo_Per != "M" &&
                paciente.Sexo_Per != "F" &&
                paciente.Sexo_Per != "O")
            {
                return "Seleccioná el sexo.";
            }

            if (paciente.FechaNacimiento_Per == DateTime.MinValue ||
                paciente.FechaNacimiento_Per.Date > DateTime.Today)
            {
                return "Ingresá una fecha de nacimiento válida.";
            }

            if (paciente.IdProvincia_Per <= 0 ||
                paciente.IdLocalidad_Per <= 0)
            {
                return "Seleccioná provincia y localidad.";
            }

            if (!Regex.IsMatch(
                paciente.Email_Per, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Ingresá un correo válido.";
            }

            bool tieneNumero = false;

            foreach (char caracter in paciente.Telefono_Per)
            {
                if (caracter >= '0' && caracter <= '9')
                {
                    tieneNumero = true;
                }
                else if (caracter != ' ' &&
                         caracter != '+' &&
                         caracter != '-' &&
                         caracter != '(' &&
                         caracter != ')')
                {
                    return "El teléfono contiene caracteres inválidos.";
                }
            }

            if (!tieneNumero)
            {
                return "El teléfono debe contener números.";
            }

            return "";
        }

        public bool DarDeBajaPaciente(int idPaciente)
        {
            if (idPaciente <= 0)
            {
                return false;
            }

            return datos.DarDeBajaPaciente(idPaciente) > 0;
        }
    }
}