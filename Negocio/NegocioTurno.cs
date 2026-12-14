using Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Negocio
{
    public class NegocioTurno
    {
        DatosTurno datosTurno = new DatosTurno();

        public DataTable ListarTurnos()
        {
            return datosTurno.ObtenerTablaTurnos();
        }

        public DataTable ListarTurnosPorMedico(int idMedico)
        {
            return datosTurno.ObtenerTurnosPorMedico(idMedico);
        }

        public bool CancelarTurno(int idTurno)
        {
            if (idTurno <= 0) throw new Exception("El turno seleccionado no es valido.");

            return datosTurno.CancelarTurno(idTurno) > 0;
        }

        private string ObtenerDiaSemana(DateTime fecha)
        {
            string[] dias =
            {
              "Domingo", "Lunes", "Martes", "Miercoles",
              "Jueves", "Viernes", "Sabado"
             };

            return dias[(int)fecha.DayOfWeek];
        }


        public DataTable ObtenerHorariosDisponibles(int idMedico, DateTime fecha)
        {
            DataTable disponibles = new DataTable();

            disponibles.Columns.Add("Hora", typeof(TimeSpan));
            disponibles.Columns.Add("Horario", typeof(string));

            if (idMedico <= 0 || fecha.Date < DateTime.Today)
                return disponibles;

            string dia = ObtenerDiaSemana(fecha);

            DataTable atencion =
                datosTurno.ObtenerHorariosAtencion(idMedico, dia);

            DataTable ocupados =
                datosTurno.ObtenerTurnosDelDia(idMedico, fecha);

            TimeSpan duracion = TimeSpan.FromHours(1);

            foreach (DataRow fila in atencion.Rows)
            {
                TimeSpan desde = (TimeSpan)fila["horaDesde_HM"];
                TimeSpan hasta = (TimeSpan)fila["horaHasta_HM"];

                for (TimeSpan hora = desde; hora + duracion <= hasta;
                    hora = hora + duracion)
                {
                    bool ocupado = false;

                    foreach (DataRow reserva in ocupados.Rows)
                    {
                        TimeSpan inicio = (TimeSpan)reserva["horaTurno_T"];

                        if (hora < inicio + duracion &&
                            hora + duracion > inicio)
                        {
                            ocupado = true;
                            break;
                        }
                    }

                    if (!ocupado && fecha.Date.Add(hora) > DateTime.Now)
                    {
                        string texto =
                            hora.ToString(@"hh\:mm") + " a " +
                            (hora + duracion).ToString(@"hh\:mm");

                        disponibles.Rows.Add(hora, texto);
                    }
                }
            }

            return disponibles;
        }

        public bool AsignarTurno(Turno turno, int idEspecialidad, out string mensaje)
        {
            mensaje = "";

            if (turno == null)
            {
                mensaje = "El turno no es válido.";
                return false;
            }

            if (idEspecialidad <= 0 ||
                turno.idMedico_T <= 0 ||
                turno.idPaciente_T <= 0)
            {
                mensaje = "Seleccioná especialidad, médico y paciente.";
                return false;
            }

            if (turno.horaTurno_T < TimeSpan.Zero ||
                turno.horaTurno_T >= TimeSpan.FromHours(24))
            {
                mensaje = "Seleccioná un horario válido.";
                return false;
            }

            if (turno.fechaTurno_T.Date.Add(turno.horaTurno_T) <= DateTime.Now)
            {
                mensaje = "El turno debe tener una fecha y hora futuras.";
                return false;
            }

            DataTable disponibles =
                ObtenerHorariosDisponibles(turno.idMedico_T, turno.fechaTurno_T);

            bool encontrado = false;

            foreach (DataRow fila in disponibles.Rows)
            {
                if ((TimeSpan)fila["Hora"] == turno.horaTurno_T)
                {
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                mensaje = "El horario elegido no está disponible.";
                return false;
            }

            string dia = ObtenerDiaSemana(turno.fechaTurno_T);

            if (datosTurno.AgregarTurno(turno, idEspecialidad, dia) != 1)
            {
                mensaje = "No se pudo asignar. Revisá que el médico, el paciente " +
                    "y el horario sigan disponibles.";

                return false;
            }

            mensaje = "Turno asignado correctamente.";
            return true;
        }

        public DataTable ObtenerTurnosPorMedico(int idMedico)
        {
            return datosTurno.ObtenerTurnosPorMedico(idMedico);
        }

        public DataTable BuscarTurnosPorMedico(
            int idMedico,
            string busqueda,
            string fecha,
            string estado)
        {
            return datosTurno.BuscarTurnosPorMedico(idMedico, busqueda, fecha, estado);
        }

        public DataTable BuscarTurnosDelUsuario( int idUsuario, string busqueda, string fecha, string estado)
        {
            int idMedico =
                datosTurno.ObtenerIdMedicoPorUsuario(idUsuario);

            return datosTurno.BuscarTurnosPorMedico(
                idMedico, busqueda, fecha, estado);
        }

        public DataTable ObtenerTurnoPorId(int idTurno, int idUsuario)
        {
            return datosTurno.ObtenerTurnoPorId(idTurno, idUsuario);
        }

        public bool AtenderTurno(int idTurno, int idUsuario, string estado, string observaciones)
        {
            if (idTurno <= 0 || idUsuario <= 0 || string.IsNullOrWhiteSpace(estado))
            {
                return false;
            }

            int filas = datosTurno.ActualizarAtencionTurno(idTurno, idUsuario, estado, observaciones);
            return filas == 1;
        }

    }
}
