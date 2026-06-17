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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using System.Threading;
using System.ComponentModel;
using System.Windows.Threading;
using Konecta.Modelo;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: LUIS MIGUEL GUEVARA
     @Fecha:06/10/2015
     @Descripcion: CREACIÓN DE VENTANA VISOR EXCEL PARA EXTRAER LOS DATOS QUE POSEE UN ARCHIVO. EXTRAEMOS LOS CODIGOS DE BARRA DEL ARCHIVO SELECCIONADO.
     
     */
    public partial class VisorExcel : Window
    {

        //Variables
        DataTable tabladatos = new DataTable();
        List<string> listcategorias = new List<string>();
        List<string> listCodigos = new List<string>();
        BackgroundWorker SegundoPlano = new BackgroundWorker();  
        public string CantidadCodigos { get; set; }
        public bool Aceptado { get; set; } 
        public List<string> ListaCodigos
        {
            get { return listCodigos; }
            set { listCodigos = value; }
        }

        public VisorExcel()
        {

            InitializeComponent();

        }

        public void AbrirExcel(object sender, DoWorkEventArgs e)
        {
            
            //Se inicia la busqueda de archivo y se especifica el tipo de archivo que solo puede enseñar
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.DefaultExt = ".xlsx";
            openfile.Filter = "(.xlsx)|*.xlsx"; 

            //Es recibida la opcion del Openfile
            var BuscarArchivo = openfile.ShowDialog();


            if (BuscarArchivo == true)
            {
                //Se limpia la lista
                listcategorias.Clear();

                //Se limpia ComboBox
                CboxCategorias.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => { CboxCategorias.ItemsSource = null; }));

                //Deshabilitamos el boton cancelar mientras se carga el archivo excel
                btnCancelarExcel.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => { btnCancelarExcel.IsEnabled = false; }));

                //Deshabilitamos el boton agregar excel
                btnAgregarExcel.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => { btnAgregarExcel.IsEnabled = false; }));


                try
                {
                    //Es tomado el nombre del archivo y la ruta de su directorio
                    string DireccionArchivo = openfile.FileName;

                    //Se Activan las funciones de la Aplicacion Excel de C#
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook excelBook = excelApp.Workbooks.Open(DireccionArchivo.ToString(), 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                    //Es definida la pagina donde se realizara la extrancion
                    Microsoft.Office.Interop.Excel.Worksheet excelSheet = (Microsoft.Office.Interop.Excel.Worksheet)excelBook.Worksheets.get_Item(1); 
                    //Se toma el rango que posee el arhivo Excel en esa Hoja
                    Microsoft.Office.Interop.Excel.Range excelRange = excelSheet.UsedRange;

                    //Definimos las variables para los ciclos de extraccion 
                    string strCellData = "";
                    double douCellData;
                    int rowCnt = 0;
                    int colCnt = 0;
                     

                    //Primera Columna donde estaran los titulos
                    for (colCnt = 1; colCnt <= excelRange.Columns.Count; colCnt++)
                    {

                        string strColumn = "";
                        strColumn = (string)(excelRange.Cells[1, colCnt] as Microsoft.Office.Interop.Excel.Range).Value2;
                        tabladatos.Columns.Add(strColumn, typeof(string));
                        listcategorias.Add(strColumn);

                    }

                    //BarraProceso.Minimum = 0;
                    int total = excelRange.Rows.Count -1;

                     
                    //Datos de las filas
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
                          
                        int porcentaje = (rowCnt * 100) / excelRange.Rows.Count;
                        SegundoPlano.ReportProgress(porcentaje, rowCnt - 1);

                    }
                     
                    //Se cargan las categorias en el Combobox
                    CboxCategorias.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => {CboxCategorias.ItemsSource = listcategorias; })); 
                    
                    //Imprimimos lo que contiene el archivo Excel
                    dtGrid.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => { dtGrid.ItemsSource = tabladatos.DefaultView;  })); 

                    //Se cierra el archivo Excel utilizado
                    excelBook.Close(true, null, null);
                    excelApp.Quit();
                    
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show("Problema al cargar el Archivo Excel, verifique el contenido del archivo", "ERROR");

                    this.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                        (Action)(() => { this.Close();  }));

                }

            } 

        }
         

        private void btnAceptarExcel_Click(object sender, RoutedEventArgs e)
        {

            int posicionCategoria = CboxCategorias.Items.IndexOf(CboxCategorias.SelectedItem); 

            if (posicionCategoria >= 0) {

                
                //Se extraen los codigos de barra donde se hayan seleccionado que esten posicionados
                foreach (DataRow row in tabladatos.Rows) // Loop over the rows.
                {
                    string linea = row[posicionCategoria].ToString();
                    listCodigos.Add(linea);
                } 

                Aceptado = true;
                //Cantidad de codigos
                CantidadCodigos = listCodigos.Count.ToString();
                //Cerramos la ventana    
                this.Close();

            }
            else
            {
                MessageBox.Show("Debe seleccionar el campo del Código", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning); 
            }
             

        }

        private void btnCancelarExcel_Click(object sender, RoutedEventArgs e)
        {
             this.Close();
        }

        private void CboxCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnAgregarExcel_Click(object sender, RoutedEventArgs e)
        {
            SegundoPlano.DoWork += new DoWorkEventHandler(AbrirExcel);
            SegundoPlano.ProgressChanged += new ProgressChangedEventHandler(ActualizaBarra);
            SegundoPlano.RunWorkerCompleted += new RunWorkerCompletedEventHandler(ProcesoCompletado);
            SegundoPlano.WorkerReportsProgress = true;
            SegundoPlano.RunWorkerAsync(); 
              
        }

        void ActualizaBarra(object sender, ProgressChangedEventArgs proceso)
        {
            //Mostramos la barra de proceso y el contador
            BarraProceso.Value = proceso.ProgressPercentage;
            txtBoxCantidad.Text = proceso.UserState.ToString();
            

        }

        void ProcesoCompletado(object sender, RunWorkerCompletedEventArgs e)
        {
            //Habilitamos el boton cancelar luego de haber terminado la carga del excel
            btnCancelarExcel.IsEnabled = true;
            
        }

        public void VerificarCodigos()
        {

            Konecta.ReglasNegocio.LogicaNegocio _objLogicaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            List<Konecta.Modelo.BeneficioKonectado> ListaMisBeneficiosNBO = new List<BeneficioKonectado>();
            Konectado _Konectado = new Konectado();

            ListaMisBeneficiosNBO = _objLogicaNegocio.ObtenerBeneficios(_Konectado, 0, 0);


        }

        private void btnAceptar(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
