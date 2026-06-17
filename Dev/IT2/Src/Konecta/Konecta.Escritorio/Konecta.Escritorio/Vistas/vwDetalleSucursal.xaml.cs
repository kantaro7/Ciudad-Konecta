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
     @Fecha:29/09/2015
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LOS DETALLES DE LAS SUCURSALES. EN ESTA VENTANA SE MUESTRAN LOS DATOS DE LA SUCURSAL SELECCIONADA
     */
    /// <summary>
    /// Interaction logic for vwDetalleSucursal.xaml
    /// </summary>
    public partial class vwDetalleSucursal : Page
    {
        // Constantes
        const string formatoCoord = @"\-?(\d{2,})(,\d{2,})$";
        const string kyMap = "AnPGRpZYcyR8HKJ0yUoVoC-IRsus-JLAom3Oqr8lmYzkeRxCwNDWMPokeowAEo2X";

        // Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        LocationConverter locConverter = new LocationConverter();
        Pushpin pin = new Pushpin();
        Location coord = new Location();

        public Konecta.Modelo.Sucursal sucursal = null;

        int _CodigoSucursal = 0;
        long _CodEmpresa = 0;
        public vwDetalleSucursal(long pCodigoEmpresa, int pCodigoSucursal)
        {
            InitializeComponent();

            _Principal.ucCargando.Visibility = Visibility.Visible;

            _CodigoSucursal = pCodigoSucursal;
            _CodEmpresa = pCodigoEmpresa;
            
            CargarSucursal();

            var _CP = MapSucursal.CredentialsProvider as ApplicationIdCredentialsProvider;
            if (string.IsNullOrEmpty(_CP.ApplicationId)) _CP.ApplicationId = kyMap;
        }

        private void btnCancelarSucursal_Click(object sender, RoutedEventArgs e)
        {
            Salir();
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

        private void btnActualizarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (txtBoxNombreSucursal.Text != null && MapSucursal.Children.Contains(pin))
            {
                ActualizarSucursal();
            }
            else
            {
                MessageBox.Show("Por favor ingrese toda la información solicitada para Actualizar la sucursal", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        public async void CargarSucursal()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<Konecta.Modelo.Sucursal> funcion = new Func<Konecta.Modelo.Sucursal>(() => reglaNegocio.ObtenerSucursal(int.Parse(_CodigoSucursal.ToString())));
            sucursal = await Task.Run<Konecta.Modelo.Sucursal>(funcion);

            List<Konecta.Modelo.Ciudad> listaCiudad = reglaNegocio.ObtenerListaCiudad();
            cmbCiudad.DisplayMemberPath = "Descripcion";
            cmbCiudad.SelectedValuePath = "Codigo";
            cmbCiudad.ItemsSource = listaCiudad;

            cmbCiudad.SelectedValue = sucursal.Ciudad.Codigo;

            cmbFormatoTienda.Items.Add("Formato Universal");

            cmbFormatoTienda.SelectedIndex = 0;

            txtBoxNombreSucursal.Text = sucursal.Descripcion;

            if (sucursal.EsActiva) rdbIndActiva.IsChecked = true;
            else rdbIndInactiva.IsChecked = true;

            coord.Latitude = double.Parse(sucursal.Latitud.ToString());
            coord.Longitude = double.Parse(sucursal.Longitud.ToString());

            pin.Location = coord;

            pin.ToolTip = pin.Location.Latitude+" , "+pin.Location.Longitude;

            MapSucursal.Children.Add(pin);
            MapSucursal.Center = coord;

            CargarCoordenadas();

            _Principal.ucCargando.Visibility = Visibility.Collapsed;

        }

        public void ActualizarSucursal()
        {
            MessageBoxResult result = MessageBox.Show("Está seguro que desea aplicar los cambios?", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();
                sucursal.Codigo = _CodigoSucursal;
                sucursal.Descripcion = txtBoxNombreSucursal.Text;
                sucursal.Ciudad = new Konecta.Modelo.Ciudad();
                sucursal.Ciudad.Codigo = int.Parse(cmbCiudad.SelectedValue.ToString());
                sucursal.CodFormato = 1;
                if (rdbIndActiva.IsChecked.Value) sucursal.EsActiva = true;
                else sucursal.EsActiva = false;
                sucursal.Latitud = decimal.Parse(pin.Location.Latitude.ToString());
                sucursal.Longitud = decimal.Parse(pin.Location.Longitude.ToString());


                reglaNegocio.ActualizarSucursal(sucursal);
                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                Salir();
            }
        }

        private async void Salir()
        {
            await Task.WhenAll();
            _Principal.ucCargando.Visibility = Visibility.Collapsed;

            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwDetalleEmpresa pagina = new vwDetalleEmpresa(_CodEmpresa);
            navegacion.Navigate(pagina);
        }

        public void CargarCoordenadas()
        {
            txtLatSucursal.Text = Convert.ToDouble(pin.Location.Latitude).ToString();
            txtLonSucursal.Text = Convert.ToDecimal(pin.Location.Longitude).ToString();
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
                    pin.ToolTip = pin.Location.Latitude + " , " + pin.Location.Longitude;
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

        private void rdbIndActiva_Check(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
