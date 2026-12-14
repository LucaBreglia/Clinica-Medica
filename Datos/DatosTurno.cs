using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using System.Data.SqlClient;

namespace Datos
{
    public class DatosTurno
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerTablaTurnos()
        {
            string consulta =
                "SELECT T.idTurno_T, T.fechaTurno_T, T.horaTurno_T, T.estadoTurno_T, observaciones_T, " +
                " PP.dni_Per AS DniPaciente, (PP.apellido_Per + ', ' + PP.nombre_Per) AS Paciente, " +
                "(PM.apellido_Per + ', ' + PM.nombre_Per) AS Medico, descripcionEspecialidad_E AS Especialidad " +
                "FROM Turnos T, Pacientes Pac, Persona PP, Medicos M, Persona PM, Especialidades E " +
                "WHERE T.idPaciente_T = Pac.idPaciente_P " +
                "AND Pac.idPaciente_P = PP.idPersona_Per " +
                "AND T.idMedico_T = M.idMedico_M " +
                "AND M.idMedico_M = PM.idPersona_Per " +
                "AND M.idEspecialidad_M = E.idEspecialidad_E " +
                "ORDER BY T.fechaTurno_T DESC, T.horaTurno_T ASC";

            return acceso.ObtenerTabla("Turnos", consulta);
        }

        public DataTable ObtenerTurnosPorMedico(int idMedico)
        {
            return BuscarTurnosPorMedico(idMedico, "", "", "");
        }

        public DataTable BuscarTurnosPorMedico(
            int idMedico,
            string busqueda,
            string fecha,
            string estado)
        {
            string consulta =
                "SELECT T.idTurno_T AS IdTurno, " +
                "T.fechaTurno_T AS Fecha, T.horaTurno_T AS Hora, " +
                "T.estadoTurno_T AS Estado, " +
                "ISNULL(T.observaciones_T, '') AS observaciones_T, " +
                "PP.dni_Per AS DNI, PP.nombre_Per AS Nombre, " +
                "PP.apellido_Per AS Apellido " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes Pac ON T.idPaciente_T = Pac.idPaciente_P " +
                "INNER JOIN Persona PP ON Pac.idPaciente_P = PP.idPersona_Per " +
                "WHERE T.idMedico_T = @IdMedico AND @IdMedico > 0 " +
                "AND (@Busqueda = '' OR PP.dni_Per LIKE @Busqueda " +
                "     OR PP.nombre_Per LIKE @Busqueda " +
                "     OR PP.apellido_Per LIKE @Busqueda) " +
                "AND (@Fecha = '' OR CONVERT(VARCHAR(10), T.fechaTurno_T, 23) = @Fecha) " +
                "AND (@Estado = '' OR T.estadoTurno_T = @Estado) " +
                "ORDER BY T.fechaTurno_T ASC, T.horaTurno_T ASC";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@IdMedico", idMedico);
                cmd.Parameters.AddWithValue("@Busqueda",
                    string.IsNullOrWhiteSpace(busqueda) ? "" : "%" + busqueda.Trim() + "%");
                cmd.Parameters.AddWithValue("@Fecha", fecha ?? "");
                cmd.Parameters.AddWithValue("@Estado", estado ?? "");

                return acceso.ObtenerTabla("TurnosMedico", cmd);
            }
        }


        public int CancelarTurno(int idTurno)
        {
            string consulta =
                "UPDATE Turnos SET estadoTurno_T = 'Cancelado' WHERE idTurno_T = " + idTurno;
            return acceso.EjecutarConsulta(consulta);
        }

        public DataTable ObtenerHorariosAtencion(int idMedico, string dia)
        {
            string consulta =
                 "SELECT H.horaDesde_HM, H.horaHasta_HM " +
                 "FROM HorariosMedicos H INNER JOIN Medicos M " +
                 "ON H.idMedico_HM = M.idMedico_M " +
                 "WHERE M.idMedico_M = @Medico AND M.estado_M = 1 " +
                 "AND H.estado_HM = 1 AND H.diaSemana_HM = @Dia " +
                  "ORDER BY H.horaDesde_HM";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@Medico", idMedico);
                comando.Parameters.AddWithValue("@Dia", dia);

                return acceso.ObtenerTabla("HorariosAtencion", comando);
            }
        }

        public DataTable ObtenerTurnosDelDia(int idMedico, DateTime fecha)
        {
            string consulta =
                "SELECT horaTurno_T FROM Turnos " +
                "WHERE idMedico_T = @Medico AND fechaTurno_T = @Fecha";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@Medico", idMedico);
                comando.Parameters.AddWithValue("@Fecha", fecha.Date);

                return acceso.ObtenerTabla("TurnosDelDia", comando);
            }
        }

        public int AgregarTurno(Turno turno, int idEspecialidad, string dia)
        {
            string consulta =
                "SET NOCOUNT OFF; " +

                "INSERT INTO Turnos " +
                "(idPaciente_T, idMedico_T, fechaTurno_T, horaTurno_T, " +
                "estadoTurno_T, observaciones_T) " +

                "SELECT @Paciente, @Medico, @Fecha, @Hora, 'Pendiente', NULL " +

                "WHERE EXISTS (SELECT 1 FROM Pacientes " +
                "WHERE idPaciente_P = @Paciente AND estado_P = 1) " +

                "AND EXISTS (SELECT 1 FROM Medicos " +
                "WHERE idMedico_M = @Medico AND estado_M = 1 " +
                "AND idEspecialidad_M = @Especialidad) " +

                "AND EXISTS (SELECT 1 FROM HorariosMedicos " +
                "WHERE idMedico_HM = @Medico AND estado_HM = 1 " +
                "AND diaSemana_HM = @Dia " +
                "AND horaDesde_HM <= @Hora AND horaHasta_HM >= @Fin) " +

                "AND NOT EXISTS (SELECT 1 FROM Turnos " +
                "WHERE idMedico_T = @Medico AND fechaTurno_T = @Fecha " +
                "AND horaTurno_T < @Fin " +
                "AND DATEADD(HOUR, 1, CAST(horaTurno_T AS DATETIME)) " +
                "> CAST(@Hora AS DATETIME));";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@Paciente", turno.idPaciente_T);
                comando.Parameters.AddWithValue("@Medico", turno.idMedico_T);
                comando.Parameters.AddWithValue("@Fecha", turno.fechaTurno_T.Date);
                comando.Parameters.AddWithValue("@Hora", turno.horaTurno_T);

                comando.Parameters.AddWithValue("@Fin", turno.horaTurno_T + TimeSpan.FromHours(1));

                comando.Parameters.AddWithValue("@Especialidad", idEspecialidad);
                comando.Parameters.AddWithValue("@Dia", dia);

                return acceso.EjecutarTransaccion(comando, 1);
            }
        }

        public int ObtenerIdMedicoPorUsuario(int idUsuario)
        {
            string consulta =
                "SELECT M.idMedico_M " +
                "FROM Usuarios U INNER JOIN Medicos M " +
                "ON U.idPersona_U = M.idMedico_M " +
                "WHERE U.idUsuario_U = @Usuario " +
                "AND U.rol_U = 'medico' AND U.estado_U = 1 " +
                "AND M.estado_M = 1";

            using (SqlCommand comando = new SqlCommand(consulta))
            {
                comando.Parameters.AddWithValue("@Usuario", idUsuario);

                DataTable tabla =
                    acceso.ObtenerTabla("MedicoDelUsuario", comando);

                if (tabla.Rows.Count == 0)
                    return 0;

                return Convert.ToInt32(tabla.Rows[0]["idMedico_M"]);
            }
        }

        public DataTable ObtenerTurnoPorId(int idTurno, int idUsuario)
        {
            string consulta =
                "SELECT T.idTurno_T AS IdTurno, " +
                "PP.dni_Per AS DNI, " +
                "PP.nombre_Per AS Nombre, " +
                "PP.apellido_Per AS Apellido, " +
                "T.fechaTurno_T AS Fecha, " +
                "T.horaTurno_T AS Hora, " +
                "T.estadoTurno_T AS Estado, " +
                "ISNULL(T.observaciones_T, '') AS Observaciones " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes Pac ON T.idPaciente_T = Pac.idPaciente_P " +
                "INNER JOIN Persona PP ON Pac.idPaciente_P = PP.idPersona_Per " +
                "INNER JOIN Usuarios U ON T.idMedico_T = U.idPersona_U " +
                "WHERE T.idTurno_T = @IdTurno AND U.idUsuario_U = @IdUsuario";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@IdTurno", idTurno);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                return acceso.ObtenerTabla("TurnoDetalle", cmd);
            }
        }

        public int ActualizarAtencionTurno(int idTurno, int idUsuario, string estado, string observaciones)
        {
            if (observaciones == null)
            {
                observaciones = "";
            }

            string consulta =
                "SET NOCOUNT OFF; " +
                "UPDATE T " +
                "SET T.estadoTurno_T = @Estado, T.observaciones_T = @Observaciones " +
                "FROM Turnos T " +
                "INNER JOIN Usuarios U ON T.idMedico_T = U.idPersona_U " +
                "WHERE T.idTurno_T = @IdTurno AND U.idUsuario_U = @IdUsuario";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@IdTurno", idTurno);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@Observaciones", observaciones);

                return acceso.EjecutarTransaccion(cmd, 1);
            }
        }
    }
}
