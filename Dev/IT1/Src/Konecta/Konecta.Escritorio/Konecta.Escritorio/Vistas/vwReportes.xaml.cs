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

namespace PruebasKonecta.Vistas
{
    /// <summary>
    /// Interaction logic for vwReportes.xaml
    /// </summary>
    public partial class vwReportes : Page
    {
        public vwReportes()
        {
            InitializeComponent();
        }

        Konecta.ReglasNegocio.LogicaNegocio LN = new Konecta.ReglasNegocio.LogicaNegocio();
        private void CmbReporte_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<Konecta.Modelo.Reportes> listaReportes = LN.ObtenerListaReportes();

            CmbReporte.SelectedValuePath = "Path";
            CmbReporte.DisplayMemberPath = "Nombre";
            CmbReporte.ItemsSource = listaReportes;
            
        }

        private void btnMostrar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = CmbReporte.SelectedItem.ToString();
            //LN.ObtenerPath(nombre);
            string url = "http://sigopmvsql04/ReportServer/Pages/ReportViewer.aspx?" + CmbReporte.SelectedValue.ToString() + "&rs:Command=Render";
            WbReportes.Navigate(url);
            //foreach (var item in LN.ObtenerPath(nombre))
            //{
            //    //   string url = "http://wscorsis070/ReportServer_WSCORSIS070" + item.Path + "&rs:Command=Render";
            //    // WbReportes.Navigate("http://sigopmvsql04/ReportServer/Pages/ReportViewer.aspx?%2fKONECTA%2fBeneficios+x+Empresa&rs:Command=Render");

            //}

        }
    }
}
