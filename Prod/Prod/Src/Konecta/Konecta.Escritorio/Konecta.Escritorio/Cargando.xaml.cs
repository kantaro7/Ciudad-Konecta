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
using System.Threading;
using System.Windows.Threading;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:1
     @Fecha:28/10/2014
     @Descripcion: USERCONTROL QUE MUESTRA UN MENSAJE DE ESPERA MIENTRAS LA INFORMACIÓN SE MUESTRA EN PANTALLA O SE REALIZA UN PROCESO.
    */

    /// <summary>
    /// Interaction logic for Cargando.xaml
    /// </summary>
    public partial class Cargando : UserControl
    {
        public Cargando()
        {
            InitializeComponent();
        }

        //public void  Mostrar()
        //{
        //    Thread newWindowThread = new Thread(new ThreadStart(() =>
        //    {
        //        // Create and show the Window
        //        Cargando tempWindow = new Cargando();
        //        tempWindow.Show();
        //        // Start the Dispatcher Processing
        //        System.Windows.Threading.Dispatcher.Run();
        //    }));
        //    // Set the apartment state
        //    newWindowThread.SetApartmentState(ApartmentState.STA);
        //    // Make the thread a background thread
        //    newWindowThread.IsBackground = true;
        //    // Start the thread
        //    newWindowThread.Start();
        //}

        //public void Cerrar(Cargando tempWindow)
        //{
        //    this.Closed += (s, e) =>
        //    Dispatcher.CurrentDispatcher.BeginInvokeShutdown(DispatcherPriority.Background);
        //}

        //public async void VerCargando(Cargando ventana)
        //{
        //    bool s = await Cargar(ventana);
        //}

        //private async Task<bool> Cargar(Cargando ventana)
        //{
        //    await Task.Delay(2000);
        //    ventana.Show();
        //    return true;
        //}

        //public async void CerrarCargando(Cargando ventana)
        //{
        //    bool s = await Clausurar(ventana);
        //}

        //private async Task<bool> Clausurar(Cargando ventana)
        //{
        //    await Task.Delay(2000);
        //    ventana.Close();
        //    return false;
        //}
    }
}
