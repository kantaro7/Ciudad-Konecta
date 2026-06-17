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
using Microsoft.Maps.MapControl.WPF;
using Microsoft.Maps.MapControl.WPF.Design;
using System.Text.RegularExpressions;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: LUIS GOMEZ
     @Versión:1
     @Fecha:09/10/2015
     @Descripcion: CREACIÓN DE VENTANA EMERGENTE PARA AGREGAR UNA SUCURSAL A UNA NUEVA EMPRESA.
     */
    /// <summary>
    /// Interaction logic for vwNuevaSucursalpop.xaml
    /// </summary>
    public partial class vwNuevaSucursalpop : Window
    {
        // Constantes
        const string formatoCoord = @"\-?(\d{2,})(,\d{2,})$";
        const string kyMap = "AnPGRpZYcyR8HKJ0yUoVoC-IRsus-JLAom3Oqr8lmYzkeRxCwNDWMPokeowAEo2X";
        // Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        LocationConverter locConverter = new LocationConverter();
        Pushpin pin = new Pushpin();
        Location coord = new Location();

        public vwNuevaSucursalpop()
        {
            InitializeComponent();
            _Principal.ucCargando.Visibility = Visibility.Visible;

            CargarCombos();
            var _CP = MapSucursal.CredentialsProvider as ApplicationIdCredentialsProvider;
            if (string.IsNullOrEmpty(_CP.ApplicationId)) _CP.ApplicationId = kyMap;
        }
        public event RoutedEventHandler AgregarEventHandler;
        private void btnAgregarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (txtBoxNombreSucursal.Text != string.Empty && cmbCiudad.SelectedValue != null && MapSucursal.Children.Contains(pin))
            {
                if (AgregarEventHandler !=null)
                {
                    AgregarEventHandler(sender, e);
                }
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
            Close();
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
