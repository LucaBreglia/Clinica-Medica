using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DatosEspecialidad
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerEspecialidades()
        {
            string consulta =
                "SELECT idEspecialidad_E, descripcionEspecialidad_E " +
                "FROM Especialidades " +
                "ORDER BY descripcionEspecialidad_E";
            return acceso.ObtenerTabla("Especialidades", consulta);
        }
    }
}
