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
    /// Lógica de interacción para agregarAutor.xaml
    /// </summary>
    public partial class agregarAutor : Window
    {
        private static agregarAutor instance;

        private agregarAutor()
        {
            InitializeComponent();
        }

        public static agregarAutor Instance()
        {
            if (instance == null)
                instance = new agregarAutor();
            return instance;
        }

        private void btnInsertar_Click(object sender, RoutedEventArgs e)
        {
            string id = txtId.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string nacionalidad = txtNacionalidad.Text.Trim();
            if (id.Equals("") || id == null || nombre.Equals("") || nombre == null || apellido.Equals("") || apellido== null||nacionalidad.Equals("")||nacionalidad==null)
            {
                MessageBox.Show("Debe llenar todos los campos");
            }
            else
            {
                autores a= new autores(id, nombre, apellido,nacionalidad);
                autores a2 = a.buscaAutor(a);

                if (a2 == null)
                {
                    a.insertaAutor(a);
                    MessageBox.Show("Autor Ingresado correctamente");
                }
                else
                {
                    MessageBox.Show("El Autor ingresado ya existe en los registros");
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            instance = null;
        }
    }
}
