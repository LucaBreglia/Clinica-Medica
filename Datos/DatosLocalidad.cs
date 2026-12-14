using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DatosLocalidad
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerLocalidadPorProvincia(int idProvincia)
        {
            string consulta =
                "SELECT idLocalidad_L, nombreLocalidad_L " +
                "FROM Localidades " +
                "WHERE idProvincia_L = " + idProvincia + " " +
                "ORDER BY nombreLocalidad_L";
            return acceso.ObtenerTabla("Localidades", consulta);
        }
    }
}
