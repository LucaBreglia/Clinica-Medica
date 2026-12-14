using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioHorarioMedico
    {
        DatosHorarioMedico datosHorario = new DatosHorarioMedico();

        public DataTable ListarHorariosPorMedico(int idMedico)
        {
            if (idMedico <= 0)
                throw new Exception("El médico seleccionado no es válido.");

            return datosHorario.ObtenerHorariosPorMedico(idMedico);
        }

        public bool AgregarHorario(HorarioMedico horario)
        {
            if (horario.idMedico_M <= 0)
                throw new Exception("Debe especificar un médico válido.");

            if (string.IsNullOrWhiteSpace(horario.diaSemana_HM))
                throw new Exception("Debe seleccionar un día de la semana.");

            if (horario.horaHasta_HM <= horario.horaDesde_HM)
                throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");

            if (datosHorario.ExisteHorarioDia(horario.idMedico_M, horario.diaSemana_HM))
                throw new Exception("El médico ya tiene un horario asignado para el día " + horario.diaSemana_HM + ".");

            return datosHorario.AgregarHorario(horario) > 0;
        }

        public bool EliminarHorario(int idHorarioMedico)
        {
            if (idHorarioMedico <= 0)
                throw new Exception("El horario seleccionado no es válido.");

            return datosHorario.EliminarHorario(idHorarioMedico) > 0;
        }
    }
}
