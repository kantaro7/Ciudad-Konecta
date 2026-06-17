using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konecta.Escritorio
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

        void OpenNavWindow(object sender, RoutedEventArgs args)
        {
            //new TestNavigationWindow().Visibility = Visibility.Visible;


            //Contenedor.Navigate(new Page1());
        }

        //void OpenNavWindow(object opcion)
        //{
        //    //new TestNavigationWindow().Visibility = Visibility.Visible;
        //    //new Uri(opcion.ToString()


        //    //Contenedor.Navigate(new Page1());
        //}

        //private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        //{
            
        //}

        private void OpcInformacionGeneral_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Contenedor.Navigate(new vwInformacionGeneral());
        }

        private void OpcPatrones_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Contenedor.Navigate(new vwPatronConsumo());
        }

        private void OpcPromociones_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Contenedor.Navigate(new vwBeneficios());
        }

        //private void Border_MouseLeftButtonDown_1(object sender, MouseButtonEventArgs e)
        //{
        //    //Contenedor.Navigate(new Page2());
        //}

        //private void Border_MouseLeftButtonDown_2(object sender, MouseButtonEventArgs e)
        //{

        //}

    }
}
