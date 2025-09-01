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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Victor_carreno
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            agregarLibro al = agregarLibro.Instace();
            al.Show();
            al.Focus();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            buscarLibro bl = buscarLibro.Instace();
            bl.Show();
            bl.Focus();
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            agregarAutor au = agregarAutor.Instance();
            au.Show();
            au.Focus();
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            buscarAutor ba = buscarAutor.Instace();
            ba.Show();
            ba.Focus();
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            modificarLibro ml = modificarLibro.Instance();
            ml.Show();
            ml.Focus();
        }

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            eliminarLibro el = eliminarLibro.Instance();
            el.Show();
            el.Focus();
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            modificarAutor ma = modificarAutor.Instance();
            ma.Show();
            ma.Focus();
        }

        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            eliminarAutor ea = eliminarAutor.Instance();
            ea.Show();
            ea.Focus();
        }

        private void MenuItem_Click_8(object sender, RoutedEventArgs e)
        {

        }

        private void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            MostrarTodos mt = new MostrarTodos();
            mt.Show();
            mt.Focus();
        }
    }
}
