using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace PruebasKonecta.Vistas
{
    /*
     CREADO
     @Autor: LUIS GOMEZ
     @Versión:1
     @Fecha:25/09/2015
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LA LISTA DE EMPRESAS EXISTENTES. SE MUESTRA EL NOMBRE DE CADA EMPRESA ACTIVO.
     */
    /// <summary>
    /// Interaction logic for vwNuevaEmpresa.xaml
    /// </summary>
    public partial class vwNuevaEmpresa : Page
    {
        // Constantes
        const string formatoRif = @"\b([jJ]){1}-(\d{8,})(-\d{1})$";
        const string formatoTlf = @"\d{4}-(\d{7})$";
        const string kyMap = "AnPGRpZYcyR8HKJ0yUoVoC-IRsus-JLAom3Oqr8lmYzkeRxCwNDWMPokeowAEo2X";
        // Variables

        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;
        Konecta.Modelo.Empresa empresa = new Konecta.Modelo.Empresa();
        List<Konecta.Modelo.Sucursal> sucursales = new List<Konecta.Modelo.Sucursal>();

        vwNuevaSucursalpop popup = new vwNuevaSucursalpop();

        public vwNuevaEmpresa()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;
            InitializeComponent();
            CargarCombos();

            var _CP = MapSucursal.CredentialsProvider as ApplicationIdCredentialsProvider;
            if (string.IsNullOrEmpty(_CP.ApplicationId)) _CP.ApplicationId = kyMap;
        }

        private void btnGuardarEmpresa_Click(object sender, RoutedEventArgs e)
        {
            if (txtBoxNombre.Text != string.Empty && txtBoxRif.Text != string.Empty && txtBoxTelefono.Text != string.Empty && cmbTipoRamo.SelectedValue != null && txtBoxDireccion.Text != string.Empty)
            {
                if (ValidarElemento(formatoRif, txtBoxRif.Text))
                {
                    if (ValidarElemento(formatoTlf, txtBoxTelefono.Text))
                    {
                        if (sucursales.Count > 0)
                        {
                            _Principal.ucCargando.Visibility = Visibility.Visible;
                            GuardarEmpresa();
                        }
                        else
                        {
                            MessageBox.Show("Debe agregar al menos una sucursal para poder agregar una Empresa", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Formato válido para el Teléfono es: 0000-0000000", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtBoxTelefono.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Formato válido para el Rif es: J-234234234-4", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtBoxRif.Focus();
                }
            }
            else 
            {
                MessageBox.Show("Por favor ingrese toda la información solicitada para agregar una Empresa", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancelarEmpresa_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwEmpresas pagina = new vwEmpresas();
            navegacion.Navigate(pagina);
        }

        private void btnNuevaSucursal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                popup.AgregarEventHandler += new RoutedEventHandler(AgregarSucusal);
                popup.ShowDialog();
            }
            catch
            {
                popup = new vwNuevaSucursalpop();
                popup.AgregarEventHandler += new RoutedEventHandler(AgregarSucusal);
                popup.ShowDialog();
            }
            
        }

        private void btnQuitarSucursal_Click(object sender, RoutedEventArgs e)
        {
            if (listSucursales.SelectedItem != null)
            {
                EliminarSucursal();
            }
            else
            {
                MessageBox.Show("Seleccione una sucursal para eliminar de la lista", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = string.Empty;
            tb.GotFocus -= TextBox_GotFocus;
        }

        private void CargarCombos()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            // Tipo Ramo
            List<Konecta.Modelo.Ramo> listaRamo = reglaNegocio.ObtenerListaRamoEmpresa(0, "");
            cmbTipoRamo.DisplayMemberPath = "Descripcion";
            cmbTipoRamo.SelectedValuePath = "Codigo";
            cmbTipoRamo.ItemsSource = listaRamo;

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private async void GuardarEmpresa()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<List<Konecta.Modelo.Empresa>> funcion = new Func<List<Konecta.Modelo.Empresa>>(() => reglaNegocio.ObtenerListaEmpresasActivas());
            List<Konecta.Modelo.Empresa> empresasActivas = await Task.Run<List<Konecta.Modelo.Empresa>>(funcion);
            int nrif = (from itEmpresa in empresasActivas
                        where itEmpresa.Rif == txtBoxRif.Text.ToString()
                        select itEmpresa).Count();
            if (nrif>0)
            {
                _Principal.ucCargando.Visibility = Visibility.Collapsed;
                MessageBox.Show("Existe una empresa registrada con ese mismo Rif", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                empresa.Descripcion = txtBoxNombre.Text;
                empresa.Direccion = txtBoxDireccion.Text;
                empresa.Rif = txtBoxRif.Text;
                empresa.Telefono = txtBoxTelefono.Text;
                empresa.Ramo = new Konecta.Modelo.CodigoDescripcion();
                empresa.Ramo.Codigo = int.Parse(cmbTipoRamo.SelectedValue.ToString());
                empresa.OperadorContacto = new Konecta.Modelo.Usuario();
                empresa.OperadorContacto.Codigo = 0;
                empresa.Sucursales = new List<Konecta.Modelo.Sucursal>();

                foreach (Konecta.Modelo.Sucursal sucursal in sucursales)
                {
                    empresa.Sucursales.Add(sucursal);
                }

                reglaNegocio.InsertarEmpresa(empresa);
                _Principal.ucCargando.Visibility = Visibility.Collapsed;
                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService navegacion = NavigationService.GetNavigationService(this);
                vwEmpresas pagina = new vwEmpresas();
                navegacion.Navigate(pagina);  
            }     
        }

        private void EliminarSucursal()
        {
            MessageBoxResult result = MessageBox.Show("Está seguro que desea quitar la sucursal seleccionada?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int indx = listSucursales.SelectedIndex;
                sucursales.RemoveAt(indx);
                listSucursales.Items.RemoveAt(indx);
                listSucursales.Items.Refresh();            

                MapSucursal.Children.Clear();

                foreach (Konecta.Modelo.Sucursal sucursal in sucursales)
                {
                    Pushpin pin = new Pushpin();
                    Location coord = new Location();
                    
                    coord.Latitude = double.Parse(sucursal.Latitud.ToString());
                    coord.Longitude = double.Parse(sucursal.Longitud.ToString());
                    pin.Location = coord;
                    pin.ToolTip = sucursal.Descripcion;
                    MapSucursal.Children.Add(pin);
                }
            }
        }

        // Este metodo toma los datos de la ventana emergente y los almacena en la lista sucursales
        void AgregarSucusal(object sender, RoutedEventArgs e)
        {
            Konecta.Modelo.Sucursal sucursal = new Konecta.Modelo.Sucursal();

            sucursal.Descripcion = popup.txtBoxNombreSucursal.Text.ToString();
            sucursal.Ciudad = new Konecta.Modelo.Ciudad();
            sucursal.Ciudad.Codigo = long.Parse(popup.cmbCiudad.SelectedValue.ToString());
            sucursal.Latitud = decimal.Parse(popup.txtLatSucursal.Text.ToString());
            sucursal.Longitud = decimal.Parse(popup.txtLonSucursal.Text.ToString());
            sucursal.EsActiva = true;
            sucursal.CodFormato = 1;

            sucursales.Add(sucursal);
            popup.Close();

            _Principal.ucCargando.Visibility = Visibility.Visible;
            CargarSucursales(sucursal);
        }

        public void CargarSucursales(Konecta.Modelo.Sucursal pSucursal)
        {

            listSucursales.Items.Add(pSucursal);
            listSucursales.DisplayMemberPath = "Descripcion";
            

            Pushpin pin = new Pushpin();
            Location coord = new Location();

            coord.Latitude = double.Parse(pSucursal.Latitud.ToString());
            coord.Longitude = double.Parse(pSucursal.Longitud.ToString());
            pin.Location = coord;
            pin.ToolTip = pSucursal.Descripcion;
            MapSucursal.Children.Add(pin);
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private bool ValidarElemento(string pCondicion, string pContenido)
        {
            Regex formato = new Regex(pCondicion);
            if (formato.IsMatch(pContenido)) return true;
            else return false;
        }
    }
}
