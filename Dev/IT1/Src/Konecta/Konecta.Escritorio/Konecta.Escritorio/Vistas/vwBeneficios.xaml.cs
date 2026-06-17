using System;
using System.Collections.Generic;
using System.IO;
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
using System.Drawing;


namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LA LISTA DE BENEFICIOS EXISTENTES POR EMPRESA. SE MUESTRA EL NOMBRE Y FECHAS DE CADA BENEFICIO ACTIVO.
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:03/11/2014
     @Descripcion: SE COLOCÓ QUE SE MOSTRARA EL ESTATUS DE LOS BENEFICIOS. SE CORRIGIÓ UN ERROR CON LAS FECHAS. SE CAMBIARON ALGUNOS MÉTODOS A ASÍNCRONOS.
     */

    /// <summary>
    /// Interaction logic for vwPromociones.xaml
    /// </summary>
    public partial class vwBeneficios : Page
    {
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        public vwBeneficios()
        {
            InitializeComponent();
            
            _Principal.ucCargando.Visibility = Visibility.Visible;

            //------


            cargarempresas(); ///eduardo
            CargarBeneficiosxEmpresa();
        }


        //eduardo Llenado de los combobox 
        void cargarempresas()
        {
            fechainicio.SelectedDate = DateTime.Today;
            fechafinal.SelectedDate = DateTime.Today;


            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            
            List<Konecta.Modelo.Empresa> lstEmpresas = reglaNegocio.ObtenerListaEmpresasActivas();
            Konecta.Modelo.Empresa tmp = new Konecta.Modelo.Empresa() { Codigo = -1, Descripcion = "Todas" };
            lstEmpresas.Insert(0, tmp);
            cmbEmpresas.ItemsSource = lstEmpresas;
            cmbEmpresas.DisplayMemberPath = "Descripcion";
            cmbEmpresas.SelectedValuePath = "Codigo";
            cmbEmpresas.SelectedIndex = 0;


            List<Konecta.Modelo.TipoBeneficio> lstBeneficios = reglaNegocio.ObtenerListaTiposBeneficio();
            Konecta.Modelo.TipoBeneficio tb = new Konecta.Modelo.TipoBeneficio() {Codigo = -1, Descripcion = "Todas"};
            lstBeneficios.Insert(0, tb);
            cmbTipoBeneficios.ItemsSource = lstBeneficios;
            cmbTipoBeneficios.DisplayMemberPath = "Descripcion";
            cmbTipoBeneficios.SelectedValuePath = "Codigo";
            cmbTipoBeneficios.SelectedIndex = 0;


            List<Konecta.Modelo.Estatus> lstestatus = reglaNegocio.ObtenerListaEstatus();

            var lstVarFiltrado = from lstes in lstestatus
                              where lstes.Descripcion.StartsWith("Beneficio -")
                              select lstes;

            List<Konecta.Modelo.Estatus> lstFiltrado = lstVarFiltrado.ToList<Konecta.Modelo.Estatus>();

            Konecta.Modelo.Estatus est = new Konecta.Modelo.Estatus() { Codigo = -1, Descripcion = "Todas" };
            lstFiltrado.Insert(0, est);

            CmbEstatus.ItemsSource = lstFiltrado;
            CmbEstatus.DisplayMemberPath = "Descripcion";
            CmbEstatus.SelectedValuePath = "Codigo";
            CmbEstatus.SelectedIndex = 0;

        }

        void textBlockNombre_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            Vistas.vwDetalleBeneficio pagina = new Vistas.vwDetalleBeneficio(long.Parse(((TextBlock)sender).Tag.ToString()));
            navegacion.Navigate(pagina);
        }

        void lnkBlockNombre_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            Vistas.vwDetalleBeneficio pagina = new Vistas.vwDetalleBeneficio(long.Parse(((Button)sender).Tag.ToString()));
            navegacion.Navigate(pagina);
        }

        private void btnAgregarPromocion_Click(object sender, RoutedEventArgs e)
        {

            NavigationService navegacion = NavigationService.GetNavigationService(this);
            //nav.Navigate(new System.Uri("Page.xaml", UriKind.RelativeOrAbsolute));

            //Vistas.vwOrigenBeneficio pagina = new Vistas.vwOrigenBeneficio();
            //navegacion.Navigate(pagina);

            //vwNuevoBeneficio page = new Vistas.vwOrigenBeneficio  vwNuevoBeneficio();
            //navegacion.Navigate(page);

            vwNuevoBeneficio pagina = new vwNuevoBeneficio(null);
            navegacion.Navigate(pagina);

            //vwNuevaPromocion window = new vwNuevaPromocion();
            //StackPanel sp = new StackPanel { Margin = new Thickness(5) };
            //sp.Children.Add(new TextBlock { Text = message });
            //Button newButton = new Button { Content = "button" };
            //newButton.Click += delegate { window.IsOpen = false; parent.IsEnabled = true; };
            //sp.Children.Add(newButton);
            //sp.Children.Add(new Slider { Minimum = 0, Maximum = 50, Value = 25, Width = 100 });
            //window.Child = new Border
            //{
            //    Background = Brushes.White,
            //    BorderBrush = Brushes.Black,
            //    BorderThickness = new Thickness(2),
            //    Child = sp
            //};
            //window.PlacementTarget = parent;
            //window.Placement = PlacementMode.Center;
            //window.IsOpen = true;
            //parent.IsEnabled = false;
        }

        private async void CargarBeneficiosxEmpresa()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Func<List<Konecta.Modelo.Empresa>> funcion = new Func<List<Konecta.Modelo.Empresa>>(() => reglaNegocio.ObtenerListaEmpresasActivas());
            List<Konecta.Modelo.Empresa> empresasActivas = await Task.Run<List<Konecta.Modelo.Empresa>>(funcion);

            if (long.Parse(cmbEmpresas.SelectedValue.ToString()) != -1)
            {
                var listaResultado = from itEmpresa in empresasActivas
                                     where itEmpresa.Codigo == long.Parse(cmbEmpresas.SelectedValue.ToString()) 
                                     select itEmpresa;

                List<Konecta.Modelo.Empresa> emprTemp = new List<Konecta.Modelo.Empresa>();

                foreach (Konecta.Modelo.Empresa empre in listaResultado)
                {
                    emprTemp.Add(empre);
                }

                empresasActivas = emprTemp;
   

            }
            
            foreach (Konecta.Modelo.Empresa empresa in empresasActivas)
            {
                Func<List<Konecta.Modelo.Beneficio>> funcion2 = new Func<List<Konecta.Modelo.Beneficio>>(() => reglaNegocio.ObtenerBeneficioMesEmpresa(empresa.Codigo));
                List<Konecta.Modelo.Beneficio> beneficios = await Task.Run<List<Konecta.Modelo.Beneficio>>(funcion2);


                ///codigo eduardo velasquez para filtrar el beneficio////
                if (long.Parse(cmbTipoBeneficios.SelectedValue.ToString()) != -1)
                {

                    var listaResultados = from itBeneficio in beneficios
                                          where itBeneficio.TipoBeneficio.Codigo == long.Parse(cmbTipoBeneficios.SelectedValue.ToString())
                                          select itBeneficio;



                    List<Konecta.Modelo.Beneficio> beneTemp = new List<Konecta.Modelo.Beneficio>();

                    foreach (Konecta.Modelo.Beneficio empre in listaResultados)
                    {
                        beneTemp.Add(empre);
                    }

                    beneficios = beneTemp;

                }



                ///codigo eduardo velasquez para filtrar por el estatus//// 
                if (long.Parse(CmbEstatus.SelectedValue.ToString()) != -1)
                {

                    var listaResultados = from itestatus in beneficios
                                          where itestatus.Estatus.Codigo == long.Parse(CmbEstatus.SelectedValue.ToString())
                                          select itestatus;



                    List<Konecta.Modelo.Beneficio> estatusTemp = new List<Konecta.Modelo.Beneficio>();

                    foreach (Konecta.Modelo.Beneficio empre in listaResultados)
                    {
                        estatusTemp.Add(empre);
                    }

                    beneficios = estatusTemp;

                }
                ///codigo para validar las fechas/////
                ///

                if (chkFiltroFecha.IsChecked == true)
                {
                    if (fechainicio.SelectedDate <= fechafinal.SelectedDate)
                    {
                        var listaresultados = from itfechas in beneficios
                                              where (itfechas.FechaInicio >= fechainicio.SelectedDate && itfechas.FechaInicio <= fechafinal.SelectedDate)
                                              || (itfechas.FechaVencimiento >= fechainicio.SelectedDate && itfechas.FechaVencimiento <= fechafinal.SelectedDate)
                                              || (fechainicio.SelectedDate >= itfechas.FechaInicio && fechainicio.SelectedDate <= itfechas.FechaVencimiento)
                                              || (fechafinal.SelectedDate >= itfechas.FechaInicio && fechafinal.SelectedDate <= itfechas.FechaVencimiento)
                                              select itfechas;

                        List<Konecta.Modelo.Beneficio> fechaTemp = new List<Konecta.Modelo.Beneficio>();

                        foreach (Konecta.Modelo.Beneficio empre in listaresultados)
                        {
                            fechaTemp.Add(empre);
                        }
                        beneficios = fechaTemp;
                    }
                }
                if (beneficios.Count > 0)
                {

                    RowDefinition nuevaFila = new RowDefinition();
                    nuevaFila.Height = new GridLength(0, GridUnitType.Auto);
                    gridPromociones.RowDefinitions.Insert(gridPromociones.RowDefinitions.Count - 1, nuevaFila);

                    //Descripción de la empresa
                    TextBlock txtEmpresa = new TextBlock();
                    txtEmpresa.Style = Application.Current.Resources["TextBlockEmpresa"] as Style;
                    txtEmpresa.Text = empresa.Descripcion;
                    UIElement uiTxtEmpresa = txtEmpresa;
                    Grid.SetRow(uiTxtEmpresa, gridPromociones.RowDefinitions.Count - 2);
                    Grid.SetColumn(uiTxtEmpresa, 0);
                    Grid.SetColumnSpan(uiTxtEmpresa, 3);
                    gridPromociones.Children.Add(uiTxtEmpresa);
                    PintarBeneficios(beneficios);
                }

            }
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private void PintarBeneficios(List<Konecta.Modelo.Beneficio> beneficios)
        {
            int columna = 0;
            int fila = 0;
            RowDefinition nuevaFila;
            Konecta.ReglasNegocio.LogicaNegocio ReglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            foreach (Konecta.Modelo.Beneficio beneficio in beneficios)
            {

                if (columna == 0)
                {
                    nuevaFila = new RowDefinition();
                    //nuevaFila.Height = new GridLength(0, GridUnitType.Auto);
                    gridPromociones.RowDefinitions.Insert(gridPromociones.RowDefinitions.Count - 1, nuevaFila);
                    fila = gridPromociones.RowDefinitions.Count - 2;
                }

                //DockPanel Principal
                DockPanel dockPadre = new DockPanel();
                dockPadre.Style = Application.Current.Resources["DockPadrePromociones"] as Style;
               
                //Border
                Border border = new Border();
                border.Style = Application.Current.Resources["BorderPromociones"] as Style;
                DockPanel.SetDock(border, Dock.Top);

                //DockPanel Hijo
                DockPanel dockHijo = new DockPanel();
                //dockHijo.Style = Application.Current.Resources["DockHijoPromociones"] as Style;
                border.Child = dockHijo;


                //TextBlock Descrpción Promoción
                //TextBlock textBlockNombre = new TextBlock();
                //textBlockNombre.Style = Application.Current.Resources["TextBlockTituloPromocion"] as Style;
                //textBlockNombre.Text = beneficio.Descripcion;
                //textBlockNombre.Tag = beneficio.Codigo;
                ////DockPanel.SetDock(textBlockNombre, Dock.Top);
                //textBlockNombre.MouseLeftButtonDown += textBlockNombre_MouseLeftButtonDown;
                //dockHijo.Children.Add(textBlockNombre);

                //Prueba link

                Button lnkBlockNombre = new Button();
                lnkBlockNombre.Style = Application.Current.Resources["LinkBoton"] as Style;
                lnkBlockNombre.FontSize = 18;
                lnkBlockNombre.Content = beneficio.Descripcion;
                lnkBlockNombre.Tag = beneficio.Codigo;
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                lnkBlockNombre.Click += lnkBlockNombre_Click;
                dockHijo.Children.Add(lnkBlockNombre);

                //TextBlock Desde - hasta
                TextBlock textBlockDesde = new TextBlock();
                textBlockDesde.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                textBlockDesde.Text = "Desde: " + beneficio.FechaInicio.ToString("dd/MM/yyyy")+" Hasta: " 
                + beneficio.FechaVencimiento.ToString("dd/MM/yyyy");
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockDesde);

                //TextBlock Fecha Creacion
                TextBlock textBlockCreacion = new TextBlock();
                textBlockCreacion.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                textBlockCreacion.Text = "Fecha de Creación: " + beneficio.FechaCreacion.ToString("dd/MM/yyyy");
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockCreacion);

                //TextBlock Tipo
                TextBlock textBlockTipo = new TextBlock();
                textBlockTipo.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                textBlockTipo.Text = "Tipo: " + beneficio.TipoBeneficio.Descripcion;
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockTipo);

                //TextBlock Estatus 
                TextBlock textBlockEstatus = new TextBlock();
                textBlockEstatus.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;              
                if (beneficio.Estatus.Descripcion != null)
                {
                    textBlockEstatus.Text ="Estatus: " + beneficio.Estatus.Descripcion;                  
                }
                else
                {
                  textBlockEstatus.Text = "Estatus: " + ReglaNegocio.ObtenerEstatus(int.Parse(beneficio.Estatus.Codigo.ToString())).Descripcion;                  
                }

                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockEstatus);

                //if (beneficio.Contenido != null)
                //{
                //    ////Imagen Promoción
                //    ////Image imagen = new Image();
                //    //System.Windows.Media.Imaging.BitmapImage imagen = LoadImage(beneficio.Contenido.Imagen);
                //    //imagen = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                //    //DockPanel.SetDock(imagen, Dock.Top);

                //}

                dockPadre.Children.Add(border);

                UIElement dockPromocion = dockPadre;
                Grid.SetRow(dockPromocion, fila);
                Grid.SetColumn(dockPromocion, columna);
                gridPromociones.Children.Add(dockPromocion);
                if (columna != 2)
                    columna++;
                else
                    columna = 0;

            }


        }



        private RowDefinition NuevaFila()
        {
            RowDefinition nuevaFila = new RowDefinition();
            nuevaFila.Height = new GridLength(0, GridUnitType.Auto);
            gridPromociones.RowDefinitions.Insert(gridPromociones.RowDefinitions.Count - 1, nuevaFila);
            return nuevaFila;
        }

        private static BitmapImage cargarImagen(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var memoria = new MemoryStream(imageData))
            {
                memoria.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = memoria;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //codigo para vallidar que les fechas final no sea menor a la de entrada//
            if (fechainicio.SelectedDate <=  fechafinal.SelectedDate) {
                gridPromociones.Children.Clear();
                CargarBeneficiosxEmpresa();
            }
            else
            {
                MessageBox.Show("La fecha Final no puede ser menor a la fecha inicial");
            }
        }

        

        ////Icono de Categoria 1era columna
        //Image icono1 = new Image();
        //icono1.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\PruebasKonecta\PruebasKonecta\Contenido\Imagenes\icCategorias\fried.png"));
        //icono1.Style = Application.Current.Resources["IconoCategoria"] as Style;
        //UIElement uiIcono1 = icono1;
        //Grid.SetRow(uiIcono1, indice);
        //Grid.SetColumn(uiIcono1, 0);
        //gridPromociones.Children.Add(uiIcono1);


        ////Descripción de Categoria 1era columna
        //TextBlock categoria1 = new TextBlock();
        //categoria1.Style = Application.Current.Resources["DesCategoria"] as Style;
        //categoria1.Text = "Pescaderia";
        //UIElement uiCategoria = categoria1;
        //Grid.SetRow(uiCategoria, indice);
        //Grid.SetColumn(uiCategoria, 1);
        //gridPromociones.Children.Add(uiCategoria);


        ////Monto de Categoria 1era columna
        //TextBlock monto1 = new TextBlock();
        //monto1.Style = Application.Current.Resources["MontoCategoria"] as Style;
        //monto1.Text = "0.000.000.000 BS";
        //UIElement uiMonto1 = monto1;
        //Grid.SetRow(uiMonto1, indice);
        //Grid.SetColumn(uiMonto1, 2);
        //gridPromociones.Children.Add(uiMonto1);



        ////Icono de Categoria 2da columna
        //Image icono2 = new Image();
        //icono2.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\PruebasKonecta\PruebasKonecta\Contenido\Imagenes\icCategorias\fried.png"));
        //icono2.Style = Application.Current.Resources["IconoCategoria"] as Style;
        //UIElement uiIcono2 = icono2;
        //Grid.SetRow(uiIcono2, indice);
        //Grid.SetColumn(uiIcono2, 3);
        //gridPromociones.Children.Add(uiIcono2);


        ////Descripción de Categoria 2da columna
        //TextBlock categoria2 = new TextBlock();
        //categoria2.Style = Application.Current.Resources["DesCategoria"] as Style;
        //categoria2.Text = "Pescaderia";
        //UIElement uiCategoria2 = categoria2;
        //Grid.SetRow(uiCategoria2, indice);
        //Grid.SetColumn(uiCategoria2, 4);
        //gridPromociones.Children.Add(uiCategoria2);


        ////Monto de Categoria 2da columna
        //TextBlock monto2 = new TextBlock();
        //monto2.Style = Application.Current.Resources["MontoCategoria"] as Style;
        //monto2.Text = "0.000.000.000 BS";
        //UIElement uiMonto2 = monto2;
        //Grid.SetRow(uiMonto2, indice);
        //Grid.SetColumn(uiMonto2, 5);
        //gridPromociones.Children.Add(uiMonto2);

        ////UIElement editControl = CreateEditControl();
        ////Grid.SetRow(editControl, indice);
        ////Grid.SetColumn(editControl, 1);
        ////Grid.SetColumnSpan(editControl, 1);
        ////GridCategoriasPatron.Children.Add(editControl);

        ////Button addButton = new Button();
        ////addButton.Content = "Add";
        ////addButton.Click += new RoutedEventHandler(b_Click);
        ////Grid.SetRow(addButton, indice);
        ////Grid.SetColumn(addButton, 0);
        ////GridCategoriasPatron.Children.Add(addButton);
        ////addButton.Tag = editControl;

       

    }
}
