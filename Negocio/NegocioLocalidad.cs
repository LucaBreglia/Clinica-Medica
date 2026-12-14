using Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioLocalidad
    {
        DatosLocalidad datos = new DatosLocalidad();

        public DataTable ObtenerLocalidadPorProvincia(int idProvincia)
        {
            return datos.ObtenerLocalidadPorProvincia(idProvincia);
        }
    }
}