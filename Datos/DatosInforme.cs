using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DatosInforme
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerAsistenciaPorPeriodo(string fechaDesde, string fechaHasta)
        {
            string consulta =
                "SELECT T.idTurno_T, " +
                "CONVERT(VARCHAR(10), T.fechaTurno_T, 103) AS Fecha, " +
                "LEFT(CONVERT(VARCHAR(8), T.horaTurno_T, 108), 5) AS Hora, " +
                "PP.dni_Per AS DNI, " +
                "PP.nombre_Per AS Nombre, PP.apellido_Per AS Apellido, " +
                "E.descripcionEspecialidad_E AS Especialidad, " +
                "(PM.apellido_Per + ', ' + PM.nombre_Per) AS Medico, " +
                "T.estadoTurno_T AS Asistencia " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes Pac ON T.idPaciente_T = Pac.idPaciente_P " +
                "INNER JOIN Persona PP ON Pac.idPaciente_P = PP.idPersona_Per " +
                "INNER JOIN Medicos M ON T.idMedico_T = M.idMedico_M " +
                "INNER JOIN Persona PM ON M.idMedico_M = PM.idPersona_Per " +
                "INNER JOIN Especialidades E ON M.idEspecialidad_M = E.idEspecialidad_E " +
                "WHERE CONVERT(VARCHAR(10), T.fechaTurno_T, 23) >= @Desde " +
                "AND CONVERT(VARCHAR(10), T.fechaTurno_T, 23) <= @Hasta " +
                "AND T.estadoTurno_T IN ('Presente', 'Ausente') " +
                "ORDER BY T.fechaTurno_T ASC, T.horaTurno_T ASC";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@Desde", fechaDesde);
                cmd.Parameters.AddWithValue("@Hasta", fechaHasta);

                return acceso.ObtenerTabla("InformeAsistencia", cmd);
            }
        }

        public DataTable ObtenerTurnosPorEspecialidad(string fechaDesde, string fechaHasta)
        {
            string consulta =
                "SELECT E.descripcionEspecialidad_E AS Especialidad, " +
                "COUNT(T.idTurno_T) AS CantidadTurnos " +
                "FROM Turnos T " +
                "INNER JOIN Medicos M ON T.idMedico_T = M.idMedico_M " +
                "INNER JOIN Especialidades E ON M.idEspecialidad_M = E.idEspecialidad_E " +
                "WHERE CONVERT(VARCHAR(10), T.fechaTurno_T, 23) >= @Desde " +
                "AND CONVERT(VARCHAR(10), T.fechaTurno_T, 23) <= @Hasta " +
                "GROUP BY E.descripcionEspecialidad_E " +
                "ORDER BY CantidadTurnos DESC";

            using (SqlCommand cmd = new SqlCommand(consulta))
            {
                cmd.Parameters.AddWithValue("@Desde", fechaDesde);
                cmd.Parameters.AddWithValue("@Hasta", fechaHasta);

                return acceso.ObtenerTabla("InformeEspecialidad", cmd);
            }
        }



    }
}
