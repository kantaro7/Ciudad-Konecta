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
    /// <summary>
    /// Interaction logic for vwEmpresas.xaml
    /// </summary>
    public partial class vwEmpresas : Page
    {
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;
        public vwEmpresas()
        {
            InitializeComponent();

            _Principal.ucCargando.Visibility = Visibility.Visible;
            CargarEmpresas();
        }

        private void btnAgregarEmpresa_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            vwNuevaEmpresa pagina = new vwNuevaEmpresa();
            navegacion.Navigate(pagina);
        }

        private async void CargarEmpresas()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Func<List<Konecta.Modelo.Empresa>> funcion = new Func<List<Konecta.Modelo.Empresa>>(() => reglaNegocio.ObtenerListaEmpresas());
            List<Konecta.Modelo.Empresa> listaEmpresas = await Task.Run<List<Konecta.Modelo.Empresa>>(funcion);

            int columna = 0;
            int fila = 0;
            RowDefinition nuevaFila;

            foreach (Konecta.Modelo.Empresa empresa in listaEmpresas)
            {
                if (columna == 0)
                {
                    nuevaFila = new RowDefinition();
                    //nuevaFila.Height = new GridLength(0, GridUnitType.Auto);
                    gridEmpresas.RowDefinitions.Insert(gridEmpresas.RowDefinitions.Count - 1, nuevaFila);
                    fila = gridEmpresas.RowDefinitions.Count - 2;
                }
                
                //DockPanel Principal
                DockPanel dockPadre = new DockPanel();
                dockPadre.Style = Application.Current.Resources["DockPadreEmpresa"] as Style;
               
                //Border
                Border border = new Border();
                border.Style = Application.Current.Resources["BorderPromociones"] as Style;
                DockPanel.SetDock(border, Dock.Top);

                //DockPanel Hijo
                DockPanel dockHijo = new DockPanel();
                //dockHijo.Style = Application.Current.Resources["DockHijoPromociones"] as Style;
                border.Child = dockHijo;

                Button lnkBlockNombre = new Button();
                lnkBlockNombre.Style = Application.Current.Resources["LinkBoton"] as Style;
                lnkBlockNombre.FontSize = 20;
                lnkBlockNombre.Content = empresa.Descripcion;
                lnkBlockNombre.Tag = empresa.Codigo;
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                lnkBlockNombre.Click += lnkBlockNombre_Click;
                dockHijo.Children.Add(lnkBlockNombre);

                TextBlock textBlockEstado = new TextBlock();
                textBlockEstado.Style = Application.Current.Resources["TextBlockDatoPromocion"] as Style;
                if (empresa.EsActiva)
                    textBlockEstado.Text = "Estado: Activo";
                else
                {
                    lnkBlockNombre.Style = Application.Current.Resources["LinkBotonInactivo"] as Style;
                    textBlockEstado.Text = "Estado: Inactivo";
                }
                //DockPanel.SetDock(textBlockNombre, Dock.Top);
                dockHijo.Children.Add(textBlockEstado);
                
                dockPadre.Children.Add(border);

                UIElement dockEmpresa = dockPadre;

                Grid.SetRow(dockEmpresa, fila);
                Grid.SetColumn(dockEmpresa, columna);
                //Grid.SetColumnSpan(dockEmpresa, 3);
                gridEmpresas.Children.Add(dockEmpresa);

                if (columna != 2)
                    columna++;
                else
                    columna = 0;

            }
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private void lnkBlockNombre_Click(object sender, RoutedEventArgs e)
        {
            NavigationService navegacion = NavigationService.GetNavigationService(this);
            Vistas.vwDetalleEmpresa pagina = new Vistas.vwDetalleEmpresa(long.Parse(((Button)sender).Tag.ToString()));
            navegacion.Navigate(pagina);
        }
    }
}
