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
using System.Windows.Shapes;
using Konecta.Modelo;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:1
     @Fecha:30/09/2014
     @Descripcion: VENTANA PARA VERIFICACIÓN DE USUARIO Y SU ENTRADA AL SISTEMA.
    */

    /// <summary>
    /// Interaction logic for Ingresar.xaml
    /// </summary>
    public partial class Ingresar : Window
    {
        public Ingresar()
        {
            InitializeComponent();

            //WSHttpBinding binding = new WSHttpBinding();
            //binding.Name = "MyBinding";
            //binding.MaxReceivedMessageSize = Int64.MaxValue;
            txtUsuario.Focus(); 
             
        }
        
        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            ucCargando.Visibility = Visibility.Visible;
            IngresarUsuario();            
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {

            this.Close();
    
        }

        private async void IngresarUsuario()
        {
            try
            {
                Usuario usuario = await VerificarUsuario(txtUsuario.Text, txtContrasena.Password);
                if (usuario != null)
                {
                    MainWindow principal = new MainWindow(usuario);
                    principal.WindowState = System.Windows.WindowState.Maximized;
                    principal.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario incorrecto. Intente nuevamente", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        private async Task<Usuario> VerificarUsuario(string pUsuario, string pContrasena)
        {

            try
            {
                Func<Usuario> funcion = new Func<Usuario>(() => GetUsuario(pUsuario, pContrasena));
                Usuario resultado = await Task.Run<Usuario>(funcion);
                //Usuario Usuario = DataService.LoginUser(pUsuario, pContrasena);

                if (resultado != null)
                {
                    ucCargando.Visibility = Visibility.Collapsed;
                    return resultado;
                }
                else
                {
                    ucCargando.Visibility = Visibility.Collapsed;
                    return null;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                ucCargando.Visibility = Visibility.Collapsed;
                return null;
            }

        }
        
        private Usuario GetUsuario(string pUsuario, string pContrasena)
        {
            try
            {
                Konecta.ReglasNegocio.LogicaNegocio reglasNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                return reglasNegocio.LoginUser(pUsuario, pContrasena);

            }
            catch (Exception ex)
            {  
                return null;
            }
            
        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnIngresar.Focus();
            }
        }
    }
}
