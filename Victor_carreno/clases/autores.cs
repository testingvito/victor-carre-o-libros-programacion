using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace Victor_carreno.clases
{
    class autores
    {
        private string id;

        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string apellido;

        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        private string nacionalidad;

        public string Nacionalidad
        {
            get { return nacionalidad; }
            set { nacionalidad = value; }
        }

        public autores() { }
        public autores(string id, string nombre, string apellido, string nacionalidad)
        {
            this.id = id;
            this.nombre = nombre;
            this.apellido = apellido;
            this.nacionalidad = nacionalidad;
        }

        public bool insertaAutor(autores a)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "INSERT INTO autores VALUES ('" +a.id+ "','" +a.nombre+ "','" +a.apellido+ "','"+a.nacionalidad+"')";
                comando.Connection = con.usaConexion();
                if (comando.ExecuteNonQuery() > 0)
                {
                    con.cierraConexion();
                    return true;
                }
                else
                {
                    con.cierraConexion();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public autores buscaAutor(autores a)
        {
            Conexion con = Conexion.Instance();
            autores a2 = null;
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = con.usaConexion();
                comando.CommandText = "SELECT * FROM autores WHERE id='" + a.id + "'";
                SqlDataReader reader = comando.ExecuteReader();
                while (reader.Read())
                {
                    a2 = new autores();
                    a2.id= reader[0].ToString();
                    a2.nombre = reader[1].ToString();
                    a2.apellido= reader[2].ToString();
                    a2.nacionalidad = reader[3].ToString();
                }
                con.cierraConexion();
            }
            return a2;
        }

        public bool EliminaAutor(autores a)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "DELETE FROM autores WHERE id='" + a.id + "'";
                comando.Connection = con.usaConexion();
                if (comando.ExecuteNonQuery() > 0)
                {
                    con.cierraConexion();
                    return true;
                }
                else
                {
                    con.cierraConexion();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool modificaAutor(autores a)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "UPDATE autores SET nombre='" + a.nombre + "',apellido='" + a.apellido + "',nacionalidad='" + a.nacionalidad + "' WHERE id='" + a.id + "'";
                comando.Connection = con.usaConexion();
                if (comando.ExecuteNonQuery() > 0)
                {
                    con.cierraConexion();
                    return true;
                }
                else
                {
                    con.cierraConexion();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public List<autores> buscarTodos()
        {
            List<autores> lista = new List<autores>();
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "SELECT * FROM autores";
                comando.Connection = con.usaConexion();
                SqlDataReader reader = comando.ExecuteReader();
                while (reader.Read())
                {
                    autores a = new autores();
                    a.Id = reader[0].ToString();
                    a.Nombre = reader[1].ToString();
                    a.Apellido = reader[2].ToString();
                    a.Nacionalidad = reader[3].ToString();
                    lista.Add(a);
                }
            }
            return lista;
        }

    }

}
