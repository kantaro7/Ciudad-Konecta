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

namespace Konecta.Escritorio
{
    /// <summary>
    /// Interaction logic for vwPromociones.xaml
    /// </summary>
    public partial class vwBeneficios : Page
    {
        public vwBeneficios()
        {
            InitializeComponent();
            CargarBeneficiosxEmpresa();
        }



        private void CargarBeneficiosxEmpresa()
        { 
           Konecta.ReglasNegocio.LogicaNegocio ReglaNegocio  = new Konecta.ReglasNegocio.LogicaNegocio();
           List<Konecta.Modelo.Empresa> EmpresasActivas = ReglaNegocio.ObtenerListaEmpresasActivas();

            foreach(Konecta.Modelo.Empresa empresa in EmpresasActivas)
            {


                List<Konecta.Modelo.Beneficio> beneficios = ReglaNegocio.ObtenerBeneficioMesEmpresa(empresa.Codigo);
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

        }


        private void PintarBeneficios(List<Konecta.Modelo.Beneficio> beneficios)
        {
            int columna = 0;
            int fila = 0;
            RowDefinition nuevaFila;

            foreach(Konecta.Modelo.Beneficio beneficio in beneficios)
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
                TextBlock textBlockNombre = new TextBlock();
                textBlockNombre.Style = Application.Current.Resources["TextBlockTituloPromocion"] as Style;
                textBlockNombre.Text = beneficio.Descripcion;
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockNombre);

                //TextBlock Desde
                TextBlock textBlockDesde = new TextBlock();
                textBlockDesde.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                textBlockDesde.Text = beneficio.FechaInicio.ToString("dd/MM/yyyy");
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockDesde);

                //TextBlock Hasta
                TextBlock textBlockHasta = new TextBlock();
                textBlockHasta.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                textBlockHasta.Text = beneficio.FechaVencimiento.ToString("dd/MM/yyyy");
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockHasta);

                if (beneficio.Contenido != null)
                {
                    ////Imagen Promoción
                    ////Image imagen = new Image();
                    //System.Windows.Media.Imaging.BitmapImage imagen = LoadImage(beneficio.Contenido.Imagen);
                    //imagen = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                    //DockPanel.SetDock(imagen, Dock.Top);

                }

                dockPadre.Children.Add(border);

                UIElement dockPromocion = dockPadre ;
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



        ////Icono de Categoria 1era columna
        //Image icono1 = new Image();
        //icono1.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\Konecta.Escritorio\Konecta.Escritorio\Contenido\Imagenes\icCategorias\fried.png"));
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
        //icono2.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\Konecta.Escritorio\Konecta.Escritorio\Contenido\Imagenes\icCategorias\fried.png"));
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

        private static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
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



        private void btnAgregarPromocion_Click(object sender, RoutedEventArgs e)
        {

            NavigationService nav = NavigationService.GetNavigationService(this);
            //nav.Navigate(new System.Uri("Page.xaml", UriKind.RelativeOrAbsolute));


            vwNuevoBeneficio page = new vwNuevoBeneficio();
            nav.Navigate(page);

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
    }
}
