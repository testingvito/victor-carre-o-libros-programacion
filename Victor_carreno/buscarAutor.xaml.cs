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
    /// Lógica de interacción para buscarAutor.xaml
    /// </summary>
    public partial class buscarAutor : Window
    {
        private static buscarAutor instance;

        private buscarAutor()
        {
            InitializeComponent();
        }
        public static buscarAutor Instace()
        {
            if (instance == null)
                instance = new buscarAutor();
            return instance;
        }


        private void btnBuscar_Click(object sender, RoutedEventArgs e)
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
                autores a2=a.buscaAutor(a);
                if (a2 == null)
                {
                    MessageBox.Show("El autor no se encuentra ");
                }
                else
                {
                    lblApellidoC.Content = a2.Apellido;
                    lblNombreC.Content = a2.Nombre;
                    lblNacionalidadC.Content = a2.Nacionalidad;
                }

            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }
    }
}
