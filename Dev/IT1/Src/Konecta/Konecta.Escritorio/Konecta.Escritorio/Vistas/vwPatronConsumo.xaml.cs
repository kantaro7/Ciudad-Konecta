using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Data;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LOS PATRONES DE CONSUMO. DISEÑO Y POSICIONAMIENTO DE COMPONENTES PARA INCLUIR LOS PATRONES.
                   CREACIÓN DE COMPONENTES EN TIEMPO DE EJECUCIÓN.
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:16/10/2014
     @Descripcion: SE CARGA LA DATA DE LOS PATRONES GENERALES.
    */

    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class vwPatronConsumo : System.Windows.Controls.Page
    {
        //Variables

        //private readonly PagingCollectionView _cview;
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        public vwPatronConsumo()
        {
            InitializeComponent();
            _Principal.ucCargando.Visibility = Visibility.Visible;
            ObtenerPatronGeneral(0);
            QuitarResaltadoPatron();
            ResaltarPatron(0);
        }

        private void CargarValoresGenerales(string pConsumos, string pNumeroPersonas)
        {
            tbCantidadPersonas.Text = pNumeroPersonas;
            tbConsumoTotal.Text = pConsumos + " Bs.";
        }

        private async void ObtenerPatronGeneral(int pNumeroPatron)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglasNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            Func<DataSet> funcion = new Func<DataSet>(() => reglasNegocio.ObtenerPatrones(1));

            DataSet dsPatrones = await Task.Run<DataSet>(funcion);

            int cantidad = 0;
            if (pNumeroPatron != -1)
            {
                List<cAuxiliar> auxCategorias = new List<cAuxiliar>();
                DataRow dr = dsPatrones.Tables[0].Rows[pNumeroPatron];
                int i=0, par=0;
                foreach (DataColumn dc in dsPatrones.Tables[0].Columns)
                {

                    if (dc.Caption != "id" && dc.Caption != "TOTALCONSUMOPATRON" && dc.Caption != "NPERSONAS")
                    {
                        decimal valorConsumos = decimal.Parse(dr[i].ToString());
                        if (valorConsumos > 0)
                        {
                            foreach (DataRow drC in dsPatrones.Tables[1].Rows)
                            {
                                if (drC["Cod_Categoria"].ToString() == dc.Caption.ToString())
                                {
                                    cAuxiliar categoria = new cAuxiliar();
                                    categoria.Descripcion = drC["Des_Categoria"].ToString();
                                    categoria.NombreImagen = drC["img"].ToString();
                                    categoria.Codigo = i;
                                    auxCategorias.Add(categoria);
                                    par++;
                                }

                                if (par > 1)
                                {
                                    par = 0;
                                    CrearFilaPatron(auxCategorias[0].NombreImagen, auxCategorias[0].Descripcion, decimal.Parse(dr[auxCategorias[0].Codigo].ToString()).ToString("n2"), auxCategorias[1].NombreImagen, auxCategorias[1].Descripcion, decimal.Parse(dr[auxCategorias[1].Codigo].ToString()).ToString("n2"));
                                    auxCategorias.Clear();
                                }

                            }
                            cantidad++;
                        }
                    }
                    i++;
                }
                CargarValoresGenerales(decimal.Parse(dr["TOTALCONSUMOPATRON"].ToString()).ToString("n2"), dr["NPERSONAS"].ToString());
                int ver=cantidad;
            }
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private void CrearFilaPatron(string pImgPrimera, string pCategoriaPrimera, string pConsumoPrimera, string pImgSegunda, string pCategoriaSegunda, string pConsumoSegunda)
        {
            RowDefinition nuevaFila = new RowDefinition();
            nuevaFila.Height = new GridLength(0,GridUnitType.Auto);
            gridCategoriasPatron.RowDefinitions.Insert(gridCategoriasPatron.RowDefinitions.Count - 1, nuevaFila);
            int indice = gridCategoriasPatron.RowDefinitions.Count - 2;


            //Icono de Categoria 1era columna
            Image icono1 = new Image();
            //icono1.Source = new BitmapImage(new Uri(@"/Contenido/Imagenes/icCategorias/fried.png", UriKind.Relative));
            icono1.Source = new BitmapImage(new Uri(@"/Contenido/Imagenes/icCategorias/"+pImgPrimera, UriKind.Relative));
            icono1.Style = Application.Current.Resources["IconoCategoria"] as Style;
            UIElement uiIcono1 = icono1;
            Grid.SetRow(uiIcono1, indice);
            Grid.SetColumn(uiIcono1, 0);
            gridCategoriasPatron.Children.Add(uiIcono1);


            //Descripción de Categoria 1era columna
            TextBlock categoria1 = new TextBlock();
            categoria1.Style = Application.Current.Resources["DesCategoria"] as Style;
            //categoria1.Text = "Pescaderia";}
            categoria1.Text = pCategoriaPrimera;
            UIElement uiCategoria = categoria1;
            Grid.SetRow(uiCategoria, indice);
            Grid.SetColumn(uiCategoria, 1);
            gridCategoriasPatron.Children.Add(uiCategoria);


            //Monto de Categoria 1era columna
            TextBlock monto1 = new TextBlock();
            monto1.Style = Application.Current.Resources["MontoCategoria"] as Style;
            //monto1.Text = "0.000.000.000 BS";
            monto1.Text = pConsumoPrimera+" Bs.";
            UIElement uiMonto1 = monto1;
            Grid.SetRow(uiMonto1, indice);
            Grid.SetColumn(uiMonto1, 2);
            gridCategoriasPatron.Children.Add(uiMonto1);



            //Icono de Categoria 2da columna
            Image icono2 = new Image();
            icono2.Source = new BitmapImage(new Uri(@"/Contenido/Imagenes/icCategorias/"+pImgSegunda, UriKind.Relative));
            icono2.Style = Application.Current.Resources["IconoCategoria"] as Style;
            UIElement uiIcono2 = icono2;
            Grid.SetRow(uiIcono2, indice);
            Grid.SetColumn(uiIcono2, 3);
            gridCategoriasPatron.Children.Add(uiIcono2);


            //Descripción de Categoria 2da columna
            TextBlock categoria2 = new TextBlock();
            categoria2.Style = Application.Current.Resources["DesCategoria"] as Style;
            categoria2.Text = pCategoriaSegunda;
            UIElement uiCategoria2 = categoria2;
            Grid.SetRow(uiCategoria2, indice);
            Grid.SetColumn(uiCategoria2, 4);
            gridCategoriasPatron.Children.Add(uiCategoria2);


            //Monto de Categoria 2da columna
            TextBlock monto2 = new TextBlock();
            monto2.Style = Application.Current.Resources["MontoCategoria"] as Style;
            monto2.Text = pConsumoSegunda + " Bs.";
            UIElement uiMonto2 = monto2;
            Grid.SetRow(uiMonto2, indice);
            Grid.SetColumn(uiMonto2, 5);
            gridCategoriasPatron.Children.Add(uiMonto2);


        }

        void CargarPatron_Click(object sender, RoutedEventArgs e)
        {
            //CrearFilaPatron();
            _Principal.ucCargando.Visibility = Visibility.Visible;

            int numPatron = int.Parse(((TextBlock)sender).Tag.ToString());
            tbNombrePatron.Text = ((TextBlock)sender).Text.ToString();
            gridCategoriasPatron.Children.Clear();
            ObtenerPatronGeneral(numPatron);
            QuitarResaltadoPatron();
            ResaltarPatron(numPatron);
            
            //Control button = (Control)sender;
            //UIElement editControl = (UIElement)button.Tag;
            //GridCategoriasPatron.Children.Remove(button);
            //Grid.SetColumn(editControl, 0);
            //Grid.SetColumnSpan(editControl, 2);
        }



        private UIElement CreateEditControl()
        {
            return new TextBox();
        }

        //private void OnNextClicked(object sender, RoutedEventArgs e)
        //{
        //    this._cview.MoveToNextPage();
        //}

        //private void OnPreviousClicked(object sender, RoutedEventArgs e)
        //{
        //    this._cview.MoveToPreviousPage();
        //}

        //public class PagingCollectionView : CollectionView
        //{
        //    private readonly System.Collections.IList _innerList;
        //    private readonly int _itemsPerPage;

        //    private int _currentPage = 1;

        //    public PagingCollectionView(IList innerList, int itemsPerPage)
        //        : base(innerList)
        //    {
        //        this._innerList = innerList;
        //        this._itemsPerPage = itemsPerPage;
        //    }

        //    public override int Count
        //    {
        //        get { return this._itemsPerPage; }
        //    }

        //    public int CurrentPage
        //    {
        //        get { return this._currentPage; }
        //        set
        //        {
        //            this._currentPage = value;
        //            this.OnPropertyChanged(new PropertyChangedEventArgs("CurrentPage"));
        //        }
        //    }

        //    public int ItemsPerPage { get { return this._itemsPerPage; } }

        //    public int PageCount
        //    {
        //        get
        //        {
        //            return (this._innerList.Count + this._itemsPerPage - 1)
        //                / this._itemsPerPage;
        //        }
        //    }

        //    private int EndIndex
        //    {
        //        get
        //        {
        //            var end = this._currentPage * this._itemsPerPage - 1;
        //            return (end > this._innerList.Count) ? this._innerList.Count : end;
        //        }
        //    }

        //    private int StartIndex
        //    {
        //        get { return (this._currentPage - 1) * this._itemsPerPage; }
        //    }

        //    public override object GetItemAt(int index)
        //    {
        //        var offset = index % (this._itemsPerPage);
        //        return this._innerList[this.StartIndex + offset];
        //    }

        //    public void MoveToNextPage()
        //    {
        //        if (this._currentPage < this.PageCount)
        //        {
        //            this.CurrentPage += 1;
        //        }
        //        this.Refresh();
        //    }

        //    public void MoveToPreviousPage()
        //    {
        //        if (this._currentPage > 1)
        //        {
        //            this.CurrentPage -= 1;
        //        }
        //        this.Refresh();
        //    }
        //}

        private void ResaltarPatron(int numPatron)
        {
            switch (numPatron)
            {
                case 0:
                    txtPatron0.FontWeight = FontWeights.Black;
                    txtPatron0.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 1:
                    txtPatron1.FontWeight = FontWeights.Black;
                    txtPatron1.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 2:
                    txtPatron2.FontWeight = FontWeights.Black;
                    txtPatron2.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 3:
                    txtPatron3.FontWeight = FontWeights.Black;
                    txtPatron3.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 4:
                    txtPatron4.FontWeight = FontWeights.Black;
                    txtPatron4.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 5:
                    txtPatron5.FontWeight = FontWeights.Black;
                    txtPatron5.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 6:
                    txtPatron6.FontWeight = FontWeights.Black;
                    txtPatron6.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 7:
                    txtPatron7.FontWeight = FontWeights.Black;
                    txtPatron7.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 8:
                    txtPatron8.FontWeight = FontWeights.Black;
                    txtPatron8.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                case 9:
                    txtPatron9.FontWeight = FontWeights.Black;
                    txtPatron9.Style = Application.Current.Resources["MontoCategoria"] as Style;
                    break;
                default:
                    break;
            }
        }

        private void QuitarResaltadoPatron()
        { 
                    txtPatron0.FontWeight = FontWeights.Normal;
                    txtPatron1.FontWeight = FontWeights.Normal;
                    txtPatron2.FontWeight = FontWeights.Normal;
                    txtPatron3.FontWeight = FontWeights.Normal;
                    txtPatron4.FontWeight = FontWeights.Normal;
                    txtPatron5.FontWeight = FontWeights.Normal;
                    txtPatron6.FontWeight = FontWeights.Normal;
                    txtPatron7.FontWeight = FontWeights.Normal;
                    txtPatron8.FontWeight = FontWeights.Normal;
                    txtPatron9.FontWeight = FontWeights.Normal;
                    txtPatron0.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron1.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron2.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron3.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron4.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron5.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron6.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron7.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron8.Style = Application.Current.Resources["NumeroPatron"] as Style;
                    txtPatron9.Style = Application.Current.Resources["NumeroPatron"] as Style;
        }
    }

    //Clase auxiliar usada para las categorias y la imagen asociada. 
    public class cAuxiliar 
    {
        public string Descripcion { get; set; }
        public string NombreImagen { get; set; }
        public int Codigo { get; set; }
    }
}
