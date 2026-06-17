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

namespace PruebasKonecta.Vistas
{
    /*
     CREADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:1
     @Fecha:06/10/2014
     @Descripcion: CREACIÓN DE VENTANA PARA SELECCIONAR EL ORIGEN DE LA DATA PARA UN NUEVO BENEFICIO, A PARTIR DE CERO O DE UNA SOLICITUD PREVIAMENTE CREADA.
                   SI SE SELECCIONA A PARTIR DE UNA SOLICITUD, PERMITE SELECCIONAR LA EMPRESA Y LA SOLICITUD A REALIZAR. TAMBIÉN CARGA LOS DATOS DE LA SOLICITUD
                   EN EL FORMULARIO PARA CREARLA.
    */

    /// <summary>
    /// Interaction logic for vwOrigenBeneficio.xaml
    /// </summary>
    public partial class vwOrigenBeneficio : Page
    {
        public vwOrigenBeneficio()
        {
            InitializeComponent();
        }

        private void btnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            if (rbSolicitud.IsChecked == false && rbBlanco.IsChecked == false)
            {
                MessageBox.Show("Debe seleccionar una opción para continuar", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if (rbSolicitud.IsChecked == true && listSolicitudes.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una solicitud para continuar", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    if (rbSolicitud.IsChecked == true && listSolicitudes.SelectedValue != null)
                    {
                        CargarNuevoBeneficio();
                    }
                    else
                    {
                        CargarNuevoBeneficio();
                    }
                }
            }
        }   

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwBeneficios pagina = new vwBeneficios();
            navegacion.Navigate(pagina);
        }

        private void rbSolicitud_Checked(object sender, RoutedEventArgs e)
        {
            tbBuscarSolicitud.Visibility = Visibility.Visible;
            tbEmpresa.Visibility = Visibility.Visible;
            tbSolicitudes.Visibility = Visibility.Visible;
            cmbEmpresa.Visibility = Visibility.Visible;
            listSolicitudes.Visibility = Visibility.Visible;
            CargarEmpresas();
        }

        private void cmbEmpresa_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbEmpresa.SelectedValue != null)
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                int codEmpresa = int.Parse(cmbEmpresa.SelectedValue.ToString());
                List<Konecta.Modelo.SolicitudBeneficio> listaSolicitudes = reglaNegocio.ObtenerSolicitudBeneficio(0, codEmpresa, string.Empty, 10, 0);
                listSolicitudes.ItemsSource = listaSolicitudes;
            }
        }

        private void rbBlanco_Checked(object sender, RoutedEventArgs e)
        {
            tbBuscarSolicitud.Visibility = Visibility.Hidden;
            tbEmpresa.Visibility = Visibility.Hidden;
            tbSolicitudes.Visibility = Visibility.Hidden;
            cmbEmpresa.Visibility = Visibility.Hidden;
            listSolicitudes.Visibility = Visibility.Hidden;
            cmbEmpresa.ItemsSource = null;
            listSolicitudes.ItemsSource = null;
        }

        private void CargarNuevoBeneficio()
        {
            Konecta.Modelo.SolicitudBeneficio solicitudBeneficio = null;
            if (listSolicitudes.SelectedValue != null)
            {
                Konecta.Modelo.SolicitudBeneficio solBeneficio = listSolicitudes.SelectedItem as Konecta.Modelo.SolicitudBeneficio;


                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                solBeneficio.lKonectado = reglaNegocio.ObtenerKonectadosSolicitud(solBeneficio.Codigo);
                solicitudBeneficio = solBeneficio;
            }
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwNuevoBeneficio pagina = new vwNuevoBeneficio(solicitudBeneficio);
            navegacion.Navigate(pagina);
        }

        private void CargarEmpresas()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.Empresa> listaEmpresasActivas = reglaNegocio.ObtenerListaEmpresasActivas();
            cmbEmpresa.DisplayMemberPath = "Descripcion";
            cmbEmpresa.SelectedValuePath = "Codigo";
            cmbEmpresa.ItemsSource = listaEmpresasActivas;
        }

    }
}
