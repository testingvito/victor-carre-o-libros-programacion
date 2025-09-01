using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Victor_carreno.clases;
namespace Victor_carreno
{
    /// <summary>
    /// Lógica de interacción para modificarLibro.xaml
    /// </summary>
    public partial class modificarLibro : Window
    {
        private static modificarLibro instance;

        private modificarLibro()
        {
            InitializeComponent();
        }
        public static modificarLibro Instance()
        {
            if (instance == null)
                instance = new modificarLibro();
            return instance;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string isbn = txtIsbn.Text.Trim();

            if (isbn.Equals("") || isbn == null)
            {
                MessageBox.Show("Debe ingresar isbn");
            }
            else
            {
                libros l = new libros();
                l.Isbn = isbn;
                libros l2 = l.buscaLibro(l);
                if (l2 == null)
                {
                    MessageBox.Show("El isbn no se encuentra en los registros");
                }
                else
                {
                    txtAutor.Text = l2.Autor;
                    txtNombre.Text = l2.Nombre;
                }
            }
        }

        private void btnModificar_Click(object sender, RoutedEventArgs e)
        {
            string isbn = txtIsbn.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string autor = txtAutor.Text.Trim();
            if (isbn.Equals("") || isbn == null || nombre.Equals("") || nombre == null || autor.Equals("") || autor == null)
            {
                MessageBox.Show("Debe llenar todos los campos");
            }
            else
            {
                libros l = new libros(isbn, nombre, autor);
                libros l2 = l.buscaLibro(l);

                if (l2 == null)
                {
                    MessageBox.Show("El libro no existe");
                }
                else
                {
                   if(l.modificarLibro(l))
                   {
                       MessageBox.Show("Libro modificado exitosamente");
                   }
                   else
                   {
                       MessageBox.Show("Error al modificar el libro");
                   }

                }
            }
        }
    }
}
