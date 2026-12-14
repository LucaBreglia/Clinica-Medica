using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DatosPaciente
    {
        AccesoDatos acceso = new AccesoDatos();

        private string consultaListado =
            "SELECT Pacientes.idPaciente_P AS IdPaciente, " +
            "Persona.dni_Per AS DNI, Persona.nombre_Per AS Nombre, " +
            "Persona.apellido_Per AS Apellido, Persona.telefono_Per AS Telefono, " +
            "Persona.correoElectronico_Per AS Correo, Pacientes.estado_P AS Estado " +
            "FROM Pacientes INNER JOIN Persona " +
            "ON Pacientes.idPaciente_P = Persona.idPersona_Per ";

        public DataTable ObtenerPacientes()
        {
            return BuscarPacientes("", -1);
        }

        public DataTable BuscarPacientes(string texto, int estado)
        {
            string consulta = consultaListado +
                "WHERE (Persona.dni_Per LIKE @Busqueda " +
                "OR Persona.nombre_Per LIKE @Busqueda " +
                "OR Persona.apellido_Per LIKE @Busqueda) " +
                "AND (@Estado = -1 OR Pacientes.estado_P = @Estado) " +
                "ORDER BY Persona.apellido_Per, Persona.nombre_Per, Pacientes.idPaciente_P";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@Busqueda", "%" + texto + "%");
                comando.Parameters.AddWithValue("@Estado", estado);

                return acceso.ObtenerTabla("Pacientes", comando);
            }
        }

        public DataTable ObtenerPaciente(int idPaciente)
        {
            string consulta =
                "SELECT Persona.*, Pacientes.idPaciente_P, Pacientes.estado_P, " +
                "Localidades.idProvincia_L " +
                "FROM Pacientes INNER JOIN Persona " +
                "ON Pacientes.idPaciente_P = Persona.idPersona_Per " +
                "INNER JOIN Localidades " +
                "ON Persona.idLocalidad_Per = Localidades.idLocalidad_L " +
                "WHERE Pacientes.idPaciente_P = @IdPaciente";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@IdPaciente", idPaciente);

                return acceso.ObtenerTabla("Paciente", comando);
            }
        }

        public bool ExisteDniOCorreo(Paciente paciente)
        {
            string consulta =
                "SELECT idPersona_Per FROM Persona " +
                "WHERE idPersona_Per <> @IdPaciente " +
                "AND (dni_Per = @Dni OR correoElectronico_Per = @Correo)";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@IdPaciente", paciente.IdPaciente_P);
                comando.Parameters.AddWithValue("@Dni", paciente.Dni_Per);
                comando.Parameters.AddWithValue("@Correo", paciente.Email_Per);

                return acceso.ObtenerTabla("Repetidos", comando).Rows.Count > 0;
            }
        }

        public int AgregarPaciente(Paciente paciente)
        {
            string consulta =
                "SET NOCOUNT OFF; " +
                "INSERT INTO Persona " +
                "(dni_Per, nombre_Per, apellido_Per, sexo_Per, nacionalidad_Per, " +
                "fechaNacimiento_Per, direccion_Per, idLocalidad_Per, " +
                "correoElectronico_Per, telefono_Per) " +
                "SELECT @Dni, @Nombre, @Apellido, @Sexo, @Nacionalidad, @Fecha, " +
                "@Direccion, @Localidad, @Correo, @Telefono; " +
                "INSERT INTO Pacientes (idPaciente_P, estado_P) " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT), @Estado;";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                AgregarParametros(comando, paciente);

                return acceso.EjecutarTransaccion(comando, 2);
            }
        }

        public int ModificarPaciente(Paciente paciente)
        {
            string consulta =
                "SET NOCOUNT OFF; " +
                "UPDATE Persona SET dni_Per = @Dni, nombre_Per = @Nombre, " +
                "apellido_Per = @Apellido, sexo_Per = @Sexo, " +
                "nacionalidad_Per = @Nacionalidad, fechaNacimiento_Per = @Fecha, " +
                "direccion_Per = @Direccion, idLocalidad_Per = @Localidad, " +
                "correoElectronico_Per = @Correo, telefono_Per = @Telefono " +
                "WHERE idPersona_Per = @IdPaciente; " +
                "UPDATE Pacientes SET estado_P = @Estado " +
                "WHERE idPaciente_P = @IdPaciente;";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                AgregarParametros(comando, paciente);

                return acceso.EjecutarTransaccion(comando, 2);
            }
        }

        private void AgregarParametros(SqlCommand comando, Paciente paciente)
        {
            comando.Parameters.AddWithValue("@IdPaciente", paciente.IdPaciente_P);
            comando.Parameters.AddWithValue("@Dni", paciente.Dni_Per);
            comando.Parameters.AddWithValue("@Nombre", paciente.Nombre_Per);
            comando.Parameters.AddWithValue("@Apellido", paciente.Apellido_Per);
            comando.Parameters.AddWithValue("@Sexo", paciente.Sexo_Per);
            comando.Parameters.AddWithValue("@Nacionalidad", paciente.Nacionalidad_Per);
            comando.Parameters.AddWithValue("@Fecha", paciente.FechaNacimiento_Per.Date);
            comando.Parameters.AddWithValue("@Direccion", paciente.Direccion_Per);
            comando.Parameters.AddWithValue("@Localidad", paciente.IdLocalidad_Per);
            comando.Parameters.AddWithValue("@Correo", paciente.Email_Per);
            comando.Parameters.AddWithValue("@Telefono", paciente.Telefono_Per);
            comando.Parameters.AddWithValue("@Estado", paciente.Estado_P);
        }

        public int DarDeBajaPaciente(int idPaciente)
        {
            string consulta =
                "UPDATE Pacientes SET estado_P = 0 " +
                "WHERE idPaciente_P = " + idPaciente +
                " AND estado_P = 1";

            return acceso.EjecutarConsulta(consulta);
        }
    }
}