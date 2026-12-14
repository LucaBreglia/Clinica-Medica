using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class AccesoDatos
    {
        private string cadenaConexion = "Data Source=localhost\\sqlexpress;Initial Catalog=ClinicaMedica;Integrated Security=True";

        private SqlConnection ObtenerConexion()
        {
            SqlConnection sqlConnection = new SqlConnection(cadenaConexion);
            sqlConnection.Open();
            return sqlConnection;
        }

        private SqlDataAdapter ObtenerAdapter(string consultaSQL, SqlConnection sqlConnection)
        {
            SqlDataAdapter dataAdapter;

            dataAdapter = new SqlDataAdapter(consultaSQL, sqlConnection);

            return dataAdapter;
        }

        public DataTable ObtenerTabla(string nombreTabla, string consultaSQL)
        {
            DataTable dataTable = new DataTable(nombreTabla);
            using (SqlConnection sqlConnection = ObtenerConexion())
            {
                SqlDataAdapter adapter = ObtenerAdapter(consultaSQL, sqlConnection);
                adapter.Fill(dataTable);
            }
            return dataTable;
        }

        public int EjecutarConsulta(string consultaSQL)
        {
            int filasAfectadas = 0;
            using (SqlConnection connection = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(consultaSQL, connection);
                filasAfectadas = cmd.ExecuteNonQuery();
            }
            return filasAfectadas;
        }

        public DataTable ObtenerTabla(string nombreTabla, SqlCommand comando)
        {
            DataTable tabla = new DataTable(nombreTabla);

            using (SqlConnection conexion = ObtenerConexion())
            {
                comando.Connection = conexion;

                using (SqlDataAdapter adapter = new SqlDataAdapter(comando))
                {
                    adapter.Fill(tabla);
                }
            }

            return tabla;
        }

        public int EjecutarTransaccion(SqlCommand comando, int filasEsperadas)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                comando.Connection = conexion;
                comando.Transaction = transaccion;

                int filas = comando.ExecuteNonQuery();

                if (filas != filasEsperadas)
                {
                    transaccion.Rollback();
                    return 0;
                }

                transaccion.Commit();
                return filas;
            }
        }

    }
}
