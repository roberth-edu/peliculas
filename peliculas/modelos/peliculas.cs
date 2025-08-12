using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace modelos
{
    public class peliculas
    {
        private int id;
        private string nombre;
        private string director;
        private DateTime fechaLanzamiento;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Director { get => director; set => director = value; }
        public DateTime FechaLanzamiento { get => fechaLanzamiento; set => fechaLanzamiento = value; }

        public static DataTable CargarPeliculas()
        {
            SqlConnection con = conexion.conectar();
            string comando = "select *from pelicula;";
            SqlDataAdapter ad = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();

            ad.Fill(dt);

            return dt;
            
        }

        public bool agregarPelicula()
        {
            SqlConnection sqlConnection = conexion.conectar();
            string comando = @"insert into pelicula (nombre,director,fechaLanzamiento) values (@nombre,@director,@fecha)";
            SqlCommand command = new SqlCommand(comando, sqlConnection);
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@director", director);
            command.Parameters.AddWithValue("@fecha", fechaLanzamiento);

            if (command.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
            public bool eliminarPelicula(int id)
        {
            SqlConnection sqlConnection = conexion.conectar();
            string comando = @"delete from pelicula where id = @id";
            SqlCommand sql = new SqlCommand(comando, sqlConnection);
            sql.Parameters.AddWithValue("@id", id);

            if (sql.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool actualizarPeli()
        {
            SqlConnection sqlConnection = conexion.conectar();
            string comando = @"update pelicula set nombre=@nombre, director=@director, fechaLanzamiento=@fecha where id=@id";
            SqlCommand cmd = new SqlCommand(comando, sqlConnection);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@director", director);
            cmd.Parameters.AddWithValue("@fecha", fechaLanzamiento);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }



        }

        public static DataTable buscarPelicula(string termino)
        {
            SqlConnection sqlConnection = conexion.conectar();
            string comando = $"select nombre,director,fechaLanzamiento from pelicula where nombre like '%{termino}%';";
            SqlCommand cmd = new SqlCommand(comando, sqlConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
            

        }




    }

    
}
