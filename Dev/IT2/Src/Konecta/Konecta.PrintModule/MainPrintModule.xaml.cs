using Microsoft.Win32;
using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;
using System.Windows;
using Konecta.Modelo;
using System.Drawing;
using System.IO;
using System.Timers;
using System.Data;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows.Input;
//using Konecta.VirtualPrint;

namespace Konecta.PrintModule
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainPrintModule : Window
    {
        Konectado konectado;
        BeneficioKonectado[] RetornaBeneficioKonectado;
        Type tipo;
        Assembly Konecta;
        ArrayList RDiemo = new ArrayList();
        string StartupPath = System.AppDomain.CurrentDomain.BaseDirectory;

        object[] Parametros = new object[] { };
        string Metodo = string.Empty;
        Microsoft.Office.Interop.Word._Application oWord = null;
        Microsoft.Office.Interop.Word._Document oDoc;

        DispatcherTimer timer;
        int ctr = 0;

        public MainPrintModule()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 2);
            timer.IsEnabled = true;
            timer.Tick += new EventHandler(timer_Tick);
        }

        void timer_Tick(object sender, EventArgs e)
        {
            ctr++;
            if (ctr > 2)
            {
                ctr = 0;
            }
            PlaySlideShow(ctr);
        }

        private void PlaySlideShow(int ctr)
        {
            
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            string filename = ("Assets/Image/" + ctr + ".jpg");
            image.UriSource = new Uri(filename, UriKind.Relative);
            image.EndInit();
            imgPrincipal.Source = image;
            imgPrincipal.Stretch = Stretch.Uniform;
        }

        [PermissionSetAttribute(SecurityAction.Assert, Name = "FullTrust")]
        public ArrayList BuscarBeneficiokonectado(string Cedula)
        {
            RDiemo = new ArrayList();
            try
            {
                
                Konecta = Assembly.LoadFrom(StartupPath + "\\Konecta.VirtualPrint.exe"); 

                tipo = Konecta.GetType("Konecta.VirtualPrint.Program");
                object instancia = Konecta.CreateInstance("Konecta.VirtualPrint.Program");            

                Parametros = new object[] {Cedula };

                Metodo = "BuscarKonectado";
                object retornoKonectado = tipo.InvokeMember(Metodo, BindingFlags.InvokeMethod, null, instancia, Parametros);
                konectado = (Konectado)retornoKonectado;

                lblNombreCompleto.Content = konectado.NombreCompleto;

                if (konectado.NombreCompleto.Trim() != string.Empty)
                {
                    Parametros = new object[] { Cedula, 1 };
                    Metodo = "BuscarBeneficioKonectado";
                    object retornoBeneficioKonectado = tipo.InvokeMember(Metodo, BindingFlags.InvokeMethod, null, instancia, Parametros);
                    RetornaBeneficioKonectado = (BeneficioKonectado[])retornoBeneficioKonectado;

                    lblCantidadBeneficio.Content = RetornaBeneficioKonectado.Length.ToString();
                }
                else { MessageBox.Show("No se encontraron Beneficios para el Konectado"); }
            }
            catch (Exception ex)
            {
                Registry.CurrentConfig.Close();
                RDiemo.Add("ERROR");
            }
            Registry.CurrentConfig.Close();
            return RDiemo;
        }

        public static bool Confirm(string question)
        {
            bool ret = false;
            if (MessageBox.Show(question, "Konecta ", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                ret = true;
            return ret;

        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            BuscarBeneficiokonectado(txtCedula.Text.Trim());
        }

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (RetornaBeneficioKonectado.Length > 0)
                {
                    RDiemo = new ArrayList();

                    Konecta = Assembly.LoadFrom(StartupPath + "\\Konecta.VirtualPrint.exe");
                    tipo = Konecta.GetType("Konecta.VirtualPrint.Program");
                    object instancia = Konecta.CreateInstance("Konecta.VirtualPrint.Program");

                    ArrayList RetornaTikectKonectado = new ArrayList();

                    foreach (BeneficioKonectado beneficioKonectado in RetornaBeneficioKonectado)
                    {
                        Parametros = new object[] { beneficioKonectado };
                        Metodo = "GenerarTicketBeneficio";
                        object retornoGenerarTicketBeneficio = tipo.InvokeMember(Metodo, BindingFlags.InvokeMethod, null, instancia, Parametros);
                        RetornaTikectKonectado = (ArrayList)retornoGenerarTicketBeneficio;

                        if (RetornaTikectKonectado[0].ToString() == "SUCCESSFUL" || RetornaTikectKonectado[0].ToString() == "ERROR")
                        {
                        reimprimir:
                            string FileName = StartupPath + @"Assets\Image\RM_Logo.bmp"; 
                            object LinkToFile = false;
                            object SaveWithDocument = true;
                            object SaveDocument = false;
                            object Left = 0;
                            object Top = 0;
                            object Width;
                            object Height;

                            if (((ArrayList)RetornaTikectKonectado[3]).Count > 0)
                            {
                                MemoryStream ms = new MemoryStream((byte[])RetornaTikectKonectado[3]);
                                var bitmap = (Bitmap)Bitmap.FromStream(ms);
                                bitmap.Save(FileName);
                                Width = bitmap.Width;
                                Height = bitmap.Height;
                            }
                            else
                            {
                                //var bitmap = Properties.Resources.RM_Logo;
                                var bitmap = (Bitmap)Bitmap.FromFile(FileName);
                                Width = bitmap.Width;
                                Height = bitmap.Height;
                            }
                            
                            object oMissing = System.Reflection.Missing.Value;
                            object oEndOfDoc = "\\endofdoc"; /* \endofdoc is a predefined bookmark */
                           
                            if (oWord == null)
                            oWord = new Microsoft.Office.Interop.Word.Application();
                           
                            oWord.Visible = false;

                            oDoc = oWord.Documents.Add(ref oMissing, ref oMissing, ref oMissing, ref oMissing);

                            oDoc.PageSetup.TextColumns.SetCount(1);
                            oDoc.PageSetup.TextColumns.Parent();
                            //oDoc.PageSetup.TextColumns.Spacing = (float)0.21;

                            //Configuarción de margenes de la Página
                            //oDoc.PageSetup.LeftMargin = (float)0.21;
                            oDoc.PageSetup.TopMargin = (float)0.21;
                            //oDoc.PageSetup.RightMargin = (float)0.21;
                            //oDoc.PageSetup.BottomMargin = (float)0.21;

                            //Configuración del tamaño de la Página
                            oDoc.PageSetup.PageWidth = (float)216;
                            oDoc.PageSetup.PageHeight = (float)630;

                            oDoc.Content.Font.Size = 1;
                            oDoc.Paragraphs.Format.SpaceAfter = 0;
                            oDoc.Paragraphs.Format.SpaceBefore = 0;

                            int size = 10;

                            //Insert a 1 x N table, fill it with data, and make the first row
                            Microsoft.Office.Interop.Word.Table oTable;
                            Microsoft.Office.Interop.Word.Range wrdRng = oDoc.Bookmarks.get_Item(ref oEndOfDoc).Range;
                            
                            oTable = oDoc.Tables.Add(wrdRng, ((ArrayList)RetornaTikectKonectado[2]).Count, 1, ref oMissing, ref oMissing);
                            oTable.Range.ParagraphFormat.SpaceAfter = 0;
                            oTable.Range.ParagraphFormat.SpaceBefore = 0;
                            oTable.Range.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                            oTable.Columns.Width = (float)220;
                            
                            bool FlagPIB = false;
                            bool FlagPFE = false;
                            string FontName = string.Empty;
                            float LeftPadding = 0;
                            float RightPadding = 0;

                            for (int r = 2; r <= ((ArrayList)RetornaTikectKonectado[2]).Count - 1; r++)
                            {
                                if ((((ArrayList)RetornaTikectKonectado[2])[r].ToString() == "PIE"))
                                {  FlagPIB = false; FlagPFE = false; continue; }
                                else
                                {
                                    if ((((ArrayList)RetornaTikectKonectado[2])[r].ToString() == "PFE"))
                                    { FlagPIB = false; FlagPFE = true; continue; }
                                    else
                                    {
                                        if ((((ArrayList)RetornaTikectKonectado[2])[r].ToString() == "PIB"))
                                        { FlagPFE = false; FlagPIB = true; continue; }
                                    }
                                }

                                if ((!FlagPFE) && (!FlagPIB)) { FontName = "Calibri"; size = 10; LeftPadding = 0; RightPadding = 0; }
                                else
                                {
                                    if ((FlagPFE) && (!FlagPIB)) { FontName = "Calibri"; size = 16; LeftPadding = 3; RightPadding = 40; }
                                    else { if ((!FlagPFE) && (FlagPIB)) { FontName = "IDAutomationHC39M"; size = 10; LeftPadding = 0; RightPadding = 0; } }
                                }

                                oTable.Cell(r, 1).Range.Font.Name = FontName;
                                oTable.Cell(r, 1).Range.Text = ((ArrayList)RetornaTikectKonectado[2])[r].ToString();
                                oTable.Cell(r, 1).Range.Font.Size = size;
                                oTable.Cell(r, 1).Row.SpaceBetweenColumns = 0;
                                oTable.Cell(r, 1).Row.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                                oTable.Cell(r, 1).Row.Alignment = Microsoft.Office.Interop.Word.WdRowAlignment.wdAlignRowCenter;
                                oTable.Cell(r, 1).LeftPadding = LeftPadding;
                                oTable.Cell(r, 1).RightPadding = LeftPadding;
                            }

                            oTable.Cell(1, 1).Range.InlineShapes.AddPicture(FileName: FileName, LinkToFile: ref LinkToFile, SaveWithDocument: ref SaveWithDocument, Range: ref oMissing);
                            oTable.Cell(1, 1).Row.Range.Font.Size = size;
                            oTable.Cell(1, 1).Row.Range.Font.Name = "Calibri";
                            oTable.Cell(1, 1).Row.SpaceBetweenColumns = 0;
                            oTable.Cell(1, 1).Row.Cells.VerticalAlignment = Microsoft.Office.Interop.Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                            oTable.Cell(1, 1).Row.Alignment = Microsoft.Office.Interop.Word.WdRowAlignment.wdAlignRowCenter;
                            oTable.Cell(1, 1).LeftPadding = 0;
                            oTable.Cell(1, 1).RightPadding = 0;
                           
                            oDoc.PrintOut(oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing, oMissing);

                            oWord.ActivePrinter = "GP-80250 Series";

                            if (Confirm("¿SE IMPRIMIO CORRECTAMENTE?"))
                            {
                                oDoc.Close(SaveDocument, SaveDocument, SaveDocument);
                                //oWord.Application.Documents.Close(SaveDocument, SaveDocument, SaveDocument);
                                //oWord.Documents.Close(SaveDocument, SaveDocument, SaveDocument);

                                Parametros = new object[] { beneficioKonectado };
                                Metodo = "NotificarBeneficioKonectado";
                                object f = tipo.InvokeMember(Metodo, BindingFlags.InvokeMethod, null, instancia, Parametros);
                            }
                            else { goto reimprimir; }
                        }
                    }
                }
                else { MessageBox.Show("No se puede imprimir ya que no hay beneficios del Konectado"); }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Imprimir: " + ex.Message); 
                //Registry.CurrentConfig.Close();
                RDiemo.Add("ERROR");
            }
            //Registry.CurrentConfig.Close();
            txtCedula.Text = string.Empty;
            lblNombreCompleto.Content = string.Empty;
            lblCantidadBeneficio.Content = string.Empty;
          }

        private void txtCedula_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            if (txtCedula.Text == string.Empty)
                return;

            BuscarBeneficiokonectado(txtCedula.Text.Trim());
        }
      
    }
}
