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
    /// Lógica de interacción para modificarAutor.xaml
    /// </summary>
    public partial class modificarAutor : Window
    {
        private static modificarAutor instance;

        private modificarAutor()
        {
            InitializeComponent();
        }
        public static modificarAutor Instance()
        {
            if (instance == null)
                instance = new modificarAutor();
            return instance;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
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
                autores a2 = a.buscaAutor(a);
                if (a2 == null)
                {
                    MessageBox.Show("El autor no se encuentra en los registros");
                }
                else
                {
                    txtApellido.Text= a2.Apellido;
                    txtNombre.Text = a2.Nombre;
                    txtNacionalidad.Text= a2.Nacionalidad;
                }

            }
        }

        private void btnModificar_Click(object sender, RoutedEventArgs e)
        {
            string id = txtId.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string nacionalidad = txtNacionalidad.Text.Trim();
            if (id.Equals("") || id == null || nombre.Equals("") || nombre == null || apellido.Equals("") || apellido == null || nacionalidad.Equals("") || nacionalidad == null)
            {
                MessageBox.Show("Debe llenar todos los campos");
            }
            else
            {
                autores a = new autores();
                a.Id = id;
                a.Nombre = nombre;
                a.Apellido = apellido;
                a.Nacionalidad = nacionalidad;
                if (a.modificaAutor(a))
                {
                    MessageBox.Show("Autor Modificardo");
                }
                else
                {
                    MessageBox.Show("Error al modificar");
                }
                
            }
        }

    }
}
