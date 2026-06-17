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
     @Fecha:02/10/2014
     @Descripcion: VENTANA CREADA PARA LA MODIFICACIÓN DE LA CONTRASEÑA POR PARTE DEL USUARIO.
    */

    /// <summary>
    /// Interaction logic for CambioContrasena.xaml
    /// </summary>
    public partial class CambioContrasena : Window
    {
        Konecta.Modelo.Usuario _Usuario = null;

        public CambioContrasena(Konecta.Modelo.Usuario pUsuario)
        {
            InitializeComponent();
            _Usuario = pUsuario;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            ucCargando.Visibility = Visibility.Visible;
            CambiarContrasenia();
        }

        private async void CambiarContrasenia()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                if ((txtContrasenaActual.Password != string.Empty) && (txtContrasenaNueva.Password != string.Empty) && (txtContrasenaRepeticion.Password != string.Empty))
                {
                    Func<bool> funcion = new Func<bool>(() => reglaNegocio.CambiarContrasenia(_Usuario, txtContrasenaNueva.Password, txtContrasenaActual.Password));
                    bool resultado = await Task.Run<bool>(funcion);
                    
                    MessageBox.Show("Contraseña cambiada exitosamente", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Debe ingresar todos los datos solicitados", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();               
                }
            }
            catch (Exception ex)
            {
               // MessageBox.Show("Error al cambiar contraseña. Verifique su contraseña actual", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                MessageBox.Show(ex.Message);
               return;
            }

        }

    }
}
