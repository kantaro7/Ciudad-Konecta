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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Threading;

namespace PruebasKonecta
{
    /*
     CREADO
     @Autor: OSMARY FIGUERA
     @Versión:1
     @Fecha:10/09/2014
     @Descripcion: CREACIÓN DE VENTANA PARA VISUALIZAR LAS CONFIGURACIONES. SE CARGAN LAS LISTAS DE EMPRESA Y KONECTA.
     
     MODIFICADO
     @Autor: VIANNEY GUTIERREZ
     @Versión:2
     @Fecha:30/09/2014
     @Descripcion: SE COLOCÓ LA ASOCIACIÓN ENTRE LAS LISTAS DE EMPRESA Y KONECTA. GUARDADO DE ASOCIACIÓN EN EL DICCIONARIO. SE AGREGARON COMPONENTES A LA VENTANA.
                   SE AGREGÓ UN FILTRO POR EMPRESA, ADEMÁS DE FILTROS PARA LAS LISTAS DE EMPRESA Y KONECTA.
    */

    /// <summary>
    /// Interaction logic for vwConfiguracion.xaml
    /// </summary>
    public partial class vwConfiguracion : Page
    {
        //Constantes
        string _Empresa = "0";

        //Variables
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        List<Konecta.Modelo.Diccionario> _ListaAsociacion = new List<Konecta.Modelo.Diccionario>();
        List<Konecta.Modelo.Diccionario> _ListaEmpresaC = new List<Konecta.Modelo.Diccionario>();
        List<Konecta.Modelo.Categoria> _ListaEmpresaKC = new List<Konecta.Modelo.Categoria>();
        List<Konecta.Modelo.Diccionario> _ListaEmpresaCi = new List<Konecta.Modelo.Diccionario>();
        List<Konecta.Modelo.Ciudad> _ListaEmpresaKCi = new List<Konecta.Modelo.Ciudad>();
        List<Konecta.Modelo.Diccionario> _ListaEmpresaM = new List<Konecta.Modelo.Diccionario>();
        List<Konecta.Modelo.Marca> _ListaEmpresaKM = new List<Konecta.Modelo.Marca>();
        List<Konecta.Modelo.Diccionario> _listaEmpresaP = new List<Konecta.Modelo.Diccionario>();
        List<Konecta.Modelo.Pais> _ListaEmpresaKP = new List<Konecta.Modelo.Pais>();
        List<Konecta.Modelo.DiccionarioProducto> _ListaEmpresaPr = new List<Konecta.Modelo.DiccionarioProducto>();
        List<Konecta.Modelo.Producto> _ListaEmpresaKPr = new List<Konecta.Modelo.Producto>();

        public vwConfiguracion()
        {
            InitializeComponent();
            _Principal.ucCargando.Visibility = Visibility.Visible;
            CargarListaDiccionarios();
        }

        private async void CargarListaDiccionarios()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            //Tipos de Maestros
            Func<List<Konecta.Modelo.Configuracion>> funcion = new Func<List<Konecta.Modelo.Configuracion>>(() => reglaNegocio.ObtenerListaMaestroDiccionarios());
            List<Konecta.Modelo.Configuracion> listaDiccionarios = await Task.Run<List<Konecta.Modelo.Configuracion>>(funcion);
            cmbMaestro.ItemsSource = listaDiccionarios;
            cmbMaestro.SelectedValuePath = "Codigo";
            cmbMaestro.DisplayMemberPath = "Descripcion";

            Func<List<Konecta.Modelo.Empresa>> funcion2 = new Func<List<Konecta.Modelo.Empresa>>(() => reglaNegocio.ObtenerListaEmpresasActivas());
            List<Konecta.Modelo.Empresa> listaEmpresasActivas = await Task.Run<List<Konecta.Modelo.Empresa>>(funcion2);
            cmbEmpresa.DisplayMemberPath = "Descripcion";
            cmbEmpresa.SelectedValuePath = "Codigo";
            cmbEmpresa.ItemsSource = listaEmpresasActivas;

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private async void cmbMaestro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            listEmpresa.ItemsSource = null;
            listKonecta.ItemsSource = null;
            listAsociacion.ItemsSource = null;
            _ListaAsociacion.Clear();

            cmbMaestro.Visibility = Visibility.Hidden;
            txtDescripcion.Visibility = Visibility.Hidden;
            txtFiltroEmpresa.Visibility = Visibility.Visible;
            btnBuscarEmpresa.Visibility = Visibility.Visible;
            txtFiltroKonecta.Visibility = Visibility.Visible;
            btnBuscarKonecta.Visibility = Visibility.Visible;
            btnLimpiar.Visibility = Visibility.Visible;
            cmbEmpresa.IsEnabled = false;

            if (cmbMaestro.SelectedValue != null)
            {
                switch (cmbMaestro.SelectedValue.ToString())
                {
                    case "1":
                        //Categoria
                        Func<List<Konecta.Modelo.Diccionario>> funcion = new Func<List<Konecta.Modelo.Diccionario>>(() => reglaNegocio.ObtenerDiccionarioCategoria(0, int.Parse(_Empresa), false));
                        _ListaEmpresaC = await Task.Run<List<Konecta.Modelo.Diccionario>>(funcion);
                        listEmpresa.ItemsSource = _ListaEmpresaC;
                        Func<List<Konecta.Modelo.Categoria>> funcion2 = new Func<List<Konecta.Modelo.Categoria>>(() => reglaNegocio.ObtenerCategoria(0, string.Empty, 0, false));
                        _ListaEmpresaKC = await Task.Run<List<Konecta.Modelo.Categoria>>(funcion2);
                        listKonecta.ItemsSource = _ListaEmpresaKC;
                        break;
                    case "2":
                        //Ciudad
                        Func<List<Konecta.Modelo.Diccionario>> funcion3 = new Func<List<Konecta.Modelo.Diccionario>>(() => reglaNegocio.ObtenerDiccionarioCiudad(0, int.Parse(_Empresa), false));
                        _ListaEmpresaCi = await Task.Run<List<Konecta.Modelo.Diccionario>>(funcion3);
                        listEmpresa.ItemsSource = _ListaEmpresaCi;
                        Func<List<Konecta.Modelo.Ciudad>> funcion4 = new Func<List<Konecta.Modelo.Ciudad>>(() =>  reglaNegocio.ObtenerListaCiudad(string.Empty));
                        _ListaEmpresaKCi = await Task.Run<List<Konecta.Modelo.Ciudad>>(funcion4);
                        listKonecta.ItemsSource = _ListaEmpresaKCi;
                        break;
                    case "3":
                        //Marca
                        _ListaEmpresaM = reglaNegocio.ObtenerDiccionarioMarca(0, int.Parse(_Empresa), false);
                        listEmpresa.ItemsSource = _ListaEmpresaM;
                        _ListaEmpresaKM = reglaNegocio.ObtenerListaMarca(null);
                        listKonecta.ItemsSource = _ListaEmpresaKM;
                        break;
                    case "4":
                        //Pais
                        Func<List<Konecta.Modelo.Diccionario>> funcion5 = new Func<List<Konecta.Modelo.Diccionario>>(() => reglaNegocio.ObtenerDiccionarioPais(0, int.Parse(_Empresa), false));
                        _listaEmpresaP = await Task.Run<List<Konecta.Modelo.Diccionario>>(funcion5);
                        listEmpresa.ItemsSource = _listaEmpresaP;
                        Func<List<Konecta.Modelo.Pais>> funcion6 = new Func<List<Konecta.Modelo.Pais>>(() => reglaNegocio.ObtenerListaPais(string.Empty));
                        _ListaEmpresaKP = await Task.Run<List<Konecta.Modelo.Pais>>(funcion6);
                        listKonecta.ItemsSource = _ListaEmpresaKP;
                        break;
                    case "5":
                        //Producto
                        txtFiltroEmpresa.Visibility = Visibility.Hidden;
                        btnBuscarEmpresa.Visibility = Visibility.Hidden;
                        txtFiltroKonecta.Visibility = Visibility.Hidden;
                        btnBuscarKonecta.Visibility = Visibility.Hidden;
                        btnLimpiar.Visibility = Visibility.Hidden;
                        Func<List<Konecta.Modelo.Categoria>> funcion7 = new Func<List<Konecta.Modelo.Categoria>>(() => reglaNegocio.ObtenerCategoria(0, string.Empty, 0, false));
                        cmbCategoria.ItemsSource = await Task.Run<List<Konecta.Modelo.Categoria>>(funcion7);
                        cmbCategoria.SelectedValuePath = "Codigo";
                        cmbCategoria.DisplayMemberPath = "Descripcion";
                        cmbCategoria.Visibility = Visibility.Visible;
                        txtDescripcion.Visibility = Visibility.Visible;
                        txtDescripcion.Text = "Seleccione una categoría:";
                        break;

                }

                cmbMaestro.SelectedValuePath = "Codigo";
                cmbMaestro.DisplayMemberPath = "Descripcion";
            }

            _Principal.ucCargando.Visibility = Visibility.Collapsed;
        }

        private async void cmbCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbCategoria.SelectedValue != null)
            {
                cmbCategoria.Visibility = Visibility.Hidden;
                txtDescripcion.Visibility = Visibility.Hidden;
                txtFiltroEmpresa.Visibility = Visibility.Visible;
                btnBuscarEmpresa.Visibility = Visibility.Visible;
                txtFiltroKonecta.Visibility = Visibility.Visible;
                btnBuscarKonecta.Visibility = Visibility.Visible;
                btnLimpiar.Visibility = Visibility.Visible;
                Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
                int codCategoria = int.Parse(cmbCategoria.SelectedValue.ToString());
                Func<List<Konecta.Modelo.DiccionarioProducto>> funcion = new Func<List<Konecta.Modelo.DiccionarioProducto>>(() => reglaNegocio.ObtenerDiccionarioProducto(0, int.Parse(_Empresa), false));
                _ListaEmpresaPr = await Task.Run<List<Konecta.Modelo.DiccionarioProducto>>(funcion);
                listEmpresa.ItemsSource = _ListaEmpresaPr;
                Func<List<Konecta.Modelo.Producto>> funcion2 = new Func<List<Konecta.Modelo.Producto>>(() => reglaNegocio.ObtenerProducto(0, string.Empty, string.Empty, codCategoria));
                _ListaEmpresaKPr = await Task.Run<List<Konecta.Modelo.Producto>>(funcion2);
                listKonecta.ItemsSource = _ListaEmpresaKPr;
            }
        }

        private async void CargarListaPendienteEmpresa()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Func<List<Konecta.Modelo.Configuracion>> funcion = new Func<List<Konecta.Modelo.Configuracion>>(() => reglaNegocio.ObtenerListaMaestroDiccionarios());
            List<Konecta.Modelo.Configuracion> listaDiccionarios = await Task.Run<List<Konecta.Modelo.Configuracion>>(funcion);
            cmbMaestro.ItemsSource = listaDiccionarios;
            cmbMaestro.SelectedValuePath = "Codigo";
            cmbMaestro.DisplayMemberPath = "Descripcion";
        }

        private void btnAsociar_Click(object sender, RoutedEventArgs e)
        {
            long codEmpresa = 0;
            string desEmpresa = string.Empty;
            long codKonecta = 0;
            string desKonecta = string.Empty;

            if (listEmpresa.SelectedItem != null && listKonecta.SelectedItem != null)
            {

                switch (cmbMaestro.SelectedValue.ToString())
                {
                    case "1":
                        //Categoria
                        Konecta.Modelo.Diccionario empresa = listEmpresa.SelectedItem as Konecta.Modelo.Diccionario;
                        codEmpresa = empresa.Codigo;
                        desEmpresa = empresa.DescripcionEmpresa;

                        Konecta.Modelo.Categoria catKonecta = listKonecta.SelectedItem as Konecta.Modelo.Categoria;
                        codKonecta = catKonecta.Codigo;
                        desKonecta = catKonecta.Descripcion;
                        break;
                    case "2":
                        //Ciudad
                        Konecta.Modelo.Diccionario ciEmpresa = listEmpresa.SelectedItem as Konecta.Modelo.Diccionario;
                        codEmpresa = ciEmpresa.Codigo;
                        desEmpresa = ciEmpresa.DescripcionEmpresa;

                        Konecta.Modelo.Ciudad ciKonecta = listKonecta.SelectedItem as Konecta.Modelo.Ciudad;
                        codKonecta = ciKonecta.Codigo;
                        desKonecta = ciKonecta.Descripcion;
                        break;
                    case "3":
                        //Marcas
                        Konecta.Modelo.Diccionario marEmpresa = listEmpresa.SelectedItem as Konecta.Modelo.Diccionario;
                        codEmpresa = marEmpresa.Codigo;
                        desEmpresa = marEmpresa.DescripcionEmpresa;

                        Konecta.Modelo.Marca marKonecta = listKonecta.SelectedItem as Konecta.Modelo.Marca;
                        codKonecta = marKonecta.Codigo;
                        desKonecta = marKonecta.Descripcion;
                        break;
                    case "4":
                        //Paises
                        Konecta.Modelo.Diccionario paiEmpresa = listEmpresa.SelectedItem as Konecta.Modelo.Diccionario;
                        codEmpresa = paiEmpresa.Codigo;
                        desEmpresa = paiEmpresa.DescripcionEmpresa;

                        Konecta.Modelo.Pais paiKonecta = listKonecta.SelectedItem as Konecta.Modelo.Pais;
                        codKonecta = paiKonecta.Codigo;
                        desKonecta = paiKonecta.Descripcion;
                        break;
                    default:
                        //Productos
                        Konecta.Modelo.DiccionarioProducto proEmpresa = listEmpresa.SelectedItem as Konecta.Modelo.DiccionarioProducto;
                        codEmpresa = proEmpresa.Codigo;
                        desEmpresa = proEmpresa.DescripcionEmpresa;

                        Konecta.Modelo.Producto proKonecta = listKonecta.SelectedItem as Konecta.Modelo.Producto;
                        codKonecta = proKonecta.Codigo;
                        desKonecta = proKonecta.Descripcion;
                        break;

                }
                if (ComprobarExisteAsociación(codKonecta, codEmpresa, _ListaAsociacion) == false)
                {
                    _ListaAsociacion.Add(new Konecta.Modelo.Diccionario { Codigo = codEmpresa, CodigoEmpresa = desEmpresa, DescripcionEmpresa = desKonecta, CodigoKonecta = codKonecta });
                    listAsociacion.ItemsSource = null;
                    listAsociacion.ItemsSource = _ListaAsociacion;
                }
                else
                {
                    MessageBox.Show("Asociación ya existente", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Seleccione una asociación entre las listas", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        private bool ComprobarExisteAsociación(long pCodKonecta, long pCodEmpresa, List<Konecta.Modelo.Diccionario> pListaAsociacion)
        {
            foreach (Konecta.Modelo.Diccionario asociacion in pListaAsociacion)
            {
                if ((pCodKonecta == asociacion.CodigoKonecta) && (pCodEmpresa == asociacion.Codigo)) 
                {
                    return true;
                }
            }
            return false;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _Principal.ucCargando.Visibility = Visibility.Visible;
                GuardarActualizacionDiccionario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el diccionario", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private async void GuardarActualizacionDiccionario()
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            switch (cmbMaestro.SelectedValue.ToString())
            {
                case "1":
                    //Categoria
                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarDiccionarioCategoria(_ListaAsociacion);
                    });
                    await Task.WhenAll();
                    break;
                case "2":
                    //Ciudad
                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarDiccionarioCiudad(_ListaAsociacion);
                    });
                    await Task.WhenAll();
                    //MessageBox.Show("Guardado exitoso.", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
                case "3":
                    //Marcas
                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarDiccionarioMarca(_ListaAsociacion);
                    });
                    await Task.WhenAll();
                    //MessageBox.Show("Guardado exitoso.", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
                case "4":
                    //Paises
                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarDiccionarioPais(_ListaAsociacion);
                    });
                    await Task.WhenAll();
                    //MessageBox.Show("Guardado exitoso.", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
                case "5":
                    //Productos
                    await Task.Run(() =>
                    {
                        reglaNegocio.ActualizarDiccionarioProducto(_ListaAsociacion);
                    });
                    await Task.WhenAll();
                    //MessageBox.Show("Guardado exitoso.", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;

            }
            _Principal.ucCargando.Visibility = Visibility.Collapsed;
            MessageBox.Show("Guardado exitoso.", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);

            listEmpresa.ItemsSource = null;
            listKonecta.ItemsSource = null;
            listAsociacion.ItemsSource = null;
            _ListaAsociacion.Clear();
            cmbCategoria.ItemsSource = null;
            txtDescripcion.Text = "Seleccione el maestro:";
            cmbMaestro.SelectedIndex = -1;
            cmbEmpresa.SelectedIndex = -1;
            txtFiltroEmpresa.Clear();
            txtFiltroKonecta.Clear();

            txtFiltroEmpresa.Visibility = Visibility.Hidden;
            btnBuscarEmpresa.Visibility = Visibility.Hidden;
            txtFiltroKonecta.Visibility = Visibility.Hidden;
            btnBuscarKonecta.Visibility = Visibility.Hidden;
            btnLimpiar.Visibility = Visibility.Hidden;
            cmbCategoria.Visibility = Visibility.Hidden;
            txtDescripcion.Visibility = Visibility.Visible;
            cmbMaestro.Visibility = Visibility.Visible;
            cmbMaestro.IsEnabled = false;
            cmbEmpresa.IsEnabled = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            listEmpresa.ItemsSource = null;
            listKonecta.ItemsSource = null;
            listAsociacion.ItemsSource = null;
            _ListaAsociacion.Clear();
            cmbCategoria.ItemsSource = null;
            cmbMaestro.SelectedIndex = -1;
            cmbEmpresa.SelectedIndex = -1;
            txtDescripcion.Text = "Seleccione el maestro:";
            txtFiltroEmpresa.Clear();
            txtFiltroKonecta.Clear();

            txtFiltroEmpresa.Visibility = Visibility.Hidden;
            btnBuscarEmpresa.Visibility = Visibility.Hidden;
            txtFiltroKonecta.Visibility = Visibility.Hidden;
            btnBuscarKonecta.Visibility = Visibility.Hidden;
            btnLimpiar.Visibility = Visibility.Hidden;
            cmbCategoria.Visibility = Visibility.Hidden;
            txtDescripcion.Visibility = Visibility.Visible;
            cmbMaestro.Visibility = Visibility.Visible;
            cmbMaestro.IsEnabled = false;
            cmbEmpresa.IsEnabled = true;
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            string empresa = txtFiltroEmpresa.Text.ToUpper();

            if (cmbMaestro.SelectedValue != null)
            {
                switch (cmbMaestro.SelectedValue.ToString())
                {
                    case "1":
                        //Categoria
                        //List<Konecta.Modelo.Diccionario> listaEmpresaC = reglaNegocio.ObtenerDiccionarioCategoria(0, 0, false);
                        listEmpresa.ItemsSource = _ListaEmpresaC.Where(c => c.DescripcionEmpresa.ToUpper().Contains(empresa));
                        break;
                    case "2":
                        //Ciudad
                        //List<Konecta.Modelo.Diccionario> listaEmpresaCi = reglaNegocio.ObtenerDiccionarioCiudad(0, 0, false);
                        listEmpresa.ItemsSource = _ListaEmpresaCi.Where(c => c.DescripcionEmpresa.ToUpper().Contains(empresa));;
                        break;
                    case "3":
                        //Marca
                        //List<Konecta.Modelo.Diccionario> listaEmpresaM = reglaNegocio.ObtenerDiccionarioMarca(0, 0, false);
                        listEmpresa.ItemsSource = _ListaEmpresaM.Where(c => c.DescripcionEmpresa.ToUpper().Contains(empresa));
                        break;
                    case "4":
                        //Pais
                        //List<Konecta.Modelo.Diccionario> listaEmpresaP = reglaNegocio.ObtenerDiccionarioPais(0, 0, false);
                        listEmpresa.ItemsSource = _listaEmpresaP.Where(c => c.DescripcionEmpresa.ToUpper().Contains(empresa));
                        break;
                    case "5":
                        //Producto
                        //if (cmbCategoria.SelectedValue != null)
                        //{
                            //int codCategoria = int.Parse(cmbCategoria.SelectedValue.ToString());
                            //List<Konecta.Modelo.DiccionarioProducto> listaEmpresaPr = reglaNegocio.ObtenerDiccionarioProducto(0, 0, false);
                        listEmpresa.ItemsSource = _ListaEmpresaPr.Where(c => c.DescripcionEmpresa.ToUpper().Contains(empresa));
                        //}
                        break;

                }
            }
        }

        private void btnBuscarKonecta_Click(object sender, RoutedEventArgs e)
        {
            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

            string konecta = txtFiltroKonecta.Text.ToUpper();

            if (cmbMaestro.SelectedValue != null)
            {
                switch (cmbMaestro.SelectedValue.ToString())
                {
                    case "1":
                        //Categoria
                        //List<Konecta.Modelo.Categoria> listaEmpresaKC = reglaNegocio.ObtenerCategoria(0, string.Empty, 0, false);
                        listKonecta.ItemsSource = _ListaEmpresaKC.Where(c => c.Descripcion.ToUpper().Contains(konecta));
                        break;
                    case "2":
                        //Ciudad
                        //List<Konecta.Modelo.Ciudad> listaEmpresaKCi = reglaNegocio.ObtenerListaCiudad(string.Empty);
                        listKonecta.ItemsSource = _ListaEmpresaKCi.Where(c => c.Descripcion.ToUpper().Contains(konecta));
                        break;
                    case "3":
                        //Marca
                        //List<Konecta.Modelo.Marca> listaEmpresaKM = reglaNegocio.ObtenerListaMarca(null);
                        listKonecta.ItemsSource = _ListaEmpresaKM.Where(c => c.Descripcion.ToUpper().Contains(konecta));
                        break;
                    case "4":
                        //Pais
                        //List<Konecta.Modelo.Pais> listaEmpresaKP = reglaNegocio.ObtenerListaPais(string.Empty);
                        listKonecta.ItemsSource = _ListaEmpresaKP.Where(c => c.Descripcion.ToUpper().Contains(konecta));
                        break;
                    case "5":
                        //Producto
                        if (cmbCategoria.SelectedValue != null)
                        {
                            int codCategoria = int.Parse(cmbCategoria.SelectedValue.ToString());
                            //List<Konecta.Modelo.Producto> listaEmpresaKPr = reglaNegocio.ObtenerProducto(0, string.Empty, string.Empty, codCategoria);
                            listKonecta.ItemsSource = _ListaEmpresaKPr.Where(c => c.Descripcion.ToUpper().Contains(konecta));
                        }
                        break;

                }
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtFiltroEmpresa.Clear();
            txtFiltroKonecta.Clear();

                switch (cmbMaestro.SelectedValue.ToString())
                {
                    case "1":
                        //Categoria
                        listEmpresa.ItemsSource = _ListaEmpresaC;
                        listKonecta.ItemsSource = _ListaEmpresaKC;
                        break;
                    case "2":
                        //Ciudad
                        listEmpresa.ItemsSource = _ListaEmpresaCi;
                        listKonecta.ItemsSource = _ListaEmpresaKCi;
                        break;
                    case "3":
                        //Marca
                        listEmpresa.ItemsSource = _ListaEmpresaM;
                        listKonecta.ItemsSource = _ListaEmpresaKM;
                        break;
                    case "4":
                        //Pais
                        listEmpresa.ItemsSource = _listaEmpresaP;
                        listKonecta.ItemsSource = _ListaEmpresaKP;
                        break;
                    case "5":
                        //Producto
                        listEmpresa.ItemsSource = _ListaEmpresaPr;
                        listKonecta.ItemsSource = _ListaEmpresaKPr;
                        break;

                }
        }

        private void cmbEmpresa_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbEmpresa.SelectedValue != null)
            {
                _Empresa = cmbEmpresa.SelectedValue.ToString();
                cmbMaestro.IsEnabled = true;
            }
        }

    }
}
