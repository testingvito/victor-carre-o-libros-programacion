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
    /// Lógica de interacción para agregarLibro.xaml
    /// </summary>
    public partial class agregarLibro : Window
    {
        private static agregarLibro instance;

        private agregarLibro()
        {
            InitializeComponent();
        }
        public static agregarLibro Instace()
        {
            if (instance == null)
                instance = new agregarLibro();
            return instance;
        }

        private void btnInsertar_Click(object sender, RoutedEventArgs e)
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
                    l.insertaLibro(l);
                    MessageBox.Show("Libro Ingresado correctamente");
                }
                else
                {
                    MessageBox.Show("El isbn ingresado ya existe en los registros");
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }
    }
}
