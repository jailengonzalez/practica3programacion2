using System.Data;
using System.Data.SqlClient;

namespace Practica3
{
    public static class BaseDatos
    {
        private const string CadenaConexion = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Programacion.mdf;Integrated Security=True";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }

        public static DataTable EjecutarConsulta(string consulta, params SqlParameter[] parametros)
        {
            using (var conexion = ObtenerConexion())
            using (var comando = new SqlCommand(consulta, conexion))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);
                var tablaResultado = new DataTable();
                conexion.Open();
                using (var adaptador = new SqlDataAdapter(comando))
                    adaptador.Fill(tablaResultado);
                return tablaResultado;
            }
        }

        public static int EjecutarComando(string consulta, params SqlParameter[] parametros)
        {
            using (var conexion = ObtenerConexion())
            using (var comando = new SqlCommand(consulta, conexion))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }
    }
}
