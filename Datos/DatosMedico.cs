using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DatosMedico
    {
        AccesoDatos acceso = new AccesoDatos();

        private string consultaListado =
            "SELECT Medicos.idMedico_M AS IdMedico, " +
            "Medicos.legajo_M AS Legajo, " +
            "Persona.dni_Per AS DNI, " +
            "Persona.nombre_Per AS Nombre, " +
            "Persona.apellido_Per AS Apellido, " +
            "Especialidades.descripcionEspecialidad_E AS Especialidad, " +
            "Persona.telefono_Per AS Telefono, " +
            "Persona.correoElectronico_Per AS Correo, " +
            "ISNULL((" +
                "SELECT STRING_AGG(diaSemana_HM + ' ' + LEFT(horaDesde_HM, 5) + '-' + LEFT(horaHasta_HM, 5), ', ') " +
                "FROM HorariosMedicos " +
                "WHERE idMedico_HM = Medicos.idMedico_M AND estado_HM = 1" +
            "), 'Sin horarios') AS [Dias y horarios], " +
            "Medicos.estado_M AS Estado " +
            "FROM Medicos INNER JOIN Persona " +
            "ON Medicos.idMedico_M = Persona.idPersona_Per " +
            "INNER JOIN Especialidades " +
            "ON Medicos.idEspecialidad_M = Especialidades.idEspecialidad_E ";

        public DataTable ObtenerMedicos()
        {
            return BuscarMedicos("", 0, -1);
        }

        public DataTable ObtenerMedicosPorEspecialidad(int idEspecialidad)
        {
            return BuscarMedicos("", idEspecialidad, 1);
        }

    public DataTable BuscarMedicos(string texto, int idEspecialidad, int estado, string diaSemana = "")
    {
        string consulta = consultaListado +
            "WHERE (Persona.dni_Per LIKE @Busqueda " +
            "OR Persona.nombre_Per LIKE @Busqueda " +
            "OR Persona.apellido_Per LIKE @Busqueda " +
            "OR CAST(Medicos.legajo_M AS VARCHAR(20)) LIKE @Busqueda) " +
            "AND (@IdEspecialidad <= 0 OR Medicos.idEspecialidad_M = @IdEspecialidad) " +
            "AND (@Estado = -1 OR Medicos.estado_M = @Estado) " +
            "AND (@DiaSemana = '' OR EXISTS (" +
                "SELECT 1 FROM HorariosMedicos " +
                "WHERE HorariosMedicos.idMedico_HM = Medicos.idMedico_M " +
                "AND HorariosMedicos.diaSemana_HM = @DiaSemana " +
                "AND HorariosMedicos.estado_HM = 1)) " +
            "ORDER BY Persona.apellido_Per, Persona.nombre_Per, Medicos.idMedico_M";

        using (SqlCommand cmd = new SqlCommand(consulta))
        {
            cmd.Parameters.AddWithValue("@Busqueda", "%" + texto + "%");
            cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
            cmd.Parameters.AddWithValue("@Estado", estado);
            cmd.Parameters.AddWithValue("@DiaSemana", diaSemana);

            return acceso.ObtenerTabla("Medicos", cmd);
        }
    }

        public DataTable ObtenerMedico(int idMedico)
        {
            string consulta =
                "SELECT Persona.*, Medicos.idMedico_M, Medicos.legajo_M, " +
                "Medicos.idEspecialidad_M, Medicos.estado_M, " +
                "Localidades.idProvincia_L, Usuarios.idUsuario_U, Usuarios.nombreUsuario_U, Usuarios.contraseña_U " +
                "FROM Medicos INNER JOIN Persona " +
                "ON Medicos.idMedico_M = Persona.idPersona_Per " +
                "INNER JOIN Localidades " +
                "ON Persona.idLocalidad_Per = Localidades.idLocalidad_L " +
                "INNER JOIN Usuarios " +
                "ON Medicos.idMedico_M = Usuarios.idPersona_U " +
                "WHERE Medicos.idMedico_M = @IdMedico";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@IdMedico", idMedico);

                return acceso.ObtenerTabla("Medico", comando);
            }
        }

        public bool ExisteDniOCorreo(Medico medico)
        {
            string consulta =
                "SELECT idPersona_Per FROM Persona " +
                "WHERE idPersona_Per <> @IdMedico " +
                "AND (dni_Per = @Dni OR correoElectronico_Per = @Correo)";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@IdMedico", medico.IdPersona_Per);
                comando.Parameters.AddWithValue("@Dni", medico.Dni_Per);
                comando.Parameters.AddWithValue("@Correo", medico.Email_Per);

                return acceso.ObtenerTabla("RepetidosPersona", comando).Rows.Count > 0;
            }
        }

        public bool ExisteNombreUsuario(Medico medico)
        {
            string consulta =
                "SELECT idUsuario_U FROM Usuarios " +
                "WHERE idPersona_U <> @IdMedico " +
                "AND nombreUsuario_U = @NombreUsuario";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@IdMedico", medico.IdPersona_Per);
                comando.Parameters.AddWithValue("@NombreUsuario", medico.Usuario_M.nombreUsuario_U);

                return acceso.ObtenerTabla("RepetidosUsuario", comando).Rows.Count > 0;
            }
        }

        public int AgregarMedico(Medico medico)
        {
            string consulta =
                "SET NOCOUNT OFF; " +
                "DECLARE @NuevoIdMedico INT; " +
                "INSERT INTO Persona " +
                "(dni_Per, nombre_Per, apellido_Per, sexo_Per, nacionalidad_Per, " +
                "fechaNacimiento_Per, direccion_Per, idLocalidad_Per, " +
                "correoElectronico_Per, telefono_Per) " +
                "SELECT @Dni, @Nombre, @Apellido, @Sexo, @Nacionalidad, @Fecha, " +
                "@Direccion, @Localidad, @Correo, @Telefono; " +
                "SET @NuevoIdMedico = CAST(SCOPE_IDENTITY() AS INT); " +
                "INSERT INTO Usuarios (idPersona_U, nombreUsuario_U, contraseña_U, rol_U, estado_U) " +
                "SELECT @NuevoIdMedico, @NombreUsuario, @Contrasena, 'medico', @Estado; " +
                "INSERT INTO Medicos (idMedico_M, idEspecialidad_M, estado_M) " +
                "SELECT @NuevoIdMedico, @IdEspecialidad, @Estado; ";

            int cantidadHorarios = medico.Horarios_M != null ? medico.Horarios_M.Count : 0;

            using (SqlCommand cmd = new SqlCommand())
            {
                AgregarParametros(cmd, medico);

                for (int i = 0; i < cantidadHorarios; i++)
                {
                    consulta +=
                        "INSERT INTO HorariosMedicos (idMedico_HM, diaSemana_HM, horaDesde_HM, horaHasta_HM, estado_HM) " +
                        "SELECT @NuevoIdMedico, @Dia" + i + ", @Desde" + i + ", @Hasta" + i + ", 1; ";

                    cmd.Parameters.AddWithValue("@Dia" + i, medico.Horarios_M[i].diaSemana_HM);
                    cmd.Parameters.AddWithValue("@Desde" + i, medico.Horarios_M[i].horaDesde_HM);
                    cmd.Parameters.AddWithValue("@Hasta" + i, medico.Horarios_M[i].horaHasta_HM);
                }

                cmd.CommandText = consulta;

                return acceso.EjecutarTransaccion(cmd, 3 + cantidadHorarios);
            }
        }

        public int ModificarMedico(Medico medico)
        {
            DatosHorarioMedico datosHorario = new DatosHorarioMedico();

            int cantidadAnterior = datosHorario.ObtenerHorariosPorMedico(medico.IdPersona_Per).Rows.Count;

            string consulta =
                "SET NOCOUNT OFF; " +
                "UPDATE Persona SET dni_Per = @Dni, nombre_Per = @Nombre, " +
                "apellido_Per = @Apellido, sexo_Per = @Sexo, " +
                "nacionalidad_Per = @Nacionalidad, fechaNacimiento_Per = @Fecha, " +
                "direccion_Per = @Direccion, idLocalidad_Per = @Localidad, " +
                "correoElectronico_Per = @Correo, telefono_Per = @Telefono " +
                "WHERE idPersona_Per = @IdMedico; " +
                "UPDATE Usuarios SET nombreUsuario_U = @NombreUsuario, contraseña_U = @Contrasena, estado_U = @Estado " +
                "WHERE idPersona_U = @IdMedico; " +
                "UPDATE Medicos SET idEspecialidad_M = @IdEspecialidad, estado_M = @Estado " +
                "WHERE idMedico_M = @IdMedico; " +
                "UPDATE HorariosMedicos SET estado_HM = 0 " +
                "WHERE idMedico_HM = @IdMedico AND estado_HM = 1; ";

            using (SqlCommand cmd = new SqlCommand())
            {
                AgregarParametros(cmd, medico);

                for (int i = 0; i < medico.Horarios_M.Count; i++)
                {
                    consulta +=
                        "INSERT INTO HorariosMedicos " +
                        "(idMedico_HM, diaSemana_HM, horaDesde_HM, " +
                        "horaHasta_HM, estado_HM) " +
                        "SELECT @IdMedico, @Dia" + i +
                        ", @Desde" + i + ", @Hasta" + i + ", 1; ";

                    cmd.Parameters.AddWithValue(
                        "@Dia" + i, medico.Horarios_M[i].diaSemana_HM);

                    cmd.Parameters.AddWithValue(
                        "@Desde" + i, medico.Horarios_M[i].horaDesde_HM);

                    cmd.Parameters.AddWithValue(
                        "@Hasta" + i, medico.Horarios_M[i].horaHasta_HM);
                }
                cmd.CommandText = consulta;

                int filasEsperadas = 3 + cantidadAnterior + medico.Horarios_M.Count;

                return acceso.EjecutarTransaccion(cmd, filasEsperadas);

            }
        }

        private void AgregarParametros(SqlCommand comando, Medico medico)
        {
            comando.Parameters.AddWithValue("@IdMedico", medico.IdPersona_Per);
            comando.Parameters.AddWithValue("@Dni", medico.Dni_Per);
            comando.Parameters.AddWithValue("@Nombre", medico.Nombre_Per);
            comando.Parameters.AddWithValue("@Apellido", medico.Apellido_Per);
            comando.Parameters.AddWithValue("@Sexo", medico.Sexo_Per);
            comando.Parameters.AddWithValue("@Nacionalidad", medico.Nacionalidad_Per);
            comando.Parameters.AddWithValue("@Fecha", medico.FechaNacimiento_Per.Date);
            comando.Parameters.AddWithValue("@Direccion", medico.Direccion_Per);
            comando.Parameters.AddWithValue("@Localidad", medico.IdLocalidad_Per);
            comando.Parameters.AddWithValue("@Correo", medico.Email_Per);
            comando.Parameters.AddWithValue("@Telefono", medico.Telefono_Per);
            comando.Parameters.AddWithValue("@IdEspecialidad", medico.IdEspecialidad_M);
            comando.Parameters.AddWithValue("@Estado", medico.Estado_M);
            comando.Parameters.AddWithValue("@NombreUsuario", medico.Usuario_M.nombreUsuario_U);
            comando.Parameters.AddWithValue("@Contrasena", medico.Usuario_M.contraseña_U);
        }

        public int DarDeBajaMedico(int idMedico)
        {
            string consulta =
                "SET NOCOUNT OFF; " +
                "UPDATE Medicos SET estado_M = 0 WHERE idMedico_M = @IdMedico AND estado_M = 1; " +
                "UPDATE Usuarios SET estado_U = 0 WHERE idPersona_U = @IdMedico AND estado_U = 1;";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@IdMedico", idMedico);
                return acceso.EjecutarTransaccion(cmd, 2);
            }
        }
    }
}