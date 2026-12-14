using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioMedico
    {
        DatosMedico datos = new DatosMedico();

        public DataTable ObtenerMedicos()
        {
            return datos.ObtenerMedicos();
        }

        public DataTable ObtenerMedicosPorEspecialidad(int idEspecialidad)
        {
            if (idEspecialidad <= 0)
                return datos.ObtenerMedicos();

            return datos.ObtenerMedicosPorEspecialidad(idEspecialidad);
        }

        public DataTable BuscarMedicos(string texto, int idEspecialidad, int estado, string diaSemana = "")
        {
            if (texto == null) texto = "";
            if (diaSemana == null) diaSemana = "";

            return datos.BuscarMedicos(texto.Trim(), idEspecialidad, estado, diaSemana);
        }

        public Medico ObtenerMedico(int idMedico)
        {
            if (idMedico <= 0)
            {
                return null;
            }

            DataTable tabla = datos.ObtenerMedico(idMedico);

            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];

            Medico medico = new Medico();

            medico.IdPersona_Per = Convert.ToInt32(fila["idMedico_M"]);
            medico.Dni_Per = fila["dni_Per"].ToString();
            medico.Nombre_Per = fila["nombre_Per"].ToString();
            medico.Apellido_Per = fila["apellido_Per"].ToString();
            medico.Sexo_Per = fila["sexo_Per"].ToString();
            medico.Nacionalidad_Per = fila["nacionalidad_Per"].ToString();
            medico.FechaNacimiento_Per = Convert.ToDateTime(fila["fechaNacimiento_Per"]);
            medico.Direccion_Per = fila["direccion_Per"].ToString();
            medico.IdLocalidad_Per = Convert.ToInt32(fila["idLocalidad_Per"]);
            medico.IdProvincia_Per = Convert.ToInt32(fila["idProvincia_L"]);
            medico.Email_Per = fila["correoElectronico_Per"].ToString();
            medico.Telefono_Per = fila["telefono_Per"].ToString();

            medico.Legajo_M = fila["legajo_M"].ToString();
            medico.IdEspecialidad_M = Convert.ToInt32(fila["idEspecialidad_M"]);
            medico.IdUsuario_M = Convert.ToInt32(fila["idUsuario_U"]);
            medico.Estado_M = Convert.ToBoolean(fila["estado_M"]);  

            medico.Usuario_M.idUsuario_U = medico.IdUsuario_M;
            medico.Usuario_M.nombreUsuario_U = fila["nombreUsuario_U"].ToString();
            medico.Usuario_M.contraseña_U = fila["contraseña_U"].ToString();
            medico.Usuario_M.rol_U = "medico";

            return medico;
        }

        public bool GuardarMedico(Medico medico, out string mensaje)
        {

            if (medico != null && medico.IdPersona_Per > 0 && medico.Usuario_M != null && String.IsNullOrEmpty(medico.Usuario_M.contraseña_U))
            {
                Medico actual = ObtenerMedico(medico.IdPersona_Per);

                if (actual == null)
                {
                    mensaje = "No se encontró el médico.";
                    return false;
                }

                medico.Usuario_M.contraseña_U =actual.Usuario_M.contraseña_U;
            }

            mensaje = ValidarMedico(medico);

            if (mensaje != "")
            {
                return false;
            }

            if (datos.ExisteDniOCorreo(medico))
            {
                mensaje = "El DNI o el correo ya está registrado en otra persona.";
                return false;
            }

            if (datos.ExisteNombreUsuario(medico))
            {
                mensaje = "El nombre de usuario ya está en uso.";
                return false;
            }

            int filas;
            

            if (medico.IdPersona_Per == 0)
            {
                
                filas = datos.AgregarMedico(medico);
            }
            else
            {
                
                filas = datos.ModificarMedico(medico);
            }

            if (filas <= 0)
            {
                mensaje = "No se pudo guardar el médico. Verificá que siga existiendo.";
                return false;
            }

            mensaje = "Médico guardado correctamente.";
            return true;
        }

        private string ValidarMedico(Medico medico)
        {
            if (medico == null || medico.IdPersona_Per < 0)
            {
                return "El médico no es válido.";
            }

            if (string.IsNullOrWhiteSpace(medico.Dni_Per) ||
                string.IsNullOrWhiteSpace(medico.Nombre_Per) ||
                string.IsNullOrWhiteSpace(medico.Apellido_Per) ||
                string.IsNullOrWhiteSpace(medico.Nacionalidad_Per) ||
                string.IsNullOrWhiteSpace(medico.Direccion_Per) ||
                string.IsNullOrWhiteSpace(medico.Email_Per) ||
                string.IsNullOrWhiteSpace(medico.Telefono_Per))
            {
                return "Completá todos los campos.";
            }

            if (medico.Usuario_M == null ||
                string.IsNullOrWhiteSpace(medico.Usuario_M.nombreUsuario_U) ||
                string.IsNullOrWhiteSpace(medico.Usuario_M.contraseña_U))
            {
                return "Completá el usuario y la contraseña del médico.";
            }

            if (medico.Dni_Per.Length > 25 ||
                medico.Telefono_Per.Length > 25)
            {
                return "DNI y teléfono admiten hasta 25 caracteres.";
            }

            foreach (char caracter in medico.Dni_Per)
            {
                if (caracter < '0' || caracter > '9')
                {
                    return "El DNI debe contener solamente números.";
                }
            }

            if (medico.Nombre_Per.Length > 50 ||
                medico.Apellido_Per.Length > 50 ||
                medico.Nacionalidad_Per.Length > 50 ||
                medico.Usuario_M.nombreUsuario_U.Length > 50 ||
                medico.Usuario_M.contraseña_U.Length > 50)
            {
                return "Nombre, apellido, nacionalidad, usuario y contraseña admiten hasta 50 caracteres.";
            }

            if (medico.Direccion_Per.Length > 100 ||
                medico.Email_Per.Length > 100)
            {
                return "Dirección y correo admiten hasta 100 caracteres.";
            }

            if (medico.Sexo_Per != "M" &&
                medico.Sexo_Per != "F" &&
                medico.Sexo_Per != "O")
            {
                return "Seleccioná el sexo.";
            }

            if (medico.FechaNacimiento_Per == DateTime.MinValue ||
                medico.FechaNacimiento_Per.Date > DateTime.Today)
            {
                return "Ingresá una fecha de nacimiento válida.";
            }

            if (medico.IdProvincia_Per <= 0 ||
                medico.IdLocalidad_Per <= 0)
            {
                return "Seleccioná provincia y localidad.";
            }

            if (medico.IdEspecialidad_M <= 0)
            {
                return "Seleccioná una especialidad.";
            }

            if (!Regex.IsMatch(
                medico.Email_Per, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Ingresá un correo válido.";
            }

            bool tieneNumero = false;

            foreach (char caracter in medico.Telefono_Per)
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

            if (medico.Horarios_M == null || medico.Horarios_M.Count == 0)
            {
                return "Agregá al menos un día y horario de atención.";
            }

            return "";
        }
        public bool DarDeBajaMedico(int idMedico)
        {
            if (idMedico <= 0)
            {
                return false;
            }

            return datos.DarDeBajaMedico(idMedico) > 0;
        }
    }
}