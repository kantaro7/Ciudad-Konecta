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

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA CONTENEDORA PARA LAS PÁGINAS DE LA APLICACIÓN. NAVEGACIÓN ENTRE LAS DIFERENTES VISTAS DISPONIBLES.        
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:03/10/2014
     @Descripcion: RECONOCIMIENTO DEL USUARIO ACTUAL. ACCESO A CAMBIO DE CONTRASEÑA. CERRAR SESIÓN.
    */

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        //Variables
        public static Konecta.Modelo.Usuario _Usuario = null;

        public MainWindow(Konecta.Modelo.Usuario pUsuario)
        {
            InitializeComponent();
            //tbUsuario.Text = pUsuario.UserName;
            _Usuario = pUsuario;
            mnUsuario.Header = pUsuario.UserName;
        }

        //void OpenNavWindow(object sender, RoutedEventArgs args)
        //{
        //    //new TestNavigationWindow().Visibility = Visibility.Visible;


        //    //Contenedor.Navigate(new Page1());
        //}

        //void OpenNavWindow(object opcion)
        //{
        //    //new TestNavigationWindow().Visibility = Visibility.Visible;
        //    //new Uri(opcion.ToString()


        //    //Contenedor.Navigate(new Page1());
        //}

        //private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        //{
            
        //}

        private void opcReportes_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Reportes";
            frContenedor.Navigate(new PruebasKonecta.Vistas.vwReportes());
        }

        private void OpcInformacionGeneral_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Información General";
            frContenedor.Navigate(new vwInformacionGeneral());
        }

        private void OpcPatrones_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Patrones de Consumo";
            frContenedor.Navigate(new vwPatronConsumo());
        }

        private void OpcPromociones_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Beneficios";
            frContenedor.Navigate(new vwBeneficios());
        }


        private void OpcConfiguracion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Configuración";
            frContenedor.Navigate(new vwConfiguracion());
        }

        private void lkCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cerrar sesión?", "PREGUNTA", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Ingresar ingresar = new Ingresar();
                ingresar.Show();
                this.Close();
            }
            else {
                return;
            }
        }

        private void mnCambioContrasena_Click(object sender, RoutedEventArgs e)
        {
            CambioContrasena cambio = new CambioContrasena(_Usuario);
            cambio.ShowDialog();
        }

        private void OpcMaestroEmpresa_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            tbSeccion.Text = "Maestro Empresa";
            frContenedor.Navigate(new Vistas.vwEmpresas());
        }

        private void OpcAdminMaestro_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        { 
            tbSeccion.Text = "Admin. Maestro";
            frContenedor.Navigate(new Vistas.vwAdminMaestro());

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
