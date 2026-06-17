using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Controls.DataVisualization.Charting;
using System.Threading.Tasks;
using System.Globalization;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR INFORMACIÓN INICIAL DE LOS CONSUMOS. SE POSICIONARON LOS GRÁFICOS Y SE HICIERON PRUEBAS DE COMO CARGAR DATA EN LOS MISMOS.
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:10/10/2014
     @Descripcion: SE ASIGNÓ LA DATA A CADA GRÁFICO. SE AGREGÓ INFORMACIÓN ADICIONAL DE VENTAS POR HORA Y CLIENTES. SE HICIERON CAMBIOS EN LA CANTIDAD DE GRÁFICOS.
    */

    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    /// 
    
    public partial class vwInformacionGeneral : System.Windows.Controls.Page
    {
        //Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        public vwInformacionGeneral()
        {
            InitializeComponent();
            //LineSeries lineSerieBugsReported = chartConsumoxMarca.Series[0] as LineSeries;
            //if (lineSerieBugsReported != null)
            //{
            //    lineSerieBugsReported.ItemsSource = LoadBugReported();
            //}  

            //_Principal.ucCargando.Visibility = Visibility.Visible;
            
            //CargarValoresIniciales();
            //CrearGraficosConsumos();
            //CrearGraficosUnidades();
        }

        private async void CargarValoresIniciales()
        {

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<decimal> funcion = new Func<decimal>(() => reglaNegocio.ObtenerCantidadClientes_MDX(string.Empty));
            decimal clientes = await Task.Run<decimal>(funcion);
            tbClientes.Text = decimal.ToInt64(clientes).ToString("N0");

            tbMarVentasxHoraB.Text = decimal.Parse(await CalcularVentasxHoraxMarca("Consumos")).ToString("n2")+" Bs.";
            tbMarVentasxHoraU.Text = decimal.Parse(await CalcularVentasxHoraxMarca("Unidades")).ToString("n2");
            tbComVentasxHoraB.Text = decimal.Parse(await CalcularVentasxHoraxCompania("Consumos")).ToString("n2")+" Bs.";
            tbComVentasxHoraU.Text = decimal.Parse(await CalcularVentasxHoraxCompania("Unidades")).ToString("n2");
        }

        private async void CrearGraficosUnidades()
        {
            //LineSeries lineUnidadesxMarca = chartConsumoUnidadesxMarca.Series[1] as LineSeries;
            LineSeries lineUnidadesxMarca = chartUnidadesxMarca.Series[0] as LineSeries;
            if (lineUnidadesxMarca != null)
            {
                lineUnidadesxMarca.ItemsSource = await CargarConsumoxMarca("Unidades");
            }

            //BarSeries barUnidadesxCompania = chartUnidadesxCompania.Series[0] as BarSeries;
            ColumnSeries colUnidadesxCompania =chartUnidadesxCompania.Series[0] as ColumnSeries;
            if (colUnidadesxCompania != null)
            {
                colUnidadesxCompania.ItemsSource = await CargarConsumoxCompania("Unidades");
            }

            PieSeries charttoolUnidadesxRamo = new PieSeries();
            charttoolUnidadesxRamo.Title = "Ventas por Ramo (Unid.)";
            charttoolUnidadesxRamo.DependentValuePath = "Cantidad";
            charttoolUnidadesxRamo.IndependentValuePath = "Descripcion";
            charttoolUnidadesxRamo.ItemsSource = await CargarConsumoxRamo("Unidades");
            charttoolUnidadesxRamo.AnimationSequence = AnimationSequence.FirstToLast;
            chartUnidadesxRamo.Series.Add(charttoolUnidadesxRamo);
        }

        private async void CrearGraficosConsumos()
        {
            //LineSeries lineConsumoxMarca = chartConsumoUnidadesxMarca.Series[0] as LineSeries;
            LineSeries lineConsumoxMarca = chartConsumoxMarca.Series[0] as LineSeries;
            if (lineConsumoxMarca != null)
            {
                lineConsumoxMarca.ItemsSource = await CargarConsumoxMarca("Consumos");
            }

            //BarSeries barConsumoxCompania = chartConsumoxCompania.Series[0] as BarSeries;
            ColumnSeries colConsumoxCompania = chartConsumoxCompania.Series[0] as ColumnSeries;
            if (colConsumoxCompania != null)
            {
                colConsumoxCompania.ItemsSource = await CargarConsumoxCompania("Consumos");
            }

            PieSeries charttoolConsumoxRamo = new PieSeries();
            charttoolConsumoxRamo.Title = "Bugs Fixed";
            charttoolConsumoxRamo.DependentValuePath = "Cantidad";
            charttoolConsumoxRamo.IndependentValuePath = "Descripcion";
            charttoolConsumoxRamo.ItemsSource = await CargarConsumoxRamo("Consumos");
            charttoolConsumoxRamo.AnimationSequence = AnimationSequence.FirstToLast;
            //chartConsumoxRamo.Series.Add(BugsReported);
            chartConsumoxRamo.Series.Add(charttoolConsumoxRamo);
        }

        private List<cConsumos> LoadBugReported()
        {
            //BugsReported.Title = "Bugs Reported";
            //List<cConsumos> reportedBugs = new List<cConsumos>();
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-19), 8));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-18), 7));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-15), 22));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-12), 9));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-8), 1));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-7), 12));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-6), 2));
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-1), 8));

            //return reportedBugs;

            return null;

        }

        private async Task<List<cConsumos>> CargarConsumoxMarca(string pTipoValor)
        {

            List<cConsumos> rConsumoxMarca = new List<cConsumos>();
            //reportedBugs.Add(new cConsumos("P1", 1));
            //reportedBugs.Add(new cConsumos("P2", 9));
            //reportedBugs.Add(new cConsumos("P3", 4));
            //reportedBugs.Add(new cConsumos("P4", 23));
            //reportedBugs.Add(new cConsumos("P5", 8));
            //reportedBugs.Add(new cConsumos("P6", 0));
            //reportedBugs.Add(new cConsumos("P7", 1));
            //reportedBugs.Add(new cConsumos("P8", 10));
            //reportedBugs.Add(new cConsumos("P9", 7));

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<List<Konecta.Modelo.Cons_UnidxDescripcion>> funcion = new Func<List<Konecta.Modelo.Cons_UnidxDescripcion>>(() =>reglaNegocio.ObtenerConsumoxMarca_MDX(pTipoValor));

            List<Konecta.Modelo.Cons_UnidxDescripcion> consumos = await Task.Run<List<Konecta.Modelo.Cons_UnidxDescripcion>>(funcion); ;

            int i=0;
            foreach (Konecta.Modelo.Cons_UnidxDescripcion consumo in consumos)
            {
                if (consumo != null)
                {
                    if (consumo.Descripcion.ToString() != string.Empty)
                    {
                            rConsumoxMarca.Add(new cConsumos(consumo.Descripcion, decimal.Parse(consumo.Cons_Unid.ToString("n2"))));
                    }
                }
            }

            return rConsumoxMarca;

        }

        private async Task<List<cConsumos>> CargarConsumoxCompania(string pTipoValor)
        {
            List<cConsumos> rConsumoxCompania = new List<cConsumos>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<List<Konecta.Modelo.Cons_UnidxDescripcion>> funcion = new Func<List<Konecta.Modelo.Cons_UnidxDescripcion>>(() => reglaNegocio.ObtenerConsumoxCompania_MDX(pTipoValor));

            List<Konecta.Modelo.Cons_UnidxDescripcion> consumos = await Task.Run<List<Konecta.Modelo.Cons_UnidxDescripcion>>(funcion);

            foreach (Konecta.Modelo.Cons_UnidxDescripcion consumo in consumos)
            {
                if (consumo != null)
                {
                    if (consumo.ToString() != string.Empty)
                    {
                            rConsumoxCompania.Add(new cConsumos(consumo.Descripcion, decimal.Parse(consumo.Cons_Unid.ToString("n2"))));
                    }
                }
            }

            
            return rConsumoxCompania;
        }

        private async Task<List<cConsumos>> CargarConsumoxRamo(string pTipoValor)
        {
            List<cConsumos> rConsumoxRamo = new List<cConsumos>();

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<List<Konecta.Modelo.Cons_UnidxDescripcion>> funcion = new Func<List<Konecta.Modelo.Cons_UnidxDescripcion>>(() => reglaNegocio.ObtenerConsumosxRamo_MDX(pTipoValor));

            List<Konecta.Modelo.Cons_UnidxDescripcion> consumos = await Task.Run<List<Konecta.Modelo.Cons_UnidxDescripcion>>(funcion) ;

            foreach (Konecta.Modelo.Cons_UnidxDescripcion consumo in consumos)
            {
                if (consumo != null)
                {
                    if (consumo.ToString() != string.Empty)
                    {
                            rConsumoxRamo.Add(new cConsumos(consumo.Descripcion, decimal.Parse(consumo.Cons_Unid.ToString("0,0.00"))));
                    }
                }
            }

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
            return rConsumoxRamo;
        }

        private async Task<string> CalcularVentasxHoraxMarca(string pTipoValor)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Func<decimal> funcion = new Func<decimal>(() => reglaNegocio.ObtenerConsumosxHoraxMarca_MDX(pTipoValor));

            decimal consumos = await Task.Run<decimal>(funcion);
            return consumos.ToString("N");
        }

        private async Task<string> CalcularVentasxHoraxCompania(string pTipoValor)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<decimal> funcion = new Func<decimal>(() => reglaNegocio.ObtenerConsumosxHoraxCompania_MDX(pTipoValor));

            decimal consumos = await Task.Run<decimal>(funcion);
            return consumos.ToString("N");
        }

        private void CrearGraficoLineal()
        {
            //chartConsumoUnidadesxMarca.Series.Clear();

            //LineSeries BugsReported = new LineSeries();
            //BugsReported.Title = "Bugs Reported";
            //BugsReported.DependentValuePath = "Cantidad";
            //BugsReported.IndependentValuePath = "Fecha";
            //BugsReported.AnimationSequence = AnimationSequence.FirstToLast;
            //BugsReported.ItemsSource = LoadBugReported();

            //LineSeries charttoolConsumoxMarca = new LineSeries();
            //charttoolConsumoxMarca.Title = "Bugs Fixed";
            //charttoolConsumoxMarca.DependentValuePath = "Cantidad";
            //charttoolConsumoxMarca.IndependentValuePath = "Descripcion";
            //charttoolConsumoxMarca.ItemsSource = CargarConsumoxMarca();
            //charttoolConsumoxMarca.AnimationSequence = AnimationSequence.FirstToLast;

            //chartConsumoxMarca.Series.Add(BugsReported);
            //chartConsumoxMarca.Series.Add(charttoolConsumoxMarca);
        }

        private void CrearGraficoPastel()
        {
            chartConsumoxRamo.Series.Clear();
            PieSeries BugsReported = new PieSeries();
            BugsReported.Title = "Bugs Reported";
            BugsReported.DependentValuePath = "Cantidad";
            BugsReported.IndependentValuePath = "Fecha";
            BugsReported.AnimationSequence = AnimationSequence.FirstToLast;
            BugsReported.ItemsSource = LoadBugReported();

            
            
        }

    }


    #region Clase Consumos
    public class cConsumos
    {
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }


        public cConsumos(string descripcion, decimal cantidad)
        {
            Descripcion = descripcion;
            Cantidad = cantidad;
        }
    }
#endregion
}