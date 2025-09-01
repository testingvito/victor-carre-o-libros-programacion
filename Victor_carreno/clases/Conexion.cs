using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
namespace Victor_carreno.clases
{
    class Conexion
    {
        public static Conexion instance;
        private SqlConnection con;

        private Conexion()
        {
            con=new SqlConnection();
            con.ConnectionString="Data Source=NB-COREI5; Initial Catalog=libreria; Integrated Security=true;";
        }

        public static Conexion Instance()
        {
            if (instance == null)
                instance = new Conexion();
            return instance;
        }

        public SqlConnection usaConexion()
        {
            return con;
        }

        public void cierraConexion()
        {
            instance = null;
        }
        public bool abreConexion()
        {
            try
            {
                con.Open();
                return true;
            }
            catch (SqlException ex)
            {
                return false;
            }
        }



    }
}
