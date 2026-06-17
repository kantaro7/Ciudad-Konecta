using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes; 

namespace PruebasKonecta.Vistas
{
    /// <summary>
    /// Interaction logic for vwAdminMaestro.xaml
    /// </summary>

    public partial class vwAdminMaestro : Page
    {
        MainWindow _Principal = Application.Current.Windows[0] as MainWindow;

        //Arreglo de tablas maestras
        string[] MaestrosArray = new string[] { "Ciudades", "Estatus", "Marcas", "Profesiones", "Ramos", "Roles", "TipoRamo", "TiposBeneficios", "TiposCategorias", "TiposEventos" };


        DataSet datasetMaestros = new DataSet();

        //Tabla de datos para editar
        DataTable tabla_edicion;
        //Nombre de la tabla maestra
        String nombreMaestro;
        //Verifica si se va a insertar uno nuevo o a editar alguno
        bool Modo_insertar = false;

        public vwAdminMaestro()
        {
            InitializeComponent();
            //Cargamos la lista con los nombres maestros y la mostramos
            CargarListaMaestros();            
        }
         

        private void CargarListaMaestros()
        { 
            foreach (var item in MaestrosArray)
            {
                //Agregamos los items a la lista
                listTablasMaestras.Items.Add(item);
            }  
        }

        private async void CargarGrid(String nombreMaestro)
        {

            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
             
            Func<DataSet> funcion = new Func<DataSet>(() => reglaNegocio.ObtenerDataMaestro(nombreMaestro));

            //Cargamos nuestro dataset con las tablas maestras seleccionadas
            datasetMaestros = await Task.Run<DataSet>(funcion);

            try
            {
                await Task.Run(() =>
                {
                    datasetMaestros = reglaNegocio.ObtenerDataMaestro(nombreMaestro);

                });

                await Task.WhenAll();

                _Principal.ucCargando.Visibility = Visibility.Collapsed;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Cargando las tablas", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
              
            //Mostramos los datos en el datagrid principal
            dtGrid.ItemsSource = datasetMaestros.Tables[0].DefaultView;

        }

        private void listTablasMaestras_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            //Refresca la lista maestra si es modificada o cambiada
            listTablasMaestras.Items.Refresh(); 
            
        }

        private void listTablasMaestras_ClickItem(object sender, SelectionChangedEventArgs e)
        {
            //Asigna el nombre de la tabla maestra al textBox
            txtTablaMaestra.Text = e.AddedItems[0].ToString();
        }

        private void Button_Click_Mostrar(object sender, RoutedEventArgs e)
        {
            //Verificamos si se ha seleccionada una tabla
            if (txtTablaMaestra.Text != "")
            {
                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                btnGuardar.IsEnabled = false;

                nombreMaestro = txtTablaMaestra.Text;

                //Cargamos el datagrid con los datos de la tabla maestra
                CargarGrid(nombreMaestro);

            }
            else
            {
                MessageBox.Show("Debe seleccionar un Item de la lista de Tablas Maestras", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning); 
            }
             

        } 
         
        private void DataGrid_GotFocus(object sender,RoutedEventArgs e)
        {
            //La seleccion  que se haga en el datagrid principal se mostrara en el datagrid secundario de edicion
            var grid = sender as DataGrid;
            var selected = grid.SelectedItems;

            btnGuardar.IsEnabled = false;

            dtGrid_Editable.ItemsSource = selected;
            dtGrid_Editable.IsReadOnly = true;
             
        }

        private void Button_Click_Nuevo(object sender, RoutedEventArgs e)
        {
            //Se verifica se se ha seleccionado una tabla maestra
            if (dtGrid.Columns.Count != 0)
            {
                //se habilita el boton de guardado
                btnGuardar.IsEnabled = true;

                DataTable dataTable_aux = new DataTable();
                DataColumn dataColumna;

                Modo_insertar = true;

                DataTable dt = datasetMaestros.Tables[0]; 

                object[] objetos_dtGrid = new object[(dtGrid.Columns.Count-1)];

                for (int i = 1; i < dtGrid.Columns.Count; i++)
                {
                    dataColumna = new DataColumn(dtGrid.Columns[i].Header.ToString());
                    dataColumna.DataType = dt.Columns[i].DataType;
                    dataTable_aux.Columns.Add(dataColumna);
                    objetos_dtGrid[i-1] = null;

                }

                dataTable_aux.Rows.Add(objetos_dtGrid);

                dtGrid_Editable.ItemsSource = dataTable_aux.DefaultView;
                dtGrid_Editable.CanUserAddRows = false;
                dtGrid_Editable.IsReadOnly = false;

            }
            else
            {
                MessageBox.Show("Debe seleccionar un Item de la lista de Tablas Maestras", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            
        }

        private void Button_Click_Editar(object sender, RoutedEventArgs e)
        { 
            if (dtGrid_Editable.Columns.Count != 0)
            {
                btnGuardar.IsEnabled = true;

                DataTable dt = new DataTable();
                DataColumn dc;

                Modo_insertar = false;

                int Filas = dtGrid_Editable.Items.Count;

                DataTable xx = datasetMaestros.Tables[0];
                for (int i = 0; i < dtGrid.Columns.Count; i++)
                {
                    dc = new DataColumn(dtGrid.Columns[i].Header.ToString());
                    dc.DataType = xx.Columns[i].DataType;
                    dt.Columns.Add(dc);

                }

                for (int contador = 0; contador < Filas; contador++)
                {
                    DataRowView rowview = dtGrid_Editable.Items[contador] as DataRowView;


                    object[] objetos_dtGrid = new object[(dtGrid.Columns.Count)];

                    for (int i = 0; i < dtGrid.Columns.Count; i++)
                    {
                        objetos_dtGrid[i] = rowview.Row[i];

                    }

                    
                    dt.Rows.Add(objetos_dtGrid);
                     


                }

                MessageBox.Show("Ya puede editar los campos", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                dtGrid_Editable.ItemsSource = dt.DefaultView;
                dtGrid_Editable.CanUserAddRows = false;
                dtGrid_Editable.IsReadOnly = false;
                dtGrid_Editable.Columns[0].IsReadOnly = true;

            }
            else
            {
                MessageBox.Show("Debe seleccionar un registro para editar", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            

              
        }
         
        private async void Button_Click_Eliminar(object sender, RoutedEventArgs e)
        {

            if (dtGrid_Editable.Columns.Count != 0)
            {

                MessageBoxResult result = MessageBox.Show("Está seguro que desea Eliminar el Registro?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _Principal.ucCargando.Visibility = Visibility.Visible;

                    String nColumna = dtGrid_Editable.Columns[0].Header.ToString();

                    int Filas = dtGrid_Editable.Items.Count;

                    try
                    {
                        for (int contador = 0; contador < Filas; contador++)
                        {
                            object[] objetos_dtGrid = new object[(dtGrid_Editable.Columns.Count)];

                            int i = 0;

                            DataRowView rowview = dtGrid_Editable.Items[contador] as DataRowView;

                            foreach (var data in rowview.Row.ItemArray)
                            {
                                objetos_dtGrid[i] = rowview.Row[i];

                                i++;
                            }

                            int codigo = Int32.Parse(objetos_dtGrid[0].ToString());

                            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();

                            await Task.Run(() =>
                            {
                                long a = reglaNegocio.EliminarFilaMaestro(nombreMaestro, nColumna, codigo);

                            });

                            await Task.WhenAll();

                        }

                        dtGrid_Editable.ItemsSource = null;
                        dtGrid_Editable.Items.Refresh();
                        CargarGrid(nombreMaestro);

                        _Principal.ucCargando.Visibility = Visibility.Collapsed;

                        MessageBox.Show("Registro eliminado exitosamente", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Exclamation);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error Eliminando el Registro", MessageBoxButton.OK, MessageBoxImage.Error);
                        throw;
                    }

                }

            }
            else
            {
                MessageBox.Show("Debe seleccionar algun registro", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            

            


        }

        private void Guardar_registro(object sender, RoutedEventArgs e)
        {
            if (dtGrid_Editable.Columns.Count != 0)
            {
                switch (listTablasMaestras.SelectedIndex.ToString())
                {
                    case "1":
                        //Estatus
                        InsertarEstatus();
                        break;
                    case "2":
                        //Marcas
                        InsertarMarca();
                        break;
                    case "3":
                        //Profesiones
                        InsertarProfesion();
                        break;
                    case "4":
                        //Ramos
                        InsertarRamo();
                        break;
                    case "5":
                        //Roles
                        InsertarRol();
                        break;
                    case "6":
                        //TipoRamo
                        InsertarTipoRamo();
                        break;
                    case "7":
                        //TiposBeneficios
                        InsertarTipoBeneficio();
                        break;
                    case "8":
                        //TiposCategorias
                        InsertarTipoCategoria();
                        break;
                    case "9":
                        //TiposEventos
                        InsertarTipoEvento();
                        break;
                   
                    default:
                        //Ciudades
                        InsertarCiudad();
                        break;

                }

            }
            else
            {
                MessageBox.Show("No hay registros para guardar", "ALERTA", MessageBoxButton.OK, MessageBoxImage.Warning); 
            }
            


        }

        private async void InsertarCiudad()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ciudad _ModeloCiudad = new Konecta.Modelo.Ciudad();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {

                await Task.Run(() =>
                {

                    if (Modo_insertar == true)
                    {
                        int codigo_estado = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloCiudad.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.InsertarCiudad(_ModeloCiudad, codigo_estado);
                    }
                    else
                    {
                        _ModeloCiudad.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        int codigo_estado = Int32.Parse(rowview.Row[1].ToString());
                        _ModeloCiudad.Descripcion = rowview.Row[2].ToString();

                        reglaNegocio.ActualizarCiudad(_ModeloCiudad, codigo_estado);
                    } 
                    
                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarEstatus()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Estatus _ModeloEstatus = new Konecta.Modelo.Estatus();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloEstatus.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarEstatus(_ModeloEstatus);
                    }
                    else
                    {
                        _ModeloEstatus.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloEstatus.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarEstatus(_ModeloEstatus);
                    } 
                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarMarca()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Marca _ModeloMarca = new Konecta.Modelo.Marca();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        int idDistribuido = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloMarca.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.InsertarMarca(_ModeloMarca, idDistribuido);
                         
                    }
                    else
                    {
                        _ModeloMarca.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        int idDistribuido = Int32.Parse(rowview.Row[1].ToString());
                        _ModeloMarca.Descripcion = rowview.Row[2].ToString();

                        reglaNegocio.ActualizarMarca(_ModeloMarca, idDistribuido);
                    } 
                     
                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarMedioDifusion()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.MedioDifusion _ModeloMedioDifusion = new Konecta.Modelo.MedioDifusion();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            _ModeloMedioDifusion.Descripcion = rowview.Row[0].ToString();

            try
            {

                await Task.Run(() =>
                {
                    reglaNegocio.InsertarMedioDifusion(_ModeloMedioDifusion);

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarRamo()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Ramo _ModeloRamo = new Konecta.Modelo.Ramo();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            _ModeloRamo.Descripcion = rowview.Row[0].ToString();

            try
            {
                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloRamo.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarRamo(_ModeloRamo);
                    }
                    else
                    {
                        _ModeloRamo.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloRamo.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarRamo(_ModeloRamo);
                    } 
                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarRol()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Rol _ModeloRol = new Konecta.Modelo.Rol();
            Konecta.Modelo.TipoRol _ModeloTipoRol = new Konecta.Modelo.TipoRol();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {
                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloTipoRol.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloRol.Tipo = _ModeloTipoRol;
                        _ModeloRol.Descripcion = rowview.Row[1].ToString();

                        string activo = rowview.Row[2].ToString();

                        if (activo == "False")
                        {
                            _ModeloRol.Activo = false;
                        }
                        else
                        {
                            _ModeloRol.Activo = true;
                        }

                        reglaNegocio.InsertarRol(_ModeloRol);

                    }
                    else
                    {
                        _ModeloRol.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloTipoRol.Codigo = Int32.Parse(rowview.Row[1].ToString());
                        _ModeloRol.Tipo = _ModeloTipoRol;
                        _ModeloRol.Descripcion = rowview.Row[2].ToString();

                        string activo = rowview.Row[3].ToString();

                        if (activo == "False")
                        {
                            _ModeloRol.Activo = false;
                        }
                        else
                        {
                            _ModeloRol.Activo = true;
                        }

                        reglaNegocio.ActualizarRol(_ModeloRol);
                    } 

                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarTipoBeneficio()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoBeneficio _ModeloTipoBeneficio = new Konecta.Modelo.TipoBeneficio();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloTipoBeneficio.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarTipoBeneficio(_ModeloTipoBeneficio);
                    }
                    else
                    {
                        _ModeloTipoBeneficio.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloTipoBeneficio.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarTipoBeneficio(_ModeloTipoBeneficio);
                    } 
                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarTipoCategoria()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoCategoria _ModeloTipoCategoria = new Konecta.Modelo.TipoCategoria();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            _ModeloTipoCategoria.Descripcion = rowview.Row[0].ToString();

            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloTipoCategoria.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarTipoCategoria(_ModeloTipoCategoria);
                    }
                    else
                    {
                        _ModeloTipoCategoria.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloTipoCategoria.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarTipoCategoria(_ModeloTipoCategoria);
                    } 
                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarTipoRamo()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;


            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        int codRamo = Int32.Parse(rowview.Row[0].ToString());
                        String descripcion = rowview.Row[1].ToString();
                        reglaNegocio.InsertarTipoRamo(codRamo, descripcion);

                    }
                    else
                    {
                        int codIndex = Int32.Parse(rowview.Row[0].ToString());
                        int codRamo = Int32.Parse(rowview.Row[1].ToString());
                        String descripcion = rowview.Row[2].ToString();

                        reglaNegocio.ActualizarTipoRamo(codRamo, descripcion, codIndex);
                    } 

                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarProfesion()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.Profesion _ModeloProfesion = new Konecta.Modelo.Profesion();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
            

            try
            {

                await Task.Run(() =>
                {
                    if (Modo_insertar == true)
                    {
                        _ModeloProfesion.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarProfesion(_ModeloProfesion);
                    }
                    else
                    {
                        _ModeloProfesion.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloProfesion.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarProfesion(_ModeloProfesion);
                    } 

                    

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private async void InsertarTipoEvento()
        {
            _Principal.ucCargando.Visibility = Visibility.Visible;

            Konecta.ReglasNegocio.LogicaNegocio reglaNegocio = new Konecta.ReglasNegocio.LogicaNegocio();
            Konecta.Modelo.TipoEvento _ModeloTipoEvento = new Konecta.Modelo.TipoEvento();
            DataRowView rowview = dtGrid_Editable.Items[0] as DataRowView;
             

            try
            {

                await Task.Run(() =>
                {

                    if (Modo_insertar == true)
                    {
                        _ModeloTipoEvento.Descripcion = rowview.Row[0].ToString();
                        reglaNegocio.InsertarTipoEvento(_ModeloTipoEvento);
                    }
                    else
                    {
                        _ModeloTipoEvento.Codigo = Int32.Parse(rowview.Row[0].ToString());
                        _ModeloTipoEvento.Descripcion = rowview.Row[1].ToString();
                        reglaNegocio.ActualizarTipoEvento(_ModeloTipoEvento);
                    } 

                });

                await Task.WhenAll();
                _Principal.ucCargando.Visibility = Visibility.Collapsed;

                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();
                CargarGrid(nombreMaestro);

                MessageBox.Show("Guardado exitoso", "INFORMACIÓN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error guardando registro", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }

        }

        private void DobleClick_listTablasMaestras(object sender, MouseButtonEventArgs e)
        {
                dtGrid_Editable.ItemsSource = null;
                dtGrid_Editable.Items.Refresh();

                nombreMaestro = txtTablaMaestra.Text;
                CargarGrid(nombreMaestro);

        }

    }

    

}
