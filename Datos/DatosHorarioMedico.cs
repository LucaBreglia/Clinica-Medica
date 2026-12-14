using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


namespace Datos
{
    public class DatosHorarioMedico
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerHorariosPorMedico(int idMedico)
        {
            string consulta =
                "SELECT idHorario_HM, idMedico_HM, diaSemana_HM, " +
                "horaDesde_HM, horaHasta_HM " +
                "FROM HorariosMedicos " +
                "WHERE idMedico_HM = " + idMedico +
                " AND estado_HM = 1 " +
                "ORDER BY idHorario_HM";

            return acceso.ObtenerTabla("HorariosMedico", consulta);
        }

        public bool ExisteHorarioDia(int idMedico, string diaSemana)
        {
            string dia = diaSemana.Replace("'", "''");

            string consulta =
                "SELECT idHorario_HM FROM HorariosMedicos " +
                "WHERE idMedico_HM = " + idMedico +
                " AND diaSemana_HM = '" + dia + "'" +
                " AND estado_HM = 1";

            DataTable tabla = acceso.ObtenerTabla("Horarios", consulta);

            return tabla.Rows.Count > 0;
        }

        public int AgregarHorario(HorarioMedico horario)
        {
            string dia = horario.diaSemana_HM.Replace("'", "''");
            string desde = horario.horaDesde_HM.ToString(@"hh\:mm\:ss");
            string hasta = horario.horaHasta_HM.ToString(@"hh\:mm\:ss");

            string consulta =
                "INSERT INTO HorariosMedicos " +
                "(idMedico_HM, diaSemana_HM, horaDesde_HM, horaHasta_HM) " +
                "SELECT " + horario.idMedico_M +
                ", '" + dia + "', '" + desde + "', '" + hasta + "' " +
                "WHERE EXISTS " +
                "(SELECT 1 FROM Medicos " +
                "WHERE idMedico_M = " + horario.idMedico_M + ") " +
                "AND NOT EXISTS " +
                "(SELECT 1 FROM HorariosMedicos " +
                "WHERE idMedico_HM = " + horario.idMedico_M +
                " AND diaSemana_HM = '" + dia + "'" +
                " AND estado_HM = 1)";

            return acceso.EjecutarConsulta(consulta);
        }

        public int EliminarHorario(int idHorarioMedico)
        {
            string consulta =
                "UPDATE HorariosMedicos SET estado_HM = 0 " +
                "WHERE idHorario_HM = " + idHorarioMedico +
                " AND estado_HM = 1";

            return acceso.EjecutarConsulta(consulta);
        }
    }
}