using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Data;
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
using System.Drawing;
using System.Threading;
using Microsoft.Win32;
using System.Globalization;
using System.ComponentModel;

namespace PruebasKonecta.Vistas
{
    /*
     CREADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:1
     @Fecha:28/10/2014
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR EL DETALLE DE LOS BENEFICIOS. EN ESTA VENTANA SE MUESTRA LOS DATOS BÁSICOS DEL BENEFICIO SELECCIONADO. INCLUYENDO MEDIOS DE DIFUSIÓN.
                   EN ESTA VENTANA NO SE MUESTRAN LA LISTA DE KONECTADOS.
    */

    /// <summary>
    /// Interaction logic for vwDetalleBeneficio.xaml
    /// </summary>
    public partial class vwDetalleBeneficio : Page
    {
        //Variables

        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;
        List<string> listCodigos = new List<string>();
        public List<Konecta.Modelo.Konectado> _Listacedulas = new List<Konecta.Modelo.Konectado>();
        List<string> listCedulas = new List<string>();
        List<CedulasRebotadas> listNoKonectado = new List<CedulasRebotadas>();
        List<Konecta.Modelo.Konectado> ListKonectados = new List<Konecta.Modelo.Konectado>();

        long _CodigoBeneficio = 0;
        public Konecta.Modelo.Beneficio beneficio = null;

        public vwDetalleBeneficio(long pCodigoBeneficio)
        {
            InitializeComponent();

            _Principal.ucCargando.Visibility = Visibility.Visible;
            _CodigoBeneficio = pCodigoBeneficio;
            
            CargarBeneficio();
           // validarfechas();
        }


        /// <summary>
        /// Metodo que verifica si el evento aun esta activo para poder modificar la cantidad. el dtpfin no esta trayendo nada
        /// </summary>
        //void validarfechas()
        //{
           
        //    dtpFin.Text = beneficio.FechaVencimiento.ToString();
        //    if (dtpFin.SelectedDate >= DateTime.Today)
        //    {
        //        MessageBox.Show("true");
        //        txtactualizarcantidad.IsEnabled = true;
        //    }
           

        //}


        private void ListMedios_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //_Principal.ucCargando.Visibility = Visibility.Visible;
            CargarDetalleContenido();
        }

        private async void CargarBeneficio()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Func<Konecta.Modelo.Beneficio> funcion = new Func<Konecta.Modelo.Beneficio>(() => reglaNegocio.ObtenerBeneficioPorCodigo(_CodigoBeneficio));
            beneficio = await Task.Run<Konecta.Modelo.Beneficio>(funcion);


            Func<List<Konecta.Modelo.Konectado>> funcionListaKonectados = new Func<List<Konecta.Modelo.Konectado>>(() => reglaNegocio.ObtenerKonectadosBeneficio(_CodigoBeneficio));

            beneficio.Beneficiados = await Task.Run<List<Konecta.Modelo.Konectado>>(funcionListaKonectados);

            //Func<string> funcion2 = new Func<string>(() => reglaNegocio.ObtenerEmpresa(int.Parse(beneficio.Empresa.Codigo.ToString())).Descripcion);
            //txtBoxEmpresa.Text = await Task.Run<string>(funcion2);

            Func<Konecta.Modelo.Empresa> funcion2 = new Func<Konecta.Modelo.Empresa>(() => reglaNegocio.ObtenerEmpresa(int.Parse(beneficio.Empresa.Codigo.ToString())));
            beneficio.Empresa = await Task.Run<Konecta.Modelo.Empresa>(funcion2);
            
            txtBoxEmpresa.Text = beneficio.Empresa.Descripcion;

            txtFechaVencimientoPrevia.Text = beneficio.FechaVencimiento.ToString("dd/MM/yyyy");
            
            //txtBoxFin.Text = beneficio.FechaVencimiento.ToShortDateString();
            dtpInicio.Text = beneficio.FechaInicio.ToString();
            if (dtpInicio.SelectedDate < DateTime.Today)
                dtpInicio.IsEnabled = false;
            dtpInicio.DisplayDateStart = DateTime.Today;
            dtpFin.DisplayDateStart = dtpInicio.SelectedDate;
            //txtBoxInicio.Text = beneficio.FechaInicio.ToShortDateString();
            dtpFin.Text = beneficio.FechaVencimiento.ToString();

            //Se deshabilita el boton para cargar excel de ser el beneficio diferente a 7 PostAsignacion
            if (beneficio.TipoBeneficio.Codigo == 7)
            {
                btnCargarExcel.IsEnabled = true;
            }
            else
            {
                btnCargarExcel.IsEnabled = false;
            }

            btnExcelCedulas.IsEnabled = beneficio.TipoBeneficio.Codigo == 2;

          //codigo para mostrar o no la cantidad dependiendo si el beneficio ya caduco o no o si el beneficiose puede modificar la cantidad.
            if (beneficio.TipoBeneficio.Codigo == 1 || beneficio.TipoBeneficio.Codigo == 4 || beneficio.TipoBeneficio.Codigo == 7)
            {
                if (dtpFin.SelectedDate >= DateTime.Today)
                {
                    txtactualizarcantidad.IsEnabled = true;
                }
                else
                {
                    txtactualizarcantidad.IsEnabled = false;
                } 

            }

            txtBoxNombre.Text = beneficio.Descripcion;
            txtCantidad.Text = beneficio.CantidadDisponible.ToString();
            //Func<string> funcion3 = new Func<string>(() => reglaNegocio.ObtenerTipoBeneficioPorCodigo(int.Parse(beneficio.TipoBeneficio.Codigo.ToString())).Descripcion.ToString());
            //txtBoxTipoBeneficio.Text = await Task.Run<string>(funcion3);

            Func<Konecta.Modelo.TipoBeneficio> funcion3 = new Func<Konecta.Modelo.TipoBeneficio>(() => reglaNegocio.ObtenerTipoBeneficioPorCodigo(int.Parse(beneficio.TipoBeneficio.Codigo.ToString())));
            beneficio.TipoBeneficio = await Task.Run<Konecta.Modelo.TipoBeneficio>(funcion3);
            txtBoxTipoBeneficio.Text = beneficio.TipoBeneficio.Descripcion;

            Func<List<Konecta.Modelo.MedioDifusion>> funcion4 = new Func<List<Konecta.Modelo.MedioDifusion>>(() => reglaNegocio.ObtenerMedioDifusionxBeneficio(beneficio.Codigo));
            //List<Konecta.Modelo.MedioDifusion> listaMedios = await Task.Run<List<Konecta.Modelo.MedioDifusion>>(funcion4);
            beneficio.MediosDifusion = await Task.Run<List<Konecta.Modelo.MedioDifusion>>(funcion4);



            //beneficio.MediosDifusion = listaMedios;
            //listMedios.ItemsSource = listaMedios;
            
            
            //beneficio.MediosDifusion = beneficio.MediosDifusion;
            //listMedios.DataContext = beneficio.MediosDifusion;
            //listMedios.ItemsSource = beneficio.MediosDifusion;
            //listMedios.DisplayMemberPath = "Descripcion";

            
            Binding myBinding = new Binding();
            //set binding parameters if necessary
            myBinding.Source = beneficio.MediosDifusion;
            listMedios.SetBinding(ItemsControl.ItemsSourceProperty, myBinding);
            listMedios.DisplayMemberPath = "Descripcion";


            if (beneficio.MediosDifusion.Count > 0)
                listMedios.SelectedIndex  = 0;

            if (beneficio.Estatus.Codigo == Konecta.Modelo.Beneficio.Cancelado || beneficio.Estatus.Codigo == Konecta.Modelo.Beneficio.Finalizado)
            {
                btnGuardarPromocion.IsEnabled = false;
                btnCancelarPromocion.IsEnabled = false;
            }

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }


    //    string url = string.Empty;

    //    public Uri ImageFilePathUri
    //{
    //    get
    //    {
    //        if (url == string.Empty)
    //            return new Uri (@"E:\Proyectos\Konecta\Dev\Dev\Src\Konecta\Konecta.Escritorio\Konecta.Escritorio\Contenido\Imagenes\galeria-icono.jpg");
    //        return new Uri(url);
    //    }
    //}


        private async void CargarDetalleContenido()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            try
            {
                Konecta.Modelo.MedioDifusion medioSeleccionado = listMedios.SelectedItem as Konecta.Modelo.MedioDifusion;

                //Func<Konecta.Modelo.Beneficio> funcion = new Func<Konecta.Modelo.Beneficio>(() => reglaNegocio.ObtenerBeneficioPorCodigo(_CodigoBeneficio));
                //Konecta.Modelo.Beneficio beneficio = await Task.Run<Konecta.Modelo.Beneficio>(funcion);

                //Func<List<Konecta.Modelo.MedioDifusion>> funcion2 = new Func<List<Konecta.Modelo.MedioDifusion>>(() => reglaNegocio.ObtenerMedioDifusionxBeneficio(beneficio.Codigo));
                //List<Konecta.Modelo.MedioDifusion> listaMedios = await Task.Run<List<Konecta.Modelo.MedioDifusion>>(funcion2);

                //foreach (Konecta.Modelo.MedioDifusion medio in listaMedios)
                foreach (Konecta.Modelo.MedioDifusion medio in beneficio.MediosDifusion)
                {
                    if (medio.Codigo == medioSeleccionado.Codigo)
                    {
                        txtDescripcionPrevia.Text = medio.Contenido.Descripcion;
                        txtBoxDescripcion.Text = medio.Contenido.Descripcion;
                        //Cambio Osmary por actualizacion del modelo
                        //if (medio.Contenido.URL != null && medio.Contenido.URL != string.Empty)
                        if (medio.Contenido.imagen != null)
                        {
                            if (medio.Contenido.imagen.ValorImagen == null)
                                medio.Contenido.imagen = reglaNegocio.ObtenerImagenByArry(medio.Contenido.imagen.Codigo);

                            //imagenPrevia.Source = null;
                            //MostrarImagenUrl(medio.Contenido.URL);
                            //MostrarImagenStream(medio.Contenido.imagen.ValorImagen);

                            //cambio osmary
                            //if (VerificarBytesxImagen(medio.Contenido.byImagen)!=null)
                            if (VerificarBytesxImagen(medio.Contenido.imagen.ValorImagen) != null)
                                //MostrarImagenByte(medio.Contenido.byImagen);
                                MostrarImagenByte(medio.Contenido.imagen.ValorImagen);
                            else
                                if (medio.Contenido.imagen.URL != string.Empty)
                                    MostrarImagenUrl(medio.Contenido.imagen.URL);
                        }
                        else
                        {
                            imagenPrevia.Source = null;
                        }
                    }
                }
                //_Principal.ucCargando.Visibility = Visibility.Collapsed;
            }
            catch (Exception)
            {
                MessageBox.Show("Error mostrando el detalle de los Medios de Difusión.","ERROR");
                throw;
            }
        }



        public void MostrarImagenUrl(string pUrl)
        {
            try
            {

                var c = new System.Net.WebClient();
                var bytes = c.DownloadData(pUrl);
                var ms = new MemoryStream(bytes);

                var bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = ms;
                bi.EndInit();

                //var img = new Image();
                //img.Source = bi;
                //grid.Children.Add(img);

                imagenPrevia.Source = bi;

                //var image = new Image();
                //var fullFilePath = pUrl;

                //BitmapImage imagenBitMap = new BitmapImage();
                //imagenBitMap.BeginInit();
                //imagenBitMap.UriSource = new Uri(fullFilePath, UriKind.Absolute);
                //imagenBitMap.EndInit();

                //imagenPrevia.Source = imagenBitMap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al tratar de mostrar la imagen, la ruta fue modificada o está vacía", "ERROR");
            }
        }



        public void MostrarImagenByte(byte[] pImagenByte)
        {
            try
            {
                string ext = "jpg"; 
                MemoryStream stream = new MemoryStream(pImagenByte); //img is byte array of Image  
                    BitmapDecoder bitmapDecoder = null;  
                    ImageSource imageSource = null;  
                    ImageBrush imgBrush = null;  
 
                    if (stream != null)  
                        stream.Seek(0, SeekOrigin.Begin);  
                    if (ext == "jpg" || ext == "jpeg")  
                    {  
                        bitmapDecoder = new JpegBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.Default);  
                        imageSource = bitmapDecoder.Frames[0];  
                    }  
                    imgBrush = new ImageBrush(imageSource); 

                imagenPrevia.Source = imageSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al tratar de mostrar la imagen, el archivo está vacío", "ERROR");
            }
        }

        public void MostrarImagenStream(Stream pImagenStream)
        {
            try
            {
                var bitMapImagen = new BitmapImage();
                bitMapImagen.BeginInit();
                bitMapImagen.StreamSource = pImagenStream;
                bitMapImagen.CacheOption = BitmapCacheOption.OnLoad;
                bitMapImagen.EndInit();
                bitMapImagen.Freeze();

                imagenPrevia.Source = bitMapImagen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al tratar de mostrar la imagen, el archivo está vacío", "ERROR");
            }
        }

        private byte[] VerificarBytesxImagen(byte[] Imagen)
        {
            int i = 0;
            if (Imagen != null)
            { 
                
                foreach (byte img in Imagen)
                {
                    if (img == 0)
                        i++;
                }
                if (i == Imagen.Length)
                    return null;
            }

            return Imagen;
        }

        private async void btnGuardarPromocion_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult result = MessageBox.Show("Está seguro que desea aplicar los cambios?", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {

                _Principal.ucCargando.Visibility = Visibility.Visible;

                //Application.Current.Shutdown();
                if (txtactualizarcantidad.Text == "")
                {
                    txtactualizarcantidad.Text = "0";
                }

                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                beneficio.Descripcion = txtBoxNombre.Text;
                beneficio.FechaInicio = (DateTime)dtpInicio.SelectedDate;
                beneficio.FechaVencimiento = (DateTime)dtpFin.SelectedDate;
                beneficio.CantidadDisponible = int.Parse(txtCantidad.Text) + int.Parse(txtactualizarcantidad.Text);
                beneficio.CantidadBeneficiados = int.Parse(txtactualizarcantidad.Text);
                //beneficio.Contenido.Descripcion = txtBoxDescripcion.Text;

                //Codigos de Barra
                if (listCodigos.Count == 0)
                    listCodigos = null;

                try
                {

                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarBeneficio(beneficio,listCodigos, ListKonectados);

                    });

                    await Task.WhenAll();
                    _Principal.ucCargando.Visibility = Visibility.Collapsed;
                    MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    Salir();
                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error guardando beneficio", MessageBoxButton.OK, MessageBoxImage.Error);
                    throw;
                }                
            }
        }

        private void btnCancelarPromocion_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult result = MessageBox.Show("Está seguro que desea cancelar el beneficio?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {

                //Application.Current.Shutdown();
            

                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                beneficio.Estatus.Codigo = Konecta.Modelo.Beneficio.Cancelado;
                reglaNegocio.CancelarBeneficio(beneficio.Codigo, MainWindow._Usuario.Codigo);
                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                Salir();
            }
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Salir();
        }


        private async void Salir()
        {
            await Task.WhenAll();
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
            
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwBeneficios pagina = new vwBeneficios();
            navegacion.Navigate(pagina);
        }

        private void btnActualizarContenido_Click(object sender, RoutedEventArgs e)
        {

        }

        private void txtBoxDescripcion_LostFocus(object sender, RoutedEventArgs e)
        {

            //var temp = from medios in beneficio.MediosDifusion
            //             where medios.Codigo == ((Konecta.Modelo.MedioDifusion)listMedios.SelectedItem).Codigo
            //             select medios;
            //Konecta.Modelo.MedioDifusion medio = (Konecta.Modelo.MedioDifusion)temp.First();
            //medio.Contenido.Descripcion = txtBoxDescripcion.Text;

            foreach (Konecta.Modelo.MedioDifusion medio in beneficio.MediosDifusion)
                if (medio.Codigo == ((Konecta.Modelo.MedioDifusion)listMedios.SelectedItem).Codigo)
                { 
                    medio.Contenido.Descripcion = txtBoxDescripcion.Text;
                    break;
                }

            //listMedios.Items.Clear();
            //listMedios.ItemsSource = beneficio.MediosDifusion;
        }

        private void imagenPrevia_MouseDown(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Archivos de imágen (.jpg)|*.jpg"; //"Archivos de imágen (.jpg)|*.jpg|All Files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Multiselect = false;
            bool? archivoEsAceptado = openFileDialog1.ShowDialog();
            if (archivoEsAceptado == true)
            {
                var fileinfo = new FileInfo(openFileDialog1.FileName);
                if (fileinfo.Length <= 262144)
                {
                    imagenPrevia.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
                    imagenPrevia.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
                    //var temp = from medios in beneficio.MediosDifusion
                    //           where medios.Codigo == ((Konecta.Modelo.MedioDifusion)listMedios.SelectedItem).Codigo
                    //           select medios;
                    //Konecta.Modelo.MedioDifusion medio = (Konecta.Modelo.MedioDifusion)temp.First();
                    foreach (Konecta.Modelo.MedioDifusion medio in beneficio.MediosDifusion)
                        if (medio.Codigo == ((Konecta.Modelo.MedioDifusion)listMedios.SelectedItem).Codigo)
                        { 
                            medio.Contenido.imagen.ValorImagen = ObtenerImagenxByte();
                            break;
                        }

                    listMedios.ItemsSource = beneficio.MediosDifusion;
                    //listMedios.UpdateLayout();
                }
                else
                {
                    MessageBox.Show("Imagen de tamaño incorrecto. (Máx 256kbyte)", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }


        private byte[] ObtenerImagenxByte()
        {
            Konecta.Modelo.Imagen imagen = new Konecta.Modelo.Imagen();
            byte[] imagenByte;
            try
            {
                if (imagenPrevia.Source != null)
                {
                    BitmapImage imagenBitMap = imagenPrevia.Source as BitmapImage;

                    MemoryStream memStream = new MemoryStream();
                    JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(imagenBitMap));
                    encoder.Save(memStream);
                    imagenByte = memStream.GetBuffer();
                    return imagenByte;

                    //Stream stImagen = memStream;//imagenBitMap.StreamSource;
                    //imagen.ValorImagen = stImagen;
                    //return imagen;
                }
                else
                    return imagenByte = new byte[1];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la imagen");
            }
            return imagenByte = new byte[1];
        }

        private void dtpInicio_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {

            //var picker = sender as DatePicker;
            //if (picker.SelectedDate > dtpFin.SelectedDate)
            //    e.;
            dtpFin.DisplayDateStart = dtpInicio.SelectedDate;
        }

        private void dtpFin_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            dtpInicio.DisplayDateEnd = dtpFin.SelectedDate;
        }

        private void listMedios_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            listMedios.Items.Refresh();
        }

        private void txtCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key >= Key.D0 && e.Key <= Key.D9 || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void txtactualizarcantidad_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtactualizarcantidad.Text.Trim() == "") txtactualizarcantidad.Text = "0";
        }

        private void btnCargarExcel_Click(object sender, RoutedEventArgs e)
        {
            if (listCodigos.Count != 0)
            {
                listCodigos.Clear();
                btnCargarExcel.Content = "Cargar Excel";

                txtactualizarcantidad.Text = "";
                txtactualizarcantidad.IsReadOnly = false;

            }
            else
            {

                VisorExcel VentanaExcel = new VisorExcel();
                VentanaExcel.ShowDialog();


                if (VentanaExcel.Aceptado == true)
                {
                    listCodigos = VentanaExcel.ListaCodigos;
                    txtactualizarcantidad.Text = VentanaExcel.CantidadCodigos;
                    txtactualizarcantidad.IsReadOnly = true;
                    btnCargarExcel.Content = "Quitar Excel";

                }

            }
             
        }

        public void ExtraerExcel(List<string> listCodigos)
        {

            //Se inicia la busqueda de archivo
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.DefaultExt = ".xlsx";
            openfile.Filter = "(.xlsx)|*.xlsx";

            var browsefile = openfile.ShowDialog();

            if (browsefile == true)
            {

                try
                {

                    string DireccionArchivo = openfile.FileName;

                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();

                    Microsoft.Office.Interop.Excel.Workbook excelBook = excelApp.Workbooks.Open(DireccionArchivo.ToString(), 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                    Microsoft.Office.Interop.Excel.Worksheet excelSheet = (Microsoft.Office.Interop.Excel.Worksheet)excelBook.Worksheets.get_Item(1); ;
                    Microsoft.Office.Interop.Excel.Range excelRange = excelSheet.UsedRange;

                    string strCellData = "";
                    double douCellData;
                    int rowCnt = 0;
                    int colCnt = 0;

                    DataTable tabladatos = new DataTable();

                    for (colCnt = 1; colCnt <= excelRange.Columns.Count; colCnt++)
                    {
                        string strColumn = "";
                        strColumn = (string)(excelRange.Cells[1, colCnt] as Microsoft.Office.Interop.Excel.Range).Value2;
                        tabladatos.Columns.Add(strColumn, typeof(string));

                    }

                    for (rowCnt = 2; rowCnt <= excelRange.Rows.Count; rowCnt++)
                    {
                        string strData = "";

                        for (colCnt = 1; colCnt <= excelRange.Columns.Count; colCnt++)
                        {
                            try
                            {
                                strCellData = (string)(excelRange.Cells[rowCnt, colCnt] as Microsoft.Office.Interop.Excel.Range).Value2;
                                strData += strCellData + "|";

                            }
                            catch (Exception ex)
                            {
                                douCellData = (excelRange.Cells[rowCnt, colCnt] as Microsoft.Office.Interop.Excel.Range).Value2;
                                strData += douCellData.ToString() + "|";
                            }
                        }
                        strData = strData.Remove(strData.Length - 1, 1);
                        tabladatos.Rows.Add(strData.Split('|'));
                        var a = strData.Split('|');
                        listCodigos.Add(a[0]);


                    }

                    txtactualizarcantidad.Text = (excelRange.Rows.Count - 1).ToString();
                    txtactualizarcantidad.IsReadOnly = true;

                    btnCargarExcel.Content = "Quitar Excel";

                    excelBook.Close(true, null, null);
                    excelApp.Quit();

                }
                catch (Exception ex)
                { 
                    MessageBox.Show("Problema al cargar el Archivo Excel, verifique el contenido del archivo", "ERROR"); 
                }


            }



        }

        private void btnCargarCedulas(object sender, RoutedEventArgs e)
        {

            /*
           CREADO
           @Autor: VERONICA SALAZAR
           @Fecha:28/10/2015
           @Descripcion: Es llamada la Ventana de VisorExcel para proceder a extraer los Cedulas del archivo,
           *elimina las cedulas duplicadas que extrae del excel, verifica que las cedulas esten en la base de 
           *datos pero que no esten en el beneficio a modificar para asignarselas, 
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

            beneficio.Beneficiados.Count();   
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
                                if (beneficio.Beneficiados.Count() != 0)
                                {
                                    if (beneficio.Beneficiados.Find(kn => kn.NumeroDocumento == konec.NumeroDocumento) == null && ListKonectados.Find(k=> k.NumeroDocumento==konec.NumeroDocumento)==null)
                                    {
                                        ListKonectados.Add(konec);
                                    }
                                }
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
                    vwVisorExcel.LbNokonectados.Visibility = Visibility.Visible;
                    vwVisorExcel.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando cedulas", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
            txtactualizarcantidad.Text = ListKonectados.Count().ToString();
        }
    }
}
