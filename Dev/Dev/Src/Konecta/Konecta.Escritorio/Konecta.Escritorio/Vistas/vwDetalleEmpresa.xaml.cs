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
     @Fecha:09/10/2015
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LOS DETALLES DE LAS EMPRESAS. EN ESTA VENTANA SE MUESTRAN LOS DATOS DE LA EMPRESA SELECCIONADA, INCLUYENDO LAS SUCURSALES QUE POSEE
     */
    /// <summary>
    /// Interaction logic for vwDetalleEmpresa.xaml
    /// </summary>
    public partial class vwDetalleEmpresa : Page
    {
        // Constantes
        const string formatoRif = @"\b([jJ]){1}-(\d{8,})(-\d{1})$";
        const string formatoTlf = @"(^\+\d{13}$)|(\d{4}-(\d{7})$)";
        const string kyMap = "AnPGRpZYcyR8HKJ0yUoVoC-IRsus-JLAom3Oqr8lmYzkeRxCwNDWMPokeowAEo2X";
        // Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        long _CodigoEmpresa = 0;
        public Konecta.Modelo.Empresa empresa = null;

        public vwDetalleEmpresa(long pCodigoEmpresa)
        {
            InitializeComponent();

            _Principal.ucCargando.Visibility = Visibility.Visible;
            _CodigoEmpresa = pCodigoEmpresa;

            CargarEmpresa();

            var _CP = MapSucursales.CredentialsProvider as ApplicationIdCredentialsProvider;
            if (string.IsNullOrEmpty(_CP.ApplicationId)) _CP.ApplicationId = kyMap;           
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Salir();
        }

        private void btnGuardarEmpresa_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Está seguro que desea aplicar los cambios?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (ValidarElemento(formatoRif, txtBoxRif.Text))
                {
                    if (ValidarElemento(formatoTlf, txtBoxTelefono.Text))
                    {
                        _Principal.ucCargando.Visibility = Visibility.Visible;
                        Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                        empresa.Descripcion = txtBoxNombre.Text;
                        empresa.Direccion = txtBoxDireccion.Text;
                        empresa.Rif = txtBoxRif.Text;
                        empresa.Telefono = txtBoxTelefono.Text;
                        if (rdbIndActiva.IsChecked.Value) empresa.EsActiva = true;
                        else empresa.EsActiva = false;
                        empresa.Ramo = new Konecta.Modelo.CodigoDescripcion();
                        empresa.Ramo.Codigo = int.Parse(cmbTipoRamo.SelectedValue.ToString());

                        reglaNegocio.ActualizarEmpresa(empresa);
                        _Principal.ucCargando.Visibility = Visibility.Collapsed;
                        MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                        Salir();
                    }
                    else
                    {
                        MessageBox.Show("Formato válido para el Teléfono es: 0000-0000000 ó +5829500000000", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtBoxTelefono.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Formato válido para el Rif es: J-234234234-4", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBoxRif.Focus();
                }
            }
        }

        private void btnActualizarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (listSucursales.SelectedItem != null)
            {
                ActualizarSucursal();
            }
            else
            {
                MessageBox.Show("Seleccione una sucursal de la lista para actualizar", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAgregarSucursal_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwNuevaSucursal pagina = new vwNuevaSucursal(_CodigoEmpresa);
            navegacion.Navigate(pagina);
        }

        public async void CargarEmpresa()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<Konecta.Modelo.Empresa> funcion = new Func<Konecta.Modelo.Empresa>(() => reglaNegocio.ObtenerEmpresa(int.Parse(_CodigoEmpresa.ToString())));
            empresa = await Task.Run<Konecta.Modelo.Empresa>(funcion);

            List<Konecta.Modelo.Ramo> listaRamo = reglaNegocio.ObtenerListaRamoEmpresa(0, "");
            cmbTipoRamo.DisplayMemberPath = "Descripcion";
            cmbTipoRamo.SelectedValuePath = "Codigo";
            cmbTipoRamo.ItemsSource = listaRamo;

            cmbTipoRamo.SelectedValue = empresa.Ramo.Codigo;

            if (empresa.EsActiva) rdbIndActiva.IsChecked = true;
            else rdbIndInactiva.IsChecked = true;

            txtBoxNombre.Text = empresa.Descripcion;
            txtBoxDireccion.Text = empresa.Direccion;
            txtBoxRif.Text = empresa.Rif;
            txtBoxTelefono.Text = empresa.Telefono;

            Func<List<Konecta.Modelo.Sucursal>> funcion3 = new Func<List<Konecta.Modelo.Sucursal>>(() => reglaNegocio.ObtenerSucursalesEmpresa(int.Parse(_CodigoEmpresa.ToString())));
            empresa.Sucursales = await Task.Run<List<Konecta.Modelo.Sucursal>>(funcion3);

            Binding myBinding = new Binding();
            //set binding parameters if necessary
            myBinding.Source = empresa.Sucursales;
            listSucursales.SetBinding(ItemsControl.ItemsSourceProperty, myBinding);
            listSucursales.DisplayMemberPath = "Descripcion";
            listSucursales.SelectedValuePath = "Codigo";

            
            var i = 0;
            try
            {
                foreach (Konecta.Modelo.Sucursal sucursal in empresa.Sucursales)
                {
                    Pushpin pin = new Pushpin();
                    Location coord = new Location();
                    
                    coord.Latitude = double.Parse(sucursal.Latitud.ToString());
                    coord.Longitude = double.Parse(sucursal.Longitud.ToString());
                    pin.Location = coord;
                    pin.ToolTip = sucursal.Descripcion;
                    if (!sucursal.EsActiva) pin.Background = new SolidColorBrush(Color.FromRgb(255, 6, 22));
                    MapSucursales.Children.Add(pin);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("La empresa posee "+i+" sucursales sin Direccion","Alerta");
            }
            

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private void ActualizarSucursal()
        {
            int codSucursal = int.Parse(listSucursales.SelectedValue.ToString());
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwDetalleSucursal pagina = new vwDetalleSucursal(_CodigoEmpresa,codSucursal);
            navegacion.Navigate(pagina);
        }

        private async void Salir()
        {
            await Task.WhenAll();
            _Principal.ucCargando.Visibility = Visibility.Collapsed;

            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwEmpresas pagina = new vwEmpresas();
            navegacion.Navigate(pagina);
        }

        private bool ValidarElemento(string pCondicion, string pContenido)
        {
            Regex formato = new Regex(pCondicion);
            if (formato.IsMatch(pContenido)) return true;
            else return false;
        }
    }
}
