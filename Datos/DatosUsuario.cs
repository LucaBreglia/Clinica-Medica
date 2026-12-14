using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Datos
{
    public class DatosUsuario
    {
        AccesoDatos acceso = new AccesoDatos();

        public DataTable ObtenerUsuarios(string nombre, string contraseña)
        {
            string userLimpio = nombre.Replace("'", "''");
            string contraLimpia = contraseña.Replace("'", "''");

            string consulta =
                "SELECT idUsuario_U, nombreUsuario_U, contraseña_U, rol_U, estado_U " +
                "FROM Usuarios " +
                "WHERE nombreUsuario_U = '" + userLimpio + "'" +
                " AND contraseña_U = '" + contraLimpia + "'" +
                " AND estado_U = 1";

            return acceso.ObtenerTabla("Usuarios", consulta);

        }

        public Usuario ValidarUsuario(string nombre, string contraseña)
        {
            DataTable table = ObtenerUsuarios(nombre, contraseña);

            if(table.Rows.Count > 0)
            {
                DataRow fila = table.Rows[0];
                Usuario usuario = new Usuario
                {
                    idUsuario_U = Convert.ToInt32(fila["idUsuario_U"]),
                    nombreUsuario_U = fila["nombreUsuario_U"].ToString(),
                    contraseña_U = fila["contraseña_U"].ToString(),
                    rol_U = fila["rol_U"].ToString(),
                    estado_U = Convert.ToBoolean(fila["estado_U"])
                };
                return usuario;
            }
            return null;
        }
    }
}
