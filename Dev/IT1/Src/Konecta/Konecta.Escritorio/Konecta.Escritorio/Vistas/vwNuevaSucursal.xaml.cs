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
using Microsoft.Maps.MapControl.WPF;
using Microsoft.Maps.MapControl.WPF.Design;
using System.Text.RegularExpressions;


namespace PruebasKonecta.Vistas
{
    /*
     CREADO
     @Autor: LUIS GOMEZ
     @Versión:1
     @Fecha:28/09/2015
     @Descripcion: CREACIÓN DE VENTANA PARA AGREGAR UNA NUEVA SUCURSAL A UNA EMPRESAS EXISTENTES.
     */

    /// <summary>
    /// Interaction logic for vwNuevaSucursal.xaml
    /// </summary>
    public partial class vwNuevaSucursal : Page
    {
        // Constantes
        const string formatoCoord = @"\-?(\d{2,})(,\d{2,})$";
        const string kyMap = "AnPGRpZYcyR8HKJ0yUoVoC-IRsus-JLAom3Oqr8lmYzkeRxCwNDWMPokeowAEo2X";

        // Variables

        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;
        LocationConverter locConverter = new LocationConverter();
        Pushpin pin = new Pushpin();
        Location coord = new Location();
        long _CodEmpresa = 0;

        public vwNuevaSucursal(long pCodEmpresa)
        {
            InitializeComponent();
            _Principal.ucCargando.Visibility = Visibility.Visible;

            CargarCombos();
            _CodEmpresa = pCodEmpresa;
            var _CP = MapSucursal.CredentialsProvider as ApplicationIdCredentialsProvider;
            if (string.IsNullOrEmpty(_CP.ApplicationId)) _CP.ApplicationId = kyMap;
        }

        private void btnAgregarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (txtBoxNombreSucursal.Text != string.Empty && cmbCiudad.SelectedValue != null && MapSucursal.Children.Contains(pin))
            {
                _Principal.ucCargando.Visibility = Visibility.Visible;
                AgregarSucursal();
            }
            else
            {
                MessageBox.Show("Por favor ingrese toda la información solicitada para agregar una sucursal", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = string.Empty;
            tb.GotFocus -= TextBox_GotFocus;
        }

        private void btnCancelarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (_CodEmpresa != 0)
            {
                NavigationService navegacion = NavigationService.GetNavigationService(this);
                vwDetalleEmpresa pagina = new vwDetalleEmpresa(_CodEmpresa);
                navegacion.Navigate(pagina);
            }
        }

        private void AgregarSucursal()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocios = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
            sucursal.Ciudad = new Konecta.Modelo.Ciudad();
            sucursal.Ciudad.Codigo = int.Parse(cmbCiudad.SelectedValue.ToString());
            sucursal.CodFormato = 1;
            sucursal.Descripcion = txtBoxNombreSucursal.Text;
            sucursal.Latitud = decimal.Parse(pin.Location.Latitude.ToString());
            sucursal.Longitud = decimal.Parse(pin.Location.Longitude.ToString());
            
            if (_CodEmpresa!=0)
            {
                reglaNegocios.InsertarSucursal(sucursal, _CodEmpresa);

                _Principal.ucCargando.Visibility = Visibility.Collapsed;
                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService navegacion = NavigationService.GetNavigationService(this);
                vwDetalleEmpresa pagina = new vwDetalleEmpresa(_CodEmpresa);
                navegacion.Navigate(pagina);
            }

        }

        private void CargarCombos()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            List<Konecta.Modelo.Ciudad> listaCiudad = reglaNegocio.ObtenerListaCiudad();
            cmbCiudad.DisplayMemberPath = "Descripcion";
            cmbCiudad.SelectedValuePath = "Codigo";
            cmbCiudad.ItemsSource = listaCiudad;

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private void AddPunteroMap_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (MapSucursal.Children.Contains(pin))
            {
                MapSucursal.Children.Remove(pin);
                Point mousePosition = e.GetPosition((UIElement)sender);
                Location pinLocation = MapSucursal.ViewportPointToLocation(mousePosition);
                pin.Location = pinLocation;
            }
            else
            {
                Point mousePosition = e.GetPosition((UIElement)sender);
                Location pinLocation = MapSucursal.ViewportPointToLocation(mousePosition);
                pin.Location = pinLocation;
            }
            pin.ToolTip = pin.Location;
            MapSucursal.Children.Add(pin);
            CargarCoordenadas();
        }

        public void CargarCoordenadas()
        {
            txtLatSucursal.Text = pin.Location.Latitude.ToString();
            txtLonSucursal.Text = pin.Location.Longitude.ToString();
        }
        private bool ValidarElemento(string pCondicion, string pContenido)
        {
            Regex formato = new Regex(pCondicion);
            if (formato.IsMatch(pContenido)) return true;
            else return false;
        }
        private void btnCargarCoordenadas_Click(object sender, RoutedEventArgs e)
        {
            if (txtLatSucursal.Text != string.Empty && txtLonSucursal.Text != string.Empty)
            {
                if (ValidarElemento(formatoCoord, txtLatSucursal.Text) && ValidarElemento(formatoCoord, txtLonSucursal.Text))
                {
                    MapSucursal.Children.Remove(pin);
                    coord.Latitude = double.Parse(txtLatSucursal.Text.ToString());
                    coord.Longitude = double.Parse(txtLonSucursal.Text.ToString());
                    pin.Location = coord;
                    pin.ToolTip = pin.Location;
                    MapSucursal.Children.Add(pin);
                }
                else
                {
                    MessageBox.Show("Los datos ingresados no son válidos. Formato válido: 10,9566267205 o -63,8495571648", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Por favor ingrese las coordenadas de la sucursal", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
