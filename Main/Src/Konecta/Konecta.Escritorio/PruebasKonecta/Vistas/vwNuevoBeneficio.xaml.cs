using Microsoft.Win32;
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

namespace Konecta.Escritorio
{
    /// <summary>
    /// Interaction logic for vwNuevaPromocion.xaml
    /// </summary>
    public partial class vwNuevoBeneficio : Page
    {
        //public Konecta.Modelo.TipoBeneficio listaTiposBeneficio;
        public List<Konecta.Modelo.Konectado> ListaBeneficiados = new List<Konecta.Modelo.Konectado>();

        public vwNuevoBeneficio()
        {
            InitializeComponent();
            CargarCombos();
            CargarListas();
        }

        private void TB_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            TextBlock txt = (TextBlock)sender;
            txt.Text = txt.Text.ToUpper();
        }

        private void CargarListas()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            //Tipo Ramos
            List<Konecta.Modelo.Ramo> listaRamos = reglaNegocio.ObtenerListaRamoEmpresa(0,string.Empty);
            ListRamos.ItemsSource = listaRamos;

            //Marcas
            List<Konecta.Modelo.Marca> listaMarcas = reglaNegocio.ObtenerListaMarca();
            ListMarcas.ItemsSource = listaMarcas;

            //Categorias
            List<Konecta.Modelo.Categoria> listaCategorias = reglaNegocio.ObtenerCategoria(0,string.Empty,0,false);
            ListCategorias.ItemsSource = listaCategorias;


        }

        private void CargarCombos()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            //Tipo Beneficios 
            List<Konecta.Modelo.TipoBeneficio> listaTiposBeneficio = reglaNegocio.ObtenerListaTiposBeneficio();
            cmbTipoBeneficio.DisplayMemberPath = "Descripcion";
            cmbTipoBeneficio.SelectedValuePath = "Codigo";
            cmbTipoBeneficio.ItemsSource = listaTiposBeneficio;

            //Empresas Activas
            List<Konecta.Modelo.Empresa> listaEmpresasActivas = reglaNegocio.ObtenerListaEmpresasActivas();
            cmbEmpresa.DisplayMemberPath = "Descripcion";
            cmbEmpresa.SelectedValuePath = "Codigo";
            cmbEmpresa.ItemsSource = listaEmpresasActivas;
            
        }


        private void btnGuardarPromocion_Click(object sender, RoutedEventArgs e)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Beneficio beneficio = new Konecta.Modelo.Beneficio();
            //Contenido
            beneficio.Contenido = new Konecta.Modelo.Contenido();
            beneficio.Contenido.Descripcion = txtDescripcion.Text;
            beneficio.Contenido.CantidadKonects = decimal.Parse( txtBoxCantidadKonects.Text);
            BitmapImage img = (BitmapImage)Imagen.Source;
            beneficio.Contenido.Imagen = BufferFromImage(img);

            //Empresa
            beneficio.Empresa = new Konecta.Modelo.Empresa();
            beneficio.Empresa.Codigo = int.Parse(cmbEmpresa.SelectedValue.ToString());
            //Estatus
            beneficio.Estatus = new Konecta.Modelo.Estatus();
            beneficio.Estatus.Codigo = int.Parse(cmbEmpresa.SelectedValue.ToString());
            //Tipo Beneficio
            beneficio.TipoBeneficio = new Konecta.Modelo.TipoBeneficio();
            beneficio.TipoBeneficio.Codigo = int.Parse(cmbTipoBeneficio.SelectedValuePath);

            beneficio.FechaInicio = (DateTime)dtpInicio.SelectedDate;
            beneficio.FechaVencimiento = (DateTime)dtpFin.SelectedDate;
            beneficio.Titulo = txtBoxNombre.Text;
            
            //USUARIO DE SESION
            //beneficio.UsuarioCreador

            //Regla del beneficio
            beneficio.Regla = new Konecta.Modelo.Regla();
            beneficio.Regla.Descripcion = "BFN-" + txtBoxNombre.Text;
            
            //USUARIO DE SESION
            //beneficio.Regla.Operador
            
            //FILTROS DE LA CONSULTA
            //beneficio.Regla.Filtros
            
            //Beneficiados
            beneficio.Beneficiados = ListaBeneficiados;

            reglaNegocio.InsertarBeneficio(beneficio, null);
        }



        public Byte[] BufferFromImage(BitmapImage imageSource)
        {
            Stream stream = imageSource.StreamSource;
            Byte[] buffer = null;
            if (stream != null && stream.Length > 0)
            {
                using (BinaryReader br = new BinaryReader(stream))
                {
                    buffer = br.ReadBytes((Int32)stream.Length);
                }
            }

            return buffer;
        }

        public static string ImageToByte(FileStream fs)
        {
            byte[] imgBytes = new byte[fs.Length];
            fs.Read(imgBytes, 0, Convert.ToInt32(fs.Length));
            string encodeData = Convert.ToBase64String(imgBytes, Base64FormattingOptions.InsertLineBreaks);
            
            return encodeData;
        }

        private void btnCargarImagen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Archivos de imágen (.jpg)|*.jpg|All Files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.Multiselect = false;
            bool? OK = openFileDialog1.ShowDialog();
            if (OK == true)
            { 
                Imagen.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
                ImagenPrevia.Source = new BitmapImage(new Uri(openFileDialog1.FileName));
            }
        }

        private void btnAnalizarPoblacion_Click(object sender, RoutedEventArgs e)
        {
            //Asignar la lista de beneficiados
        }
    }
}
