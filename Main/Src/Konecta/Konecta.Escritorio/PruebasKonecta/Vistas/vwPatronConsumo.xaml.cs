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

namespace Konecta.Escritorio
{
    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class vwPatronConsumo : System.Windows.Controls.Page
    {

        private readonly PagingCollectionView _cview;


        public vwPatronConsumo()
        {
            InitializeComponent();

            //this._cview = new PagingCollectionView(
            //    new List<object>
            //    {
            //        new { Animal = "Lion", Eats = "Tiger" },
            //        new { Animal = "Tiger", Eats =  "Bear" },
            //        new { Animal = "Bear", Eats = "Oh my" },
            //        new { Animal = "Wait", Eats = "Oh my isn't an animal" },
            //        new { Animal = "Oh well", Eats = "Who is counting anyway" },
            //        new { Animal = "Need better content", Eats = "For posting on stackoverflow" }
            //    },
            //    1
                
            //);
            //this.DataContext = this._cview;
            CreateRow();
        }

        private void CreateRow()
        {
            RowDefinition nuevaFila = new RowDefinition();
            nuevaFila.Height = new GridLength(0,GridUnitType.Auto);
            GridCategoriasPatron.RowDefinitions.Insert(GridCategoriasPatron.RowDefinitions.Count - 1, nuevaFila);
            int indice = GridCategoriasPatron.RowDefinitions.Count - 2;


            //Icono de Categoria 1era columna
            Image icono1 = new Image();
            icono1.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\Konecta.Escritorio\Konecta.Escritorio\Contenido\Imagenes\icCategorias\fried.png"));
            icono1.Style = Application.Current.Resources["IconoCategoria"] as Style;
            UIElement uiIcono1 = icono1;
            Grid.SetRow(uiIcono1, indice);
            Grid.SetColumn(uiIcono1, 0);
            GridCategoriasPatron.Children.Add(uiIcono1);


            //Descripción de Categoria 1era columna
            TextBlock categoria1 = new TextBlock();
            categoria1.Style = Application.Current.Resources["DesCategoria"] as Style;
            categoria1.Text = "Pescaderia";
            UIElement uiCategoria = categoria1;
            Grid.SetRow(uiCategoria, indice);
            Grid.SetColumn(uiCategoria, 1);
            GridCategoriasPatron.Children.Add(uiCategoria);


            //Monto de Categoria 1era columna
            TextBlock monto1 = new TextBlock();
            monto1.Style = Application.Current.Resources["MontoCategoria"] as Style;
            monto1.Text = "0.000.000.000 BS";
            UIElement uiMonto1 = monto1;
            Grid.SetRow(uiMonto1, indice);
            Grid.SetColumn(uiMonto1, 2);
            GridCategoriasPatron.Children.Add(uiMonto1);



            //Icono de Categoria 2da columna
            Image icono2 = new Image();
            icono2.Source = new BitmapImage(new Uri(@"E:\Proyectos\Practicas Osma\2013\Konecta.Escritorio\Konecta.Escritorio\Contenido\Imagenes\icCategorias\fried.png"));
            icono2.Style = Application.Current.Resources["IconoCategoria"] as Style;
            UIElement uiIcono2 = icono2;
            Grid.SetRow(uiIcono2, indice);
            Grid.SetColumn(uiIcono2, 3);
            GridCategoriasPatron.Children.Add(uiIcono2);


            //Descripción de Categoria 2da columna
            TextBlock categoria2 = new TextBlock();
            categoria2.Style = Application.Current.Resources["DesCategoria"] as Style;
            categoria2.Text = "Pescaderia";
            UIElement uiCategoria2 = categoria2;
            Grid.SetRow(uiCategoria2, indice);
            Grid.SetColumn(uiCategoria2, 4);
            GridCategoriasPatron.Children.Add(uiCategoria2);


            //Monto de Categoria 2da columna
            TextBlock monto2 = new TextBlock();
            monto2.Style = Application.Current.Resources["MontoCategoria"] as Style;
            monto2.Text = "0.000.000.000 BS";
            UIElement uiMonto2 = monto2;
            Grid.SetRow(uiMonto2, indice);
            Grid.SetColumn(uiMonto2, 5);
            GridCategoriasPatron.Children.Add(uiMonto2);

            //UIElement editControl = CreateEditControl();
            //Grid.SetRow(editControl, indice);
            //Grid.SetColumn(editControl, 1);
            //Grid.SetColumnSpan(editControl, 1);
            //GridCategoriasPatron.Children.Add(editControl);

            //Button addButton = new Button();
            //addButton.Content = "Add";
            //addButton.Click += new RoutedEventHandler(b_Click);
            //Grid.SetRow(addButton, indice);
            //Grid.SetColumn(addButton, 0);
            //GridCategoriasPatron.Children.Add(addButton);
            //addButton.Tag = editControl;
        }


        void b_Click(object sender, RoutedEventArgs e)
        {
            CreateRow();
            Control button = (Control)sender;
            UIElement editControl = (UIElement)button.Tag;
            GridCategoriasPatron.Children.Remove(button);
            Grid.SetColumn(editControl, 0);
            Grid.SetColumnSpan(editControl, 2);
        }
        private UIElement CreateEditControl()
        {
            return new TextBox();
        }

        private void OnNextClicked(object sender, RoutedEventArgs e)
        {
            this._cview.MoveToNextPage();
        }

        private void OnPreviousClicked(object sender, RoutedEventArgs e)
        {
            this._cview.MoveToPreviousPage();
        }

        public class PagingCollectionView : CollectionView
        {
            private readonly System.Collections.IList _innerList;
            private readonly int _itemsPerPage;

            private int _currentPage = 1;

            public PagingCollectionView(IList innerList, int itemsPerPage)
                : base(innerList)
            {
                this._innerList = innerList;
                this._itemsPerPage = itemsPerPage;
            }

            public override int Count
            {
                get { return this._itemsPerPage; }
            }

            public int CurrentPage
            {
                get { return this._currentPage; }
                set
                {
                    this._currentPage = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("CurrentPage"));
                }
            }

            public int ItemsPerPage { get { return this._itemsPerPage; } }

            public int PageCount
            {
                get
                {
                    return (this._innerList.Count + this._itemsPerPage - 1)
                        / this._itemsPerPage;
                }
            }

            private int EndIndex
            {
                get
                {
                    var end = this._currentPage * this._itemsPerPage - 1;
                    return (end > this._innerList.Count) ? this._innerList.Count : end;
                }
            }

            private int StartIndex
            {
                get { return (this._currentPage - 1) * this._itemsPerPage; }
            }

            public override object GetItemAt(int index)
            {
                var offset = index % (this._itemsPerPage);
                return this._innerList[this.StartIndex + offset];
            }

            public void MoveToNextPage()
            {
                if (this._currentPage < this.PageCount)
                {
                    this.CurrentPage += 1;
                }
                this.Refresh();
            }

            public void MoveToPreviousPage()
            {
                if (this._currentPage > 1)
                {
                    this.CurrentPage -= 1;
                }
                this.Refresh();
            }
        }
    }
}
