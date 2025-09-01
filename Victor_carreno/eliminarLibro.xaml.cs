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
    /// Lógica de interacción para eliminarLibro.xaml
    /// </summary>
    public partial class eliminarLibro : Window
    {
        private static eliminarLibro instance;

        private eliminarLibro()
        {
            InitializeComponent();
        }
        public static eliminarLibro Instance()
        {
            if (instance == null)
                instance = new eliminarLibro();
            return instance;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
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
                    if (l.eliminaLibro(l))
                    {
                        MessageBox.Show("El libro a sido eliminado");
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar");
                    }
                }

            }
        }

    }
}
