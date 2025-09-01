using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace Victor_carreno.clases
{
    class libros
    {
        private string isbn;

        public string Isbn
        {
            get { return isbn; }
            set { isbn = value; }
        }
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string autor;

        public string Autor
        {
            get { return autor; }
            set { autor = value; }
        }
        public libros() { }
        public libros(string isbn, string nombre, string autor)
        {
            this.isbn = isbn;
            this.nombre = nombre;
            this.autor = autor;
        }

        public bool insertaLibro(libros l)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "INSERT INTO libros VALUES ('" + l.isbn + "','" + l.nombre + "','" + l.autor + "')";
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

        public libros buscaLibro(libros l)
        {
            Conexion con = Conexion.Instance();
            libros l2 = null;
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = con.usaConexion();
                comando.CommandText = "SELECT * FROM libros WHERE isbn='" + l.isbn + "'";
                SqlDataReader reader=comando.ExecuteReader();
                while (reader.Read())
                {
                    l2 = new libros();
                    l2.isbn = reader[0].ToString();
                    l2.nombre = reader[1].ToString();
                    l2.autor = reader[2].ToString();
                }
                con.cierraConexion();
            }
            return l2;
        }

        public bool eliminaLibro(libros l)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "DELETE FROM libros WHERE isbn='" + l.isbn + "'";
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

        public bool modificarLibro(libros l)
        {
            Conexion con = Conexion.Instance();
            if (con.abreConexion())
            {
                SqlCommand comando = new SqlCommand();
                comando.CommandText = "UPDATE libros SET nombre='" + l.nombre + "',autor = '" + l.autor + "' WHERE isbn='" + l.isbn + "'";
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


    }
}
