using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DatosProvincia
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerProvincias()
        {
            string consulta =
                "SELECT idProvincia_Prov, nombreProvincia_Prov " +
                "FROM Provincias " +
                "ORDER BY nombreProvincia_Prov";
            return acceso.ObtenerTabla("Provincias", consulta);
        }
    }
}
