using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace modelos
{
    public class conexion
    {
        private static string servidor = "ROBERTH";
        private static string BaseDeDatos = "crud";

        public static SqlConnection conectar()
        {
            string cadena= 
                $"Data Source={servidor}; " +
                $"initial Catalog={BaseDeDatos};" +
                $" integrated Security= true;";

            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }


    }
}
