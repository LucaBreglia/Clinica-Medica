using Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioInforme
    {
        DatosInforme datos = new DatosInforme();

        public bool ValidarFechas(string fechaDesde, string fechaHasta, out string mensajeError)
        {
            mensajeError = "";

            if (string.IsNullOrWhiteSpace(fechaDesde) || string.IsNullOrWhiteSpace(fechaHasta))
            {
                mensajeError = "Debe seleccionar las fechas Desde y Hasta.";
                return false;
            }

            DateTime desde;
            DateTime hasta;

            if (!DateTime.TryParse(fechaDesde, out desde) || !DateTime.TryParse(fechaHasta, out hasta))
            {
                mensajeError = "El formato de las fechas no es válido.";
                return false;
            }

            if (desde > hasta)
            {
                mensajeError = "La fecha Desde no puede ser mayor que la fecha Hasta.";
                return false;
            }

            return true;
        }
        public DataTable ObtenerAsistencia(string fechaDesde, string fechaHasta)
        {
            return datos.ObtenerAsistenciaPorPeriodo(fechaDesde, fechaHasta);
        }
        public DataTable ObtenerPorEspecialidad(string fechaDesde, string fechaHasta)
        {
            DataTable tabla = datos.ObtenerTurnosPorEspecialidad(fechaDesde, fechaHasta);
            tabla.Columns.Add("Porcentaje", typeof(string));

            int totalTurnos = 0;
            foreach (DataRow fila in tabla.Rows)
            {
                totalTurnos += Convert.ToInt32(fila["CantidadTurnos"]);
            }

            foreach (DataRow fila in tabla.Rows)
            {
                int cantidad = Convert.ToInt32(fila["CantidadTurnos"]);
                double porcentaje = 0;

                if (totalTurnos > 0)
                {
                    porcentaje = Math.Round((cantidad * 100.0) / totalTurnos, 2);
                }

                fila["Porcentaje"] = porcentaje + "%";
            }

            return tabla;
        }

        public int ContarAsistencias(DataTable tabla, string estado)
        {
            int cantidad = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                if (fila["Asistencia"].ToString() == estado)
                    cantidad++;
            }

            return cantidad;
        }

        public double CalcularPorcentaje(int cantidad, int total)
        {
            if (total == 0)
                return 0;

            return Math.Round(cantidad * 100.0 / total, 2);
        }

        public int ObtenerTotalTurnos(DataTable tabla)
        {
            int total = 0;

            foreach (DataRow fila in tabla.Rows)
            {
                total += Convert.ToInt32(fila["CantidadTurnos"]);
            }

            return total;
        }

    }
}
