using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using System.Threading; 

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA PARA UN NUEVO BENEFICIO. SE COLOCÓ EL FORMATO INICIAL PARA EL LLENADO DE DATOS. SE CREARON LAS LISTAS PARA LA
                   BÚSQUEDA DE PERSONAS POR FILTRO. CARGADO DE IMAGEN. PREVISUALIZACIÓN DE MEDIO DE DIFUSIÓN. LLENADO DE COMBOS.
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:07/10/2014
     @Descripcion: SE AGREGARON COMPONENTES EN EL DISEÑO. SE PERMITIÓ AGREGAR LOS MEDIOS DE DIFUSIÓN. SE COLOCARON DOS FORMAS DE OBTENER PERSONAS A LAS QUE SE
                   SE LE ASIGNARÁN LOS BENEFICIOS, POR CONSULTA MDX Y POR FILTRO. SE COLOCÓ EL PROCESO PARA GUARDAR EL BENEFICIO.
    */

    /// <summary>
    /// Interaction logic for vwNuevaPromocion.xaml
    /// </summary>

    class CedulasRebotadas
    {
        public string Cedula { get; set; }
    }

    public partial class vwNuevoBeneficio : Page
    {
        //Constantes
        int _RevisarFecha = 1;
        int _DiferenciaFecha = 2;
        int _UnaSemana = 1, _QuinceDias=2, _TreintaDias=3;

        //Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow; 
        List<string> listCodigos = new List<string>();
        List<string> listCedulas = new List<string>();
        List<CedulasRebotadas> listNoKonectado = new List<CedulasRebotadas>();

        int _ContadorFechaInicio = 0, _ContadorFechaFinal=0;

        Konecta.Modelo.SolicitudBeneficio _SolicitudBeneficio = null;

        //public Konecta.Modelo.TipoBeneficio listaTiposBeneficio;
        public List<Konecta.Modelo.Konectado> _ListaBeneficiados = new List<Konecta.Modelo.Konectado>();
        public List<Konecta.Modelo.MedioDifusion> _ListaMedios = new List<Konecta.Modelo.MedioDifusion>();
        public List<Konecta.Modelo.Konectado> _Listacedulas = new List<Konecta.Modelo.Konectado>();

        public vwNuevoBeneficio(Konecta.Modelo.SolicitudBeneficio pSolicitudBeneficio)
        {
            InitializeComponent();
            _Principal.ucCargando.Visibility = Visibility.Visible;
            dtpInicio.DisplayDateStart = DateTime.Today;
            dtpFin.DisplayDateStart = DateTime.Today;
            if (pSolicitudBeneficio != null)
            {
                _SolicitudBeneficio = pSolicitudBeneficio;
                txtBoxNombre.Text = _SolicitudBeneficio.Titulo.ToUpper();
                dtpInicio.Text = _SolicitudBeneficio.FechaInicio.ToString();
                dtpFin.Text = _SolicitudBeneficio.FechaFin.ToString();
                txtBoxDescripcion.Text = _SolicitudBeneficio.Descipcion.ToUpper();
                imagenMedio.Source = VerificarBytesxImagen(_SolicitudBeneficio.Imagen);
                imagenPrevia.Source = imagenMedio.Source;

                //Cargar Lista de Konectados
                _ListaBeneficiados = _SolicitudBeneficio.lKonectado;
                //CargarListaPersonas();
            }
            CargarCombos();

            dtpInicio.DisplayDateStart = DateTime.Today; 
            //CargarListas();
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }
        Konecta.ReglasNegocio.LogicaNegocio x = new Konecta.ReglasNegocio.LogicaNegocio();
        private void btnGuardarPromocion_Click(object sender, RoutedEventArgs e)
        {
            //if (cmbTipoBeneficio.SelectedValue != null && cmbEmpresa.SelectedValue != null && txtBoxNombre.Text != string.Empty && dtpInicio.SelectedDate != null && dtpFin.SelectedDate != null && _ListaMedios.Count() > 0 && _ListaBeneficiados.Count() > 0)
            // (_ListaBeneficiados.Count() == 0 && (int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.PostAsignacion) || int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Articulo || int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Evento || int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Publicidad) || int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Cupon

            //CODIGO0 DE EDUARDO LUIS VELASQUEZ
           

            
            if (cmbTipoBeneficio.SelectedValue != null && cmbEmpresa.SelectedValue != null && txtBoxNombre.Text != string.Empty && dtpInicio.SelectedDate != null && dtpFin.SelectedDate != null && _ListaMedios.Count() > 0 )

            //|| int.Parse(cmbTipoBeneficio.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Evento) || int.Parse(cmbTipoBeneficio.SelectedValue.ToString() == Konecta.Modelo.TipoBeneficio.Publicidad
            {
                if (VerificarFechas())
                {
                    try
                    {
                        _Principal.ucCargando.Visibility = Visibility.Visible;
                        GuardarBeneficio();
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Error al guardar el beneficio", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor ingrese toda la información solicitada para crear un beneficio", "ALERTA", MessageBoxButton.OK,MessageBoxImage.Warning);
            }

             

            
        }

        private bool VerificarFechas()
        {
            dtpInicio_SelectedDateChanged(null, null);
            if (dtpInicio.Text == string.Empty)
                return false;
            dtpFin_SelectedDateChanged(null, null);
            if (dtpFin.Text == string.Empty)
                return false;
            return true;
        }

        public Byte[] BufferDeImagen(BitmapImage pImageSource)
        {
            Stream stream = pImageSource.StreamSource;
            Byte[] buffer = null;
            if (stream != null && stream.Length > 0)
            {
                using (BinaryReader br = new BinaryReader(stream))
                {
                    buffer = br.ReadBytes((Int32)stream.Length);
                }
            }

            return buffer;
        }

        public static string ImageToByte(FileStream pFs)
        {
            byte[] imgBytes = new byte[pFs.Length];
            pFs.Read(imgBytes, 0, Convert.ToInt32(pFs.Length));
            string encodeData = Convert.ToBase64String(imgBytes, Base64FormattingOptions.InsertLineBreaks);
            
            return encodeData;
        }

        private void btnCargarImagen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            //openFileDialog1.Filter = "Archivos de imágen (.jpg)|*.jpg|All Files (*.*)|*.*";
            openFileDialog1.Filter = "Archivos de imágen (.jpg)|*.jpg";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Multiselect = false;
            bool? archivoEsAceptado = openFileDialog1.ShowDialog();
            if (archivoEsAceptado == true)
            {
                var fileinfo = new FileInfo(openFileDialog1.FileName);
                if (fileinfo.Length <= 262144)
                {
                    imagenMedio.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
                    imagenPrevia.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
                }
                else {
                    MessageBox.Show("Imagen de tamaño incorrecto. (Máx 256kbyte)", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }

        private void btnAnalizarPoblacion_Click(object sender, RoutedEventArgs e)
        {
            //Asignar la lista de beneficiados
                //_Principal.ucCargando.Visibility = Visibility.Visible;
                //if (rbConsulta.IsChecked == true)
                //{
                //    CargarPersonasxConsultaMDX();
                //}
                //else
                //{
                //    CargarPersonasxFiltro();
                //}
        }

        private void btnAgregarMedios_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CargarMedios();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención!", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
        }

        private void btnQuitarMedios_Click(object sender, RoutedEventArgs e)
        {
            EliminarMedios();
        }

        private void dtpFin_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            dtpInicio.DisplayDateEnd = dtpFin.SelectedDate;

            //if (_SolicitudBeneficio == null)
            //{
            //    if (dtpFin.SelectedDate < DateTime.Today)
            //    {
            //        if (dtpFin.SelectedDate < dtpInicio.SelectedDate)
            //        //if (dtpFin.SelectedDate <= dtpInicio.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha final debe ser mayor o igual a la fecha del día", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //        else
            //        {
            //            MessageBox.Show("La fecha final debe ser mayor a la fecha actual", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        if (dtpFin.SelectedDate < dtpInicio.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha final debe ser mayor a la fecha inicial", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //    }
            //}
            //else
            //{
            //    if (dtpFin.SelectedDate < DateTime.Today)
            //    {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha final debe ser mayor o igual a la fecha incial y mayor a la fecha del día", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //        else
            //        {
            //            if (_ContadorFechaFinal < _RevisarFecha)
            //            {
            //                MessageBox.Show("La fecha final debe ser revisada", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            }
            //            else
            //            {
            //                if (_ContadorFechaFinal == _DiferenciaFecha)
            //                {
            //                    MessageBox.Show("La fecha final debe ser mayor a la fecha actual", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //                }
            //            }
            //            _ContadorFechaFinal++;
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha final debe ser mayor o igual a la fecha inicial", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpFin.Text = string.Empty;
            //            dtpFin.Focus();
            //            return;
            //        }
            //    }
            //}
        }

        private void dtpInicio_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            //dtpInicio.DisplayDateStart = DateTime.Today;
            dtpFin.DisplayDateStart = dtpInicio.SelectedDate;
            
            //if (_SolicitudBeneficio == null)
            //{
            //    if (dtpInicio.SelectedDate < DateTime.Today)
            //    {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha inicial debe ser menor o igual a la fecha final y mayor a la fecha del día", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //        else
            //        {
            //            MessageBox.Show("La fecha inicial debe ser mayor a la fecha actual", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //    }
            //    else {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha inicial debe ser menor o igual a la fecha final", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //    }
            //}
            //else {
            //    if (dtpInicio.SelectedDate < DateTime.Today)
            //    {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha inicial debe ser menor o igual a la fecha final y mayor a la fecha del día", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //        else
            //        {
            //            if (_ContadorFechaInicio < _RevisarFecha)
            //            {
            //                MessageBox.Show("La fecha inicial debe ser revisada", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            }
            //            else
            //            {
            //                if (_ContadorFechaInicio == _DiferenciaFecha)
            //                {
            //                    MessageBox.Show("La fecha inicial debe ser mayor a la fecha actual", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //                }
            //            }
            //            _ContadorFechaInicio++;
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //    }
            //    else {
            //        if (dtpInicio.SelectedDate > dtpFin.SelectedDate)
            //        {
            //            MessageBox.Show("La fecha inicial debe ser menor o igual a la fecha final", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            dtpInicio.Text = string.Empty;
            //            dtpInicio.Focus();
            //            return;
            //        }
            //    }
            //}
        }

        private void btnCancelarPromocion_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwBeneficios pagina = new vwBeneficios();
            navegacion.Navigate(pagina);
        }

        //private void rbFiltro_Checked(object sender, RoutedEventArgs e)
        //{
        //    rbUnaSemana.Visibility = Visibility.Visible;
        //    rbQuinceDias.Visibility = Visibility.Visible;
        //    rbTreintaDias.Visibility = Visibility.Visible;
        //    listCategorias.Visibility = Visibility.Visible;
        //    listRamos.Visibility = Visibility.Visible;
        //    listMarcas.Visibility = Visibility.Visible;
        //    tbPeridoFecha.Visibility = Visibility.Visible;
        //    tbRamos.Visibility = Visibility.Visible;
        //    tbMarcas.Visibility = Visibility.Visible;
        //    tbCategorias.Visibility = Visibility.Visible;

        //    listRamos.IsEnabled = true;
        //    listMarcas.IsEnabled = true;
        //    listCategorias.IsEnabled = true;

        //    txtConsulta.Visibility = Visibility.Collapsed;

        //    _ListaBeneficiados.Clear();
        //}

        //private void rbConsulta_Checked(object sender, RoutedEventArgs e)
        //{
        //    txtConsulta.Visibility = Visibility.Visible;

        //    rbUnaSemana.Visibility = Visibility.Collapsed;
        //    rbQuinceDias.Visibility = Visibility.Collapsed;
        //    rbTreintaDias.Visibility = Visibility.Collapsed;
        //    listCategorias.Visibility = Visibility.Collapsed;
        //    listRamos.Visibility = Visibility.Collapsed;
        //    listMarcas.Visibility = Visibility.Collapsed;

        //    tbPeridoFecha.Visibility = Visibility.Collapsed;
        //    tbRamos.Visibility = Visibility.Collapsed;
        //    tbMarcas.Visibility = Visibility.Collapsed;
        //    tbCategorias.Visibility = Visibility.Collapsed;

        //    listRamos.IsEnabled = false;
        //    listMarcas.IsEnabled = false;
        //    listCategorias.IsEnabled = false;

        //    _ListaBeneficiados.Clear();
        //}

        //private async void CargarPersonasxConsultaMDX()
        //{
        //    string consulta = string.Empty;
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            
        //    _ListaBeneficiados.Clear();
            
        //    try
        //    {
        //        if (txtConsulta.Text != string.Empty)
        //        {
        //            consulta = txtConsulta.Text;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Por favor ingrese la consulta MDX", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
        //            return;
        //        }

        //        Func<List<Konecta.Modelo.Konectado>> funcion = new Func<List<Konecta.Modelo.Konectado>>(() => reglaNegocio.ObtenerPersonasSeleccionadas_MDX(consulta));
        //        List<Konecta.Modelo.Konectado> lPersonas = await Task.Run<List<Konecta.Modelo.Konectado>>(funcion);

        //        foreach (Konecta.Modelo.Konectado p in lPersonas)
        //        {
        //            if (p.NumeroDocumento.ToString() != string.Empty)
        //            {
        //                Konecta.Modelo.Konectado persona = new Konecta.Modelo.Konectado();
        //                persona.NumeroDocumento =  p.NumeroDocumento.ToString();
        //                persona.NombreUsuario = p.NombreUsuario.ToString();
        //                persona.Apellidos = p.Apellidos.ToString();
        //                _ListaBeneficiados.Add(persona);
        //            }
        //        }
        //        //MostrarPersonasLista();

        //        CargarListaPersonas();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al cargar los beneficiados a través de la Consulta", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
        //        _Principal.ucCargando.Visibility = Visibility.Collapsed;
        //        return;
        //    }
        //}

        //private async void CargarPersonasxFiltro()
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    string ramos = string.Empty;
        //    string marcas = string.Empty;
        //    string categorias = string.Empty;
        //    int sinFiltro = 0;

        //    //-----Selección realizadas por cada una de las listas--------
        //    //--------------------RAMO------------------------------
        //    if (listRamos.SelectedItems.Count > 0)
        //    {
        //        foreach (var ramo in listRamos.SelectedItems)
        //        {
        //            Konecta.Modelo.Ramo ram = ramo as Konecta.Modelo.Ramo;
        //            ramos += ram.Codigo.ToString() + ",";
        //        }
        //        ramos = ramos.Remove(ramos.Length - 1);
        //    }
        //    else
        //        sinFiltro += 1;
            
        //    //-------------------MARCAS----------------------------
        //    if (listMarcas.SelectedItems.Count > 0)
        //    {
        //        foreach (var marca in listMarcas.SelectedItems)
        //        {
        //            Konecta.Modelo.Marca mar = marca as Konecta.Modelo.Marca;
        //            marcas += mar.Codigo.ToString() + ",";
        //        }
        //        marcas = marcas.Remove(marcas.Length - 1);
        //    }
        //    else
        //        sinFiltro += 1;
            
        //    //--------------------CATEGORIAS------------------------
        //    if (listCategorias.SelectedItems.Count > 0)
        //    {
        //        foreach (var categoria in listCategorias.SelectedItems)
        //        {
        //            Konecta.Modelo.Categoria cat = categoria as Konecta.Modelo.Categoria;
        //            categorias += cat.Codigo.ToString() + ",";
        //        }
        //        categorias = categorias.Remove(categorias.Length - 1);
        //    }
        //    else
        //        sinFiltro += 1;

        //    if (sinFiltro == 3)
        //    {
        //        _Principal.ucCargando.Visibility = Visibility.Collapsed;
        //        MessageBox.Show("Debe seleccionar un filtro", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        return;
        //    }

        //    //--------Periodo de tiempo seleccionado----------------------
        //    int periodoTiempo = 0;
        //    if (rbUnaSemana.IsChecked == true)
        //    {
        //        periodoTiempo = _UnaSemana;
        //    }
        //    else
        //    {
        //        if (rbQuinceDias.IsChecked == true)
        //        {
        //            periodoTiempo = _QuinceDias;
        //        }
        //        else
        //        {
        //            periodoTiempo = _TreintaDias;
        //        }
        //    }

        //    _ListaBeneficiados.Clear();
        //    Func<List<Konecta.Modelo.Konectado>> funcion = new Func<List<Konecta.Modelo.Konectado>>(() => reglaNegocio.ObtenerPersonasxFiltro(categorias,ramos,marcas,periodoTiempo));
        //    _ListaBeneficiados = await Task.Run<List<Konecta.Modelo.Konectado>>(funcion);

        //    //MostrarPersonasLista();
        //    CargarListaPersonas();
        //}

        //private void MostrarPersonasLista()
        //{
        //    if (_ListaBeneficiados.Count() > 0)
        //    {
        //        int cantidad_filas = grdPersonas.RowDefinitions.Count;
        //        grdPersonas.RowDefinitions.Clear();
        //        RowDefinition primeraFila = new RowDefinition();
        //        grdPersonas.RowDefinitions.Insert(0, primeraFila);
        //        grdPersonas.Children.Clear();

        //        //-----------Encabezado----------------------------
        //        RowDefinition nueva = new RowDefinition();
        //        nueva.Height = new GridLength(0, GridUnitType.Auto);
        //        grdPersonas.RowDefinitions.Insert(grdPersonas.RowDefinitions.Count - 1, nueva);

        //        TextBlock txtCedulaCabecera = new TextBlock();
        //        TextBlock txtNombreCabecera = new TextBlock();
        //        txtCedulaCabecera.Style = Application.Current.Resources["CabeceraColumnaTabla"] as Style;
        //        txtNombreCabecera.Style = Application.Current.Resources["CabeceraColumnaTabla"] as Style;
        //        txtCedulaCabecera.Text = "Cédula";
        //        txtNombreCabecera.Text = "Nombre";
                
        //        Grid.SetRow(txtNombreCabecera, grdPersonas.RowDefinitions.Count - 2);
        //        Grid.SetRow(txtCedulaCabecera, grdPersonas.RowDefinitions.Count - 2);
        //        Grid.SetColumn(txtCedulaCabecera, 0);
        //        Grid.SetColumn(txtNombreCabecera, 1);
        //        grdPersonas.Children.Add(txtCedulaCabecera);
        //        grdPersonas.Children.Add(txtNombreCabecera);

        //        //-----------Detalle-------------------------------
        //        int valorAuxiliar = 0;
        //        foreach (Konecta.Modelo.Konectado p in _ListaBeneficiados)
        //        {
        //            RowDefinition nuevaFila = new RowDefinition();
        //            nuevaFila.Height = new GridLength(0, GridUnitType.Auto);
        //            grdPersonas.RowDefinitions.Insert(grdPersonas.RowDefinitions.Count - 1, nuevaFila);

        //            TextBlock txtCedula = new TextBlock();
        //            TextBlock txtNombre = new TextBlock();
        //            if ((valorAuxiliar % 2) != 0)
        //            {
        //                txtNombre.Style = Application.Current.Resources["TextBlockListaPersonasB"] as Style;
        //                txtCedula.Style = Application.Current.Resources["TextBlockListaPersonasB"] as Style;
        //            }
        //            else
        //            {
        //                txtNombre.Style = Application.Current.Resources["TextBlockListaPersonasW"] as Style;
        //                txtCedula.Style = Application.Current.Resources["TextBlockListaPersonasW"] as Style;
        //            }
        //            valorAuxiliar++;
        //            txtCedula.Text = p.NumeroDocumento.ToString().Trim();
        //            txtNombre.Text = p.NombreUsuario.Trim()+" "+p.Apellidos.Trim();
        //            Grid.SetRow(txtNombre, grdPersonas.RowDefinitions.Count - 2);
        //            Grid.SetRow(txtCedula, grdPersonas.RowDefinitions.Count - 2);
        //            Grid.SetColumn(txtCedula, 0);
        //            Grid.SetColumn(txtNombre, 1);
        //            grdPersonas.Children.Add(txtCedula);
        //            grdPersonas.Children.Add(txtNombre);
        //        }

        //    }
        //}

        //private void CargarListaPersonas()
        //{
        //    if (_ListaBeneficiados.Count() > 0)
        //    {
        //        listResultadoPersonas.ItemsSource = null;
        //        listResultadoPersonas.ItemsSource = _ListaBeneficiados;
        //    }
        //    _Principal.ucCargando.Visibility = Visibility.Collapsed;
        //}

        private void CargarMedios()
        {
            if ((txtBoxDescripcion.Text != string.Empty) && (cmbMedios.SelectedValue != null) && (txtBoxDescripcion.Text != "CONTENIDO DEL BENEFICIO"))
            {
                Konecta.Modelo.MedioDifusion medioSeleccionado = cmbMedios.SelectedItem as Konecta.Modelo.MedioDifusion;

                Konecta.Modelo.MedioDifusion medio = new Konecta.Modelo.MedioDifusion();
                medio.Codigo = medioSeleccionado.Codigo;
                medio.Descripcion = medioSeleccionado.Descripcion;

                if (VerificarExisteMedio(medio) == false)
                {
                        Konecta.Modelo.Contenido contenido = new Konecta.Modelo.Contenido();
                        contenido.Descripcion = txtBoxDescripcion.Text;
                        contenido.CantidadKonects = 0;// decimal.Parse(txtBoxCantidadKonects.Text.ToString());
                        //contenido.URL = string.Empty;//ObtenerImagen();
                        
                        ///crear validacion de imagen....
                        ///

                        Konecta.ReglasNegocio.LogicaNegocio ln = new Konecta.ReglasNegocio.LogicaNegocio();
                        if (!ln.VerificaDimensionPeso(ObtenerImagenxByte(), 262144, 1200, 850)) 
                            throw new Exception("Las dimensiones de la imagen no estan dentro de los parámetros", new ArgumentOutOfRangeException());

                        ///-----------------------------

                        contenido.byImagen = ObtenerImagenxByte();//ObtenerImagenxStream();

                        if (VerificarTipoMedio(medio, contenido.byImagen) == true)
                        {
                            medio.Contenido = contenido;
                            _ListaMedios.Add(medio);
                        }
                        else
                        {
                            MessageBox.Show("Debe ingresar una imagen.", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                }
                else
                {
                    MessageBox.Show("El medio ya existe.", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Ingrese todos los campos solicitados para agregar el medio.", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            listMedios.ItemsSource = null;
            listMedios.ItemsSource = _ListaMedios;
            cmbMedios.SelectedIndex = -1;
            txtBoxDescripcion.Clear();
            if (_SolicitudBeneficio == null)
            {
                imagenMedio.Source = null;
                imagenPrevia.Source = null;
            }
            else
            {
                imagenMedio.Source = VerificarBytesxImagen(_SolicitudBeneficio.Imagen); ;
                imagenPrevia.Source = imagenMedio.Source;
            }
        }

        private void EliminarMedios()
        {
            if (listMedios.SelectedItem != null)
            {
                Konecta.Modelo.MedioDifusion medio = listMedios.SelectedItem as Konecta.Modelo.MedioDifusion;
                _ListaMedios.Remove(medio);
                listMedios.ItemsSource = null;
                listMedios.ItemsSource = _ListaMedios;
            }
            else
            {
                MessageBox.Show("Seleccione un medio para eliminar de la lista","ALERTA",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }

        private byte[] ObtenerImagenxByte()
        {
            Konecta.Modelo.Imagen imagen = new Konecta.Modelo.Imagen();
            byte[] imagenByte;
            try
            {
                if (imagenMedio.Source != null)
                {
                    BitmapImage imagenBitMap = imagenMedio.Source as BitmapImage;

                    MemoryStream memStream = new MemoryStream();
                    JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(imagenBitMap));
                    encoder.Save(memStream);
                    imagenByte= memStream.GetBuffer();
                    return imagenByte;

                    //Stream stImagen = memStream;//imagenBitMap.StreamSource;
                    //imagen.ValorImagen = stImagen;
                    //return imagen;
                }
                else
                    return imagenByte=new byte[1];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la imagen");
            }
            return imagenByte = new byte[1];
        }

        private Konecta.Modelo.Imagen ObtenerImagenxStream()
        {
            Konecta.Modelo.Imagen imagen = new Konecta.Modelo.Imagen();
            try
            {
                if (imagenMedio.Source != null)
                {
                    BitmapImage imagenBitMap = imagenMedio.Source as BitmapImage;

                    MemoryStream memStream = new MemoryStream();
                    JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(imagenBitMap));
                    encoder.Save(memStream);
                    byte[] byImagen= memStream.GetBuffer();


                    Stream stImagen = memStream;//imagenBitMap.StreamSource;
                    imagen.ValorImagen = byImagen;
                    return imagen;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la imagen");
            }
            return imagen;
        }

        private bool VerificarTipoMedio(Konecta.Modelo.MedioDifusion pMedio, byte[] pImagen)
        {
            if (pMedio.Descripcion == "Pagina WEB" || pMedio.Descripcion == "Aplicación Móvil")
            {
                if (pImagen == null || pImagen.Count()<=1)
                    return false;
                else
                    return true;
            }
            else
            {
                return true;
            }
        }

        private string ObtenerImagenURL()
        {
            string nombreImagen = string.Empty;
            try
            {
                if (imagenMedio.Source != null)
                {
                    BitmapImage imagen = imagenMedio.Source as BitmapImage;
                    Guid imagenID = System.Guid.NewGuid();
                    nombreImagen = imagenID.ToString() + ".jpg";
                    FileStream archivo = new FileStream(nombreImagen, FileMode.Create);
                    JpegBitmapEncoder eco = new JpegBitmapEncoder();
                    eco.Frames.Add(BitmapFrame.Create(imagen));
                    eco.Save(archivo);

                    return archivo.Name;
                }
                else
                    return string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la imagen");
            }
            return nombreImagen;
        }

        private bool VerificarExisteMedio(Konecta.Modelo.MedioDifusion pMedio)
        {
            foreach (Konecta.Modelo.MedioDifusion m in _ListaMedios)
            {
                if (m.Codigo == pMedio.Codigo)
                    return true;
            }
            return false;
        }

        private BitmapImage VerificarBytesxImagen(byte[] pImageData)
        {
            int i = 0;
            foreach (byte img in pImageData)
            {
                if (img == 0)
                    i++;
            }

            if (i == pImageData.Length)
                return null;

            if (pImageData == null || pImageData.Length == 0) return null;

            var image = new BitmapImage();
            using (var mem = new MemoryStream(pImageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        private void TextoMayuscula_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            TextBlock txt = (TextBlock)sender;
            txt.Text = txt.Text.ToUpper();
        }

        private void ValidacionSoloNumeros(object sender, TextCompositionEventArgs e)
        {
            Regex formato = new Regex("[^0-9]+");
            e.Handled = formato.IsMatch(e.Text);
        }

        //private async void CargarListas()
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

        //    //Tipo Ramos
        //    Func<List<Konecta.Modelo.Ramo>> funcion = new Func<List<Konecta.Modelo.Ramo>>(() => reglaNegocio.ObtenerListaRamoEmpresa(0, string.Empty));
        //    List<Konecta.Modelo.Ramo> listaRamos = await Task.Run<List<Konecta.Modelo.Ramo>>(funcion);
        //    listRamos.ItemsSource = listaRamos;

        //    //Marcas
        //    Func<List<Konecta.Modelo.Marca>> funcion2 = new Func<List<Konecta.Modelo.Marca>>(() => reglaNegocio.ObtenerListaMarca());
        //    List<Konecta.Modelo.Marca> listaMarcas = await Task.Run<List<Konecta.Modelo.Marca>>(funcion2);
        //    listMarcas.ItemsSource = listaMarcas;

        //    //Categorias
        //    Func<List<Konecta.Modelo.Categoria>> funcion3 = new Func<List<Konecta.Modelo.Categoria>>(() => reglaNegocio.ObtenerCategoria(0, string.Empty, 0, true));
        //    List<Konecta.Modelo.Categoria> listaCategorias = await Task.Run<List<Konecta.Modelo.Categoria>>(funcion3); //Mostrar todas las subcategorias
        //    listCategorias.ItemsSource = listaCategorias;

        //    _Principal.ucCargando.Visibility = Visibility.Collapsed;
        //}

        private void CargarCombos()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            //Tipo Beneficios 
            List<Konecta.Modelo.TipoBeneficio> listaTiposBeneficio = reglaNegocio.ObtenerListaTiposBeneficio();
            cmbTipoBeneficio.DisplayMemberPath = "Descripcion";
            cmbTipoBeneficio.SelectedValuePath = "Codigo";
            cmbTipoBeneficio.ItemsSource = listaTiposBeneficio;
          
                if (cmbTipoBeneficio.SelectedIndex == 1 )
	{
        MessageBox.Show("1");
	}
            

            //Empresas Activas
            List<Konecta.Modelo.Empresa> listaEmpresasActivas = reglaNegocio.ObtenerListaEmpresasActivas();
            cmbEmpresa.DisplayMemberPath = "Descripcion";
            cmbEmpresa.SelectedValuePath = "Codigo";
            cmbEmpresa.ItemsSource = listaEmpresasActivas;
            if (_SolicitudBeneficio != null)
                cmbEmpresa.SelectedValue = _SolicitudBeneficio.Empresa.Codigo;

            //Medios de difusion
            List<Konecta.Modelo.MedioDifusion> listaMedios = reglaNegocio.ObtenerListaMedioDifusion(0, string.Empty);
            cmbMedios.DisplayMemberPath = "Descripcion";
            cmbMedios.SelectedValuePath = "Codigo";
            cmbMedios.ItemsSource = listaMedios;

        }

        private async void GuardarBeneficio()
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Beneficio beneficio = new Konecta.Modelo.Beneficio();

            //Numero de Intentos
            beneficio.MaximosIntentos = 0;//txtBoxNumeroIntentos.Text == string.Empty ? 0 : int.Parse(txtBoxNumeroIntentos.Text);

            //Numero de Intentos
            beneficio.CantidadDisponible = txtBoxCantidadDisponible.Text == string.Empty ? 0 : int.Parse(txtBoxCantidadDisponible.Text);

            //Empresa
            beneficio.Empresa = new Konecta.Modelo.Empresa();
            beneficio.Empresa.Codigo = int.Parse(cmbEmpresa.SelectedValue.ToString());
            //Estatus
            beneficio.Estatus = new Konecta.Modelo.Estatus();
            beneficio.Estatus.Codigo = Konecta.Modelo.Beneficio.Activo;//int.Parse(cmbEmpresa.SelectedValue.ToString());

            //Codigos de Barra
            //beneficio.CodigoBarra = listCodigos;
            if (listCodigos.Count == 0)
                listCodigos = null;
            
            //Tipo Beneficio
            beneficio.TipoBeneficio = new Konecta.Modelo.TipoBeneficio();
            beneficio.TipoBeneficio.Codigo = int.Parse(cmbTipoBeneficio.SelectedValue.ToString());

            beneficio.FechaInicio = (DateTime)dtpInicio.SelectedDate;
            beneficio.FechaVencimiento = (DateTime)dtpFin.SelectedDate;
            beneficio.Titulo = txtBoxNombre.Text;
            beneficio.Descripcion = txtBoxNombre.Text;

            //USUARIO DE SESION
            beneficio.UsuarioCreador = MainWindow._Usuario;
             

            //Regla del beneficio
            beneficio.Regla = new Konecta.Modelo.Regla();
            beneficio.Regla.Descripcion = "BFN-" + txtBoxNombre.Text;
            beneficio.Regla.Fecha = DateTime.Today;

            //USUARIO DE SESION
            beneficio.Regla.Operador = MainWindow._Usuario;

            //FILTROS DE LA CONSULTA
            List<Konecta.Modelo.Filtro> filtros = new List<Konecta.Modelo.Filtro>();
            beneficio.Regla.Filtros = filtros;

            //Medios de difusión
            beneficio.MediosDifusion = _ListaMedios;

            //Contenido
            //beneficio.Contenido = new Konecta.Modelo.Contenido();
            //beneficio.Contenido.Descripcion = txtDescripcion.Text;
            //beneficio.Contenido.CantidadKonects = decimal.Parse( txtBoxCantidadKonects.Text);
            //BitmapImage img = (BitmapImage)Imagen.Source;
            //beneficio.Contenido.Imagen = BufferFromImage(img);

            //Beneficiados
            beneficio.Beneficiados = _ListaBeneficiados;


            //Func<int> function = new Func<int>(() => InsertarBeneficio(beneficio));  //2
            //int res = await Task.Run<int>(function);
            try
            {

                if (_Listacedulas != null)
                    if (_Listacedulas.Count == 0) _Listacedulas = null;

                await Task.Run(() =>
                {
                     reglaNegocio.InsertarBeneficio(beneficio, _SolicitudBeneficio, listCodigos, _Listacedulas); 

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;
                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService navegacion = NavigationService.GetNavigationService(this);
                vwBeneficios pagina = new vwBeneficios();
                navegacion.Navigate(pagina);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando beneficio", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }
        
        public void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = string.Empty;
            tb.GotFocus -= TextBox_GotFocus;
        }

        private void cmbTipoBeneficio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            switch (long.Parse(combo.SelectedValue.ToString()))
            {
                //case Konecta.Modelo.TipoBeneficio.Trivia:
                //    txtBoxNumeroIntentos.IsEnabled = true;
                //    txtBoxCantidadDisponible.IsEnabled = false;
                //    break;
                case Konecta.Modelo.TipoBeneficio.PostAsignacion:
                    txtBoxCantidadDisponible.IsEnabled = true;
                    btnCargarExcel.IsEnabled = false;
                    //txtBoxNumeroIntentos.IsEnabled = false;
                    //rbConsulta.IsEnabled = false;
                    //rbFiltro.IsEnabled = false;
                    break;
                
                default:
                    //txtBoxNumeroIntentos.IsEnabled = false;
                    txtBoxCantidadDisponible.IsEnabled = false;
                    btnCargarExcel.IsEnabled = false;
                    //rbConsulta.IsEnabled = true;
                    //rbFiltro.IsEnabled = true;
                    break;

            }
            
            //if (long.Parse(combo.SelectedValue.ToString()) == Konecta.Modelo.TipoBeneficio.Trivia)
            //    txtBoxNumeroIntentos.IsEnabled = true;
            //else
            //    txtBoxNumeroIntentos.IsEnabled = false;

            ///codigo de eduardo velasquez para aparecer o desaperer la cantida dependiendo deL CODIGO EN la tabla maestra. ///
            if (cmbTipoBeneficio.SelectedValue.ToString() == "1" || cmbTipoBeneficio.SelectedValue.ToString()=="4" || cmbTipoBeneficio.SelectedValue.ToString()=="7")
            {
                txtBoxCantidadDisponible.IsEnabled = true;
                btnCargarExcel.IsEnabled = true;
            }
            else
            {
                txtBoxCantidadDisponible.Text = "0";
                txtBoxCantidadDisponible.IsEnabled = false;
                listCodigos.Clear();
                btnCargarExcel.IsEnabled = false;
                btnCargarExcel.Content = "Cargar Excel"; 
            }


            if (cmbTipoBeneficio.SelectedValue.ToString() == "2")
            {
                btnExcelCedulas.IsEnabled = true;
            }
            else
            {
                btnExcelCedulas.IsEnabled = false;
            }
           

        }

        //private void txtBoxNumeroIntentos_KeyDown(object sender, KeyEventArgs e)
        //{
        //    int isNumber = 0;
        //    e.Handled = !int.TryParse(e.Key.ToString(), out isNumber);
        //    //TextBox txt = (TextBox)sender;
        //    //bool resultado = Regex.IsMatch(txt.Text, "^[0-9]+$");
        //    //e.Handled = resultado;
        //        //ValidarNumero(e.Key, txtBoxNumeroIntentos);
        //}

        private void txtBoxNumeroIntentos_KeyUp(object sender, KeyEventArgs e)
        {
            //Key txt = (Key)sender;
            //bool resultado = Regex.IsMatch(txt.ToString(), "^[0-9]+$");
            //e.Handled = resultado;

            
        }

        //private void txtBoxNumeroIntentos_PreviewTextInput(object sender, TextCompositionEventArgs e)
        //{
        //    int ascci = Convert.ToInt32(Convert.ToChar(e.Text));
        //    if (ascci >= 48 && ascci <= 57)
        //        e.Handled = false;
        //    else
        //        e.Handled = true;
        //}
        private void txtBoxNumeroIntentos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key >= Key.D0 && e.Key <= Key.D9 || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {

        }

        private void txtBoxCantidadDisponible_TextChanged(object sender, TextChangedEventArgs e)
        {

        }


        private async void btnCargarExcel_Click(object sender, RoutedEventArgs e)
        {
            /*
             CREADO
             @Autor: LUIS MIGUEL GUEVARA
             @Fecha:06/10/2015
             @Descripcion: Es llamada la Ventana de VisorExcel para proceder a extraer los Codigos de Barra del archivo,
             * Es verificada la lista de codigos, se cambia la funcion del boton dependiendo si tiene cargado la lista de Codigos de Barra o no.
             */ 
             

            if (listCodigos.Count != 0)
            {
                //limpiamos la lista de codigos
                listCodigos.Clear();
                //cambiamos nombre de boton al no tener archivo cargado
                btnCargarExcel.Content = "Cargar Excel"; 
                //limpiamos el textbox de CantidadDisponible
                txtBoxCantidadDisponible.Text = "";
                //Habilitamos la escritura del textbox
                txtBoxCantidadDisponible.IsReadOnly = false;

            }
            else {
                 
                //Instancia de la Ventana y su llamada.
                VisorExcel VentanaExcel = new VisorExcel();
                VentanaExcel.ShowDialog();

                //Si es aceptada la ventana de VisorExcel
                if (VentanaExcel.Aceptado == true)
                {
                    //Obtenemos la lista de codigos de la Ventana Excel
                    listCodigos = VentanaExcel.ListaCodigos;
                    //Obtenemos cantidad de codigos
                    txtBoxCantidadDisponible.Text = VentanaExcel.CantidadCodigos;
                    //Inhabilitamos el TextBox de Cantidad Disponible para evitar ediciones
                    txtBoxCantidadDisponible.IsReadOnly = true;
                    //Cambiamos nombre de boton al tener cargado el archivo
                    btnCargarExcel.Content = "Quitar Excel";

                }
                 

           }
        }

        private void btnExcelCedulas_Click(object sender, RoutedEventArgs e)
        {
            /*
           CREADO
           @Autor: VERONICA SALAZAR
           @Fecha:28/10/2015
           @Descripcion: Es llamada la Ventana de VisorExcel para proceder a extraer los Cedulas del archivo,
           *elimina las cedulas duplicadas que extrae del excel, verifica que las cedulas esten en la base de datos para asociarlas a el nuevo beneficio, 
           *muestra las cedulas que no esten en la base de datos.
           */ 
            if (listCedulas.Count != 0)
            {
                //limpiamos la lista de cedulas
                listCedulas.Clear();
            }
            else
            {
                //Instancia de la Ventana y su llamada.
                VisorExcel VentanaExcel = new VisorExcel();
                VentanaExcel.ShowDialog();
              
                //Si es aceptada la ventana de VisorExcel
                if (VentanaExcel.Aceptado == true)
                {
                    listCedulas = VentanaExcel.ListaCodigos;
                    listNoKonectado.Clear();
                    _Principal.ucCargando.Visibility = Visibility.Visible;
              
                        BuscarKonectado();

                }
            }
        }
        
       private async void BuscarKonectado()
        {
            Konecta.ReglasNegocio.LogicaNegocio LN = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Konectado konec = new Konecta.Modelo.Konectado();
            try
            {

                await Task.Run(() =>
                {

                    IEnumerable<string> ListaCedulas = listCedulas.Distinct();

                    foreach (var Cedula in ListaCedulas)
                    {
                        if (_Listacedulas.Find(kn => kn.NumeroDocumento == Cedula) == null)
                        {
                            konec = LN.ObtenerKonectado(null, Cedula, null, 0);

                            if (konec != null)
                            {
                                _Listacedulas.Add(konec);
                            }
                            else
                            {
                                listNoKonectado.Add(new CedulasRebotadas() { Cedula = Cedula });
                            }
                        }
                    }
                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;
                if (listNoKonectado.Count() > 0)
                {
                    _Principal.ucCargando.Visibility = Visibility.Collapsed;
                    PruebasKonecta.VisorExcel vwVisorExcel = new PruebasKonecta.VisorExcel();
                    vwVisorExcel.btnAgregarExcel.IsEnabled = false;
                    vwVisorExcel.btnAceptarExcel.IsEnabled = false;
                    vwVisorExcel.CboxCategorias.IsEnabled = false;
                    vwVisorExcel.btnCancelarExcel.Focus();
                    vwVisorExcel.dtGrid2.Visibility = Visibility.Visible;
                    vwVisorExcel.dtGrid2.ItemsSource = listNoKonectado;
                    vwVisorExcel.btnCancelarExcel.Content = "Salir";
                    vwVisorExcel.btnAceptar2.Visibility = Visibility.Visible;
                    vwVisorExcel.LbNokonectados.Visibility= Visibility.Visible;
                    vwVisorExcel.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando cedulas", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
            txtBoxCantidadDisponible.Text = _Listacedulas.Count().ToString();
          
        }

        //private async Task<int> InsertarBeneficio(Konecta.Modelo.Beneficio beneficio)
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    Func<Konecta.Modelo.Beneficio> funcion = new Func<Konecta.Modelo.Beneficio>(() => reglaNegocio.InsertarBeneficio(beneficio, _solicitudBeneficio));
        //    Konecta.Modelo.Beneficio beneficio2 = await Task.Run<Konecta.Modelo.Beneficio>(funcion);
        //    Task.WaitAll();

        //    main.Busy.Visibility = Visibility.Collapsed;

        //    return 
        //}

        //private int InsertarBeneficio(Konecta.Modelo.Beneficio beneficio)
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    reglaNegocio.InsertarBeneficio(beneficio, _solicitudBeneficio);
        //    return 1;
        //}

        //private async Task<string> InsertarBeneficio(Konecta.Modelo.Beneficio beneficio)
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    Func<Konecta.Modelo.Beneficio> funcion = new Func<Konecta.Modelo.Beneficio>(() => reglaNegocio.InsertarBeneficio(beneficio, _solicitudBeneficio));
        //    Konecta.Modelo.Beneficio beneficio2 = await Task.Run<Konecta.Modelo.Beneficio>(funcion);
        //    return string.Empty;
        //}

        //private async void InsertarBeneficio(Konecta.Modelo.Beneficio beneficio)
        //{
        //    Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
        //    Func<Konecta.Modelo.Beneficio> funcion = new Func<Konecta.Modelo.Beneficio>(() => reglaNegocio.InsertarBeneficio(beneficio, _solicitudBeneficio));
        //    Konecta.Modelo.Beneficio beneficio2 = await Task.Run<Konecta.Modelo.Beneficio>(funcion);
        //    await Task.Yield();

        //    main.Busy.Visibility = Visibility.Collapsed;


        //}

    }
}
