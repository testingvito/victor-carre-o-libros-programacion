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
    /// Lógica de interacción para eliminarAutor.xaml
    /// </summary>
    public partial class eliminarAutor : Window
    {
        private static eliminarAutor instance;

        private eliminarAutor()
        {
            InitializeComponent();
        }
        public static eliminarAutor Instance()
        {
            if (instance == null)
                instance = new eliminarAutor();
            return instance;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            string id = txtId.Text.Trim();

            if (id.Equals("") || id == null)
            {
                MessageBox.Show("Debe ingresar ID");
            }
            else
            {
                autores a = new autores();
                a.Id = id;
                autores a2 = a.buscaAutor(a);
                if (a2 == null)
                {
                    MessageBox.Show("El autor no se encuentra en los registros");
                }
                else
                {
                    if (a.EliminaAutor(a))
                    {
                        MessageBox.Show("Autor Eliminado");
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
