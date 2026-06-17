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

namespace Konecta.Escritorio
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>

    public partial class vwInformacionGeneral : System.Windows.Controls.Page
    {
        public vwInformacionGeneral()
        {
            InitializeComponent();


            LineSeries lineSerieBugsReported = chartBugs.Series[0] as LineSeries;
            if (lineSerieBugsReported != null)
            {
                lineSerieBugsReported.ItemsSource = LoadBugReported();
            }

            LineSeries lineSeriedBugsFixed = chartBugs.Series[1] as LineSeries;
            if (lineSeriedBugsFixed != null)
            {
                lineSeriedBugsFixed.ItemsSource = LoadBugFixed();
            }

            CrearGraficoPastel();
        }

        private List<BugsReported> LoadBugReported()
        {
            //BugsReported.Title = "Bugs Reported";
            //List<BugsReported> reportedBugs = new List<BugsReported>();
            //reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-20), 3));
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

        private List<BugsReported> LoadBugFixed()
        {

            List<BugsReported> reportedBugs = new List<BugsReported>();
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-20), 1));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-19), 9));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-18), 4));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-15), 23));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-12), 8));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-8), 0));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-7), 1));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-6), 10));
            reportedBugs.Add(new BugsReported(DateTime.Now.AddDays(-1), 7));

            return reportedBugs;
        }

        private void CrearGraficoLineal()
        {
            chartBugs.Series.Clear();
            LineSeries BugsReported = new LineSeries();
            BugsReported.Title = "Bugs Reported";
            BugsReported.DependentValuePath = "Cantidad";
            BugsReported.IndependentValuePath = "Fecha";
            BugsReported.AnimationSequence = AnimationSequence.FirstToLast;
            BugsReported.ItemsSource = LoadBugReported();

            LineSeries BugsFixed = new LineSeries();
            BugsFixed.Title = "Bugs Fixed";
            BugsFixed.DependentValuePath = "Cantidad";
            BugsFixed.IndependentValuePath = "Fecha";
            BugsFixed.ItemsSource = LoadBugFixed();
            BugsFixed.AnimationSequence = AnimationSequence.FirstToLast;

            chartBugs.Series.Add(BugsReported);
            chartBugs.Series.Add(BugsFixed);
        }

        private void CrearGraficoPastel()
        {
            Pie.Series.Clear();
            PieSeries BugsReported = new PieSeries();
            BugsReported.Title = "Bugs Reported";
            BugsReported.DependentValuePath = "Cantidad";
            BugsReported.IndependentValuePath = "Fecha";
            BugsReported.AnimationSequence = AnimationSequence.FirstToLast;
            BugsReported.ItemsSource = LoadBugReported();

            PieSeries BugsFixed = new PieSeries();
            BugsFixed.Title = "Bugs Fixed";
            BugsFixed.DependentValuePath = "Cantidad";
            BugsFixed.IndependentValuePath = "Fecha";
            BugsFixed.ItemsSource = LoadBugFixed();
            BugsFixed.AnimationSequence = AnimationSequence.FirstToLast;
            Pie.Series.Add(BugsReported);
            Pie.Series.Add(BugsFixed);
            
        }

    }

    public class BugsReported
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }


        public BugsReported(DateTime fecha, int cantidad)
        {
            Fecha = fecha;
            Cantidad = cantidad;
        }
    }
}