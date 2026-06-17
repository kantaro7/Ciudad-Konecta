using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Konecta.PrintModule
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        [STAThread()]
        public static void MainPrintModule()
        {
            Konecta.PrintModule.App app = new Konecta.PrintModule.App();
            app.InitializeComponent();
            app.Run();
        }

        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            string s = e.Exception.Message;
            if (!System.Diagnostics.Debugger.IsAttached)
            {
                // NOTE: This will allow the application to continue running after an exception has been thrown
                // but not handled. 
                // For production applications this error handling should be replaced with something that will 
                // report the error to the website and stop the application.
                e.Handled = true;
                //ErrorWindow.CreateNew(e.ExceptionObject);
                MessageBox.Show(e.Exception.Message);
            }
        }
    }
}
