using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Konecta.HostingPruebas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ReglasNegocio.LogicaNegocio svc = new ReglasNegocio.LogicaNegocio();
        List<Modelo.BeneficioKonectado> lst = new List<Modelo.BeneficioKonectado>();
        private void bObtenBeneficios_Click(object sender, EventArgs e)
        {
            TimeSpan ts = new TimeSpan();
            DateTime dtIni = DateTime.Now;
            //Se obtiene el Konectado a partir de la  cedula
            Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
            List<Modelo.Beneficio> lst2 = null;
            if (kn != null)
            {
                lName.Text = kn.NombreCompleto;
                lName.Tag = kn;

                //lst = svc.ObtenerBeneficios(kn, 0, 0);
                lst2 = svc.ObtenerBeneficiosFavoritosKonectado(kn.Codigo, 0, 5);

                //Se llena lista con beneficios activos (Todos los beneficios activos)
                //lst2 = svc.ObtenerBeneficiosActivosKonectado(kn.Codigo, 0, 0, 4);
            }
            else
                return;

            //if (lst.Count > 0)
            if (lst2.Count > 0)
            {
                //foreach (Modelo.BeneficioKonectado bk in lst)
                foreach (Modelo.Beneficio b in lst2)
                {
                    //listView1.Items.Add(new ListViewItem() { Text = bk.Beneficio.Descripcion, Tag = bk });
                    listView1.Items.Add(new ListViewItem() { Text = b.Descripcion, Tag = b });

                    if (b != null)
                    {
                        
                        if(b.Empresa.Sucursales.Count > 0)
                            foreach (Modelo.Sucursal suc in b.Empresa.Sucursales)
	                        {   
                                //Se muestra la coordenada de cada sucursal
                                //MessageBox.Show(bk.Beneficio.Empresa.Descripcion + ">>" + suc.Descripcion + "@" + suc.Latitud + "/" + suc.Longitud);
	                        }
                        //b.Empresa = svc.ObtenerEmpresa((int)b.Empresa.Codigo);
                        //b.Empresa.Sucursales = svc.ObtenerSucursalesEmpresa((int)b.Empresa.Codigo);
                    }  

                    //listBox1.Items.Add(bk.Beneficio.Descripcion);
                }
            }
            ts = new TimeSpan( DateTime.Now.Ticks - dtIni.Ticks);
            MessageBox.Show( string.Format("Listo en: {0}.{1} segundos", ts.Seconds, ts.Milliseconds/1000));
                
            //listBox1.DataSource = lst;

        }

        //redeem
        private void button1_Click(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count == 1)
            {
                Modelo.BeneficioKonectado knBen = (Modelo.BeneficioKonectado)listView1.SelectedItems[0].Tag;
                if (knBen != null)
                {
                    svc.NotificarBeneficioKonectado(knBen);
                    MessageBox.Show("Se notificó el beneficio");
                }
            }
        }

        //crear konectado
        private void button2_Click(object sender, EventArgs e)
        {

            //ReglasNegocio.LogicaNegocio cln = new ReglasNegocio.LogicaNegocio();
            //Konecta.Modelo.Konectado ben = cln.ObtenerKonectado("", "", "", 3);
            //MessageBox.Show(ben.NombreCompleto);

            //return;

            Modelo.Konectado kon = new Modelo.Konectado()
            {
                Alias = "ODLeon",
                Apellidos = "DLeon",
                Confirmacion = null,
                Correo = "odleon@norkut.com.ve",
                DatosSeguridad = (new Modelo.SeguridadKonectado() { Contrasenia = "12345", PreguntaSecreta = "12345", Respuesta = "12345" }),
                EstadoCivil = new Modelo.EstadoCivil() { Codigo = 'c', Descripcion = "Casado" },
                EstatusKonecta = new Modelo.CodigoDescripcion() { Codigo = 3, Descripcion = "Activo" },
                FechaIngreso = DateTime.Today,
                FechaNacimiento = new DateTime(2014, 12, 5),
                Nivel = 0,
                NombreUsuario = "odleon",
                NroHijos = 0,
                NumeroDocumento = "11856374",
                PaisOrigen = new Modelo.CodigoDescripcion() { Codigo = 1, Descripcion = "Vzla" },
                Profesion = new Modelo.CodigoDescripcion() { Codigo = 1, Descripcion = "No asignada" },
                Sexo = 'M',
                Telefono = ""
            };

            long codValidador = svc.RegistrarKonectado(kon);

            if (kon.Codigo > 0)
                MessageBox.Show(String.Format("Konectado agregado codigo [{0}]!", kon.Codigo));
            else
                MessageBox.Show("Error insertando", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            
        }

        //login
        Modelo.Konectado itsMe;
        private void button3_Click(object sender, EventArgs e)
        {



            //Modelo.Konectado k = svc.ObtenerKonectado("elvis.gonzalez@outlook.com", "", "", 0);

            //svc.ReestablecerContraseniaKonectado(k, "");

            try
            {
                label2.Text = "";
                itsMe = svc.LoginKonectado(tUser.Text, tPwd.Text, new Modelo.MedioDifusion() { Codigo = Modelo.MedioDifusion.AplicacionMovil });
                if (itsMe != null)
                    label2.Text = itsMe.NombreCompleto;

                MessageBox.Show(itsMe.NombreCompleto, "Bienvenido");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1)
            {
                Modelo.BeneficioKonectado knBen = (Modelo.BeneficioKonectado)listView1.SelectedItems[0].Tag;
                if (knBen != null)
                {
                    Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
                    svc.UtilizarbeneficioKonectadoMovil(knBen.Beneficio.Codigo, kn.Codigo, 1);
                    MessageBox.Show("Se utilizó el beneficio");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //int p1, p3;
            //string p2;

            //p1 = int.Parse(textBox2.Text);
            //int.TryParse(textBox4.Text, out p3);
            //p2 = textBox3.Text.Trim();

            //List<Modelo.Categoria> lst = svc.ObtenerCategoria(p1, p2, p3);
            //if (lst.Count > 0)
            //    if (lst.Count == 1)
            //        MessageBox.Show(lst[0].Codigo + " - " + lst[0].Descripcion);
            //    else
            //    {
            //        foreach (Modelo.Categoria cat in lst)
            //        {
            //            listBox1.Items.Add(cat.Codigo + " - " + cat.Descripcion);
            //        }
            //    }
            
            listBox1.DisplayMember = "Descripcion";
            List<Modelo.Categoria> lista = svc.ObtenerCategoria(0, string.Empty, 0, false);
            listBox1.DataSource = lista;


        }

        private void button6_Click(object sender, EventArgs e)
        {

            List<Modelo.Beneficio> li = svc.ObtenerBeneficiosFavoritosKonectado(1713408);

            MessageBox.Show(li.Count.ToString());

            //List<Modelo.Beneficio> benefs = svc.ObtenerListaBeneficios(0);
            //lvwBenefs.Items.Clear();

            //foreach (Modelo.Beneficio benef in benefs)
            //{
            //    lvwBenefs.Items.Add(new ListViewItem() { Text = benef.Descripcion, Tag = benef });
            //}

            //Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
            //List<Modelo.Sucursal> sucs = svc.ObtenerSucursalesBeneficioKonectado(kn.Codigo);

            //foreach (Modelo.Sucursal s in sucs)
            //{
            //    MessageBox.Show(s.Descripcion);
            //}

        }

        private void lvwBenefs_DoubleClick(object sender, EventArgs e)
        {
            if (lvwBenefs.SelectedItems.Count != 1) return;
            listBox2.Items.Clear();
            Modelo.Beneficio myBen = (Modelo.Beneficio)lvwBenefs.SelectedItems[0].Tag;
            List<Modelo.Konectado> kons = svc.ObtenerKonectadosBeneficio(myBen.Codigo);

            Modelo.Regla rule = svc.ObtenerRegla(myBen.Regla.Codigo);
            rule.Filtros = svc.ObtenerFiltrosReglasBeneficio(rule.Codigo);
            foreach (Modelo.Filtro filter in rule.Filtros)
            {
                MessageBox.Show(filter.Des_FiltroRegla);
            }
            
            if(kons.Count > 0)
                foreach (Modelo.Konectado k in kons)
                {
                    listBox2.Items.Add(k.NombreCompleto);
                }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            List<Konecta.Modelo.Rol> rols = svc.ObtenerListaRoles();
            listBox3.Items.Clear();
            foreach (Konecta.Modelo.Rol rol in rols)
            {
                listBox3.Items.Add(rol.Descripcion);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            List<Konecta.Modelo.Rol> rols = svc.ObtenerListaRoles();
            listBox3.Items.Clear();
            foreach (Konecta.Modelo.Rol rol in rols)
            {
                rol.ListaAcciones = svc.ObtenerAcciones(rol.Codigo);
                listBox3.Items.Add(rol.Descripcion);
                foreach (Konecta.Modelo.Acciones act in rol.ListaAcciones)
                {
                    listBox3.Items.Add("    " + act.Descripcion);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<Modelo.CodigoDescripcion> listaMaestros = new List<Modelo.CodigoDescripcion>();

            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Marcas" }); // 1
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "TipoBeneficio" }); // 2
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Rol" }); // 3
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Tipos Categoria" }); // 4
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Estatus" }); // 5
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Ramo Empresa" }); // 6
            listaMaestros.Add(new Modelo.CodigoDescripcion() { Codigo = listaMaestros.Count + 1, Descripcion = "Medio difusión" }); // 7

            cboMasters.ValueMember = "Codigo";
            cboMasters.DisplayMember = "Descripcion";
            cboMasters.DataSource = listaMaestros;

        }

        private void cboMasters_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //listBox4.Items.Clear();
            listBox4.ValueMember = "Codigo";
            listBox4.DisplayMember = "Descripcion";

            switch (int.Parse(cboMasters.SelectedValue.ToString()))
            {
                case 1:
                    List<Modelo.Marca> lstMark = svc.ObtenerListaMarca("");
                    listBox4.DataSource = lstMark;
                    break;
                case 2:
                    List<Modelo.TipoBeneficio> lstTB = svc.ObtenerListaTiposBeneficio();
                    listBox4.DataSource = lstTB;
                    break;
                case 3:
                    List<Modelo.Rol> lstRol = svc.ObtenerListaRoles("");
                    listBox4.DataSource = lstRol;
                    break;
                case 4:
                    List<Modelo.TipoCategoria> lstTC = svc.ObtenerListaTiposCategoria();
                    listBox4.DataSource = lstTC;
                    break;
                case 5:
                    List<Modelo.Estatus> lstEst = svc.ObtenerListaEstatus();
                    listBox4.DataSource = lstEst;
                    break;
                case 6:
                    List<Modelo.Ramo> lstRamo = svc.ObtenerListaRamoEmpresa(0, "");
                    listBox4.DataSource = lstRamo;
                    break;
                case 7:
                    List<Modelo.MedioDifusion> lstMed = svc.ObtenerListaMedioDifusion(0, "");
                    listBox4.DataSource = lstMed;
                    break;
                    
                default:
                    break;
            }

            label4.Text = string.Format(label4.Tag.ToString(), listBox4.Items.Count);
            
        }

        private void listBox4_DoubleClick(object sender, EventArgs e)
        {
            if (listBox4.SelectedIndex < 0) return;

            lCodigoobj.Text = listBox4.SelectedValue.ToString();
            lDescObj.Text = listBox4.GetItemText(listBox4.SelectedItem);

        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1)
            {
                Modelo.Beneficio ben = svc.ObtenerListaBeneficios(0).First();
                ben = svc.ObtenerEstatusbeneficio(ben);
                MessageBox.Show(ben.Estatus.Descripcion);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (textBox6.Text.Trim() != string.Empty && textBox5.Text.Trim() != string.Empty)
            {
                try
                {
                    Modelo.Usuario user = svc.LoginUser(textBox6.Text.Trim(), textBox5.Text.Trim());
                    if (user == null) 
                        MessageBox.Show("Error en login");

                    label5.Text = user.Nombre + " " + user.Apellido;

                    List<Modelo.Rol> roles = svc.ObtenerRolesUsuario(user.Codigo, 1);

                    label6.Text = string.Format("Rol: {0}", roles[0].Descripcion);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            List<Modelo.SolicitudBeneficio> solics = svc.ObtenerSolicitudBeneficio(0, 0, "", 0, 0);

            if (solics.Count > 0)
            {
                foreach (Modelo.SolicitudBeneficio sben in solics)
                {
                    MessageBox.Show(string.Format("{0}: [{1}]", sben.Descipcion, sben.CantidadInicial));
                }
            }

        }

        private void button12_Click(object sender, EventArgs e)
        {
            //Modelo.Usuario usr = svc.LoginUser(textBox8.Text, textBox7.Text);
            //Modelo.Usuario usr = svc.LoginUser("elvis.gonzalez@outlook.com", "12345");
            Modelo.Konectado usr = svc.LoginKonectado("elvis.gonzalez@outlook.com", "12345", new Modelo.MedioDifusion() { Codigo = Modelo.MedioDifusion.AplicacionMovil });

            Modelo.Rol rolUsr = svc.ObtenerRolesUsuario(usr.Codigo, 0).First();

            MessageBox.Show(string.Format("Compania: [{0}, {1}] - Rol: {2}", rolUsr.Compania.Codigo, rolUsr.Compania.Descripcion, rolUsr.Descripcion));

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Modelo.Beneficio ben = new Modelo.Beneficio();
            ben.Beneficiados = new List<Modelo.Konectado>();

            //contenido
            
            FileInfo fileInfo = new FileInfo(@"C:\Desarrollo\Konecta\Konecta\Konecta.HostingPruebas\KnLgBl.png");
            byte[] img = new byte[fileInfo.Length];
            using (FileStream fs = fileInfo.OpenRead())
            {
                fs.Read(img, 0, img.Length);
            }

            Modelo.Contenido cont = new Modelo.Contenido()
            {
                CantidadKonects = 0,
                Descripcion = "Contenido prueba"
                //,Imagen = img
            };

            //Konectado beneficiado
            Modelo.Konectado kon = svc.ObtenerKonectado("", "11738217");
            ben.Beneficiados.Add(kon);

            Modelo.Regla rule = new Modelo.Regla();
            rule.Descripcion = "regla beneficio";
            rule.Fecha = DateTime.Today;
            rule.Operador = svc.ObtenerUsuarioOperador(1);
            rule.Filtros = new List<Modelo.Filtro>();
            Modelo.CampoFiltro field = new Modelo.CampoFiltro() { Cod_CampoFiltroReglas = 1, Tabla = "Maestro.Konectados", Campo = "Fecha" };
            rule.Filtros.Add(new Modelo.Filtro() { Condicion = "", ValorInicial = "1", ValorFinal = "2", Des_FiltroRegla = "filtro regla", Campo = field });

            ben.CantidadBeneficiados = 1;
            //ben.Contenido = cont;
            ben.Descripcion = "descripcion de prueba";
            ben.Empresa = svc.ObtenerEmpresa(1);
            ben.Estatus = svc.ObtenerEstatus(5);
            ben.FechaCreacion = DateTime.Now;
            ben.FechaInicio = new DateTime(2014, 8, 15);
            ben.FechaVencimiento = new DateTime(2014, 9, 15);
            ben.KonectsAdicionales = 0;
            ben.Regla = rule;
            ben.TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = 1, Descripcion = "" };
            ben.Titulo = "TIENES UN BENEFICIO";
            ben.UsuarioCreador = svc.ObtenerUsuarioOperador(1);

            ben = svc.InsertarBeneficio(ben, null);


        }

        private void button14_Click(object sender, EventArgs e)
        {
            Modelo.Usuario usr = svc.ObtenerUsuarioOperador(0, textBox8.Text);
            usr.Roles = svc.ObtenerRolesUsuario(usr.Codigo, 1);
            try
            {

                string sPattern = @"^(?=(.*\d){1})(?=.*[a-z])(?=.*[A-Z]).{8,15}$";

                if (Regex.IsMatch(textBox7.Text, sPattern))
                    svc.CambiarContrasenia(usr, textBox7.Text, "12345");
                else
                    MessageBox.Show("No cumple con requisitos");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show(usr.Nombre);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Modelo.Empresa emp = svc.ObtenerEmpresa(int.Parse(textBox9.Text));
            MessageBox.Show(emp.Descripcion + "-" + emp.Telefono + "-" + emp.Direccion);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            
            //txtXML.Text = svc.ObtenerDatasetResultadoMDX("SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM Sucursales].[Jerarquia Empresa].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS").ToString();
            txtXML.Text = svc.ObtenerDatasetResultadoMDX("SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Sucursales].[Jerarquia Empresa].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM Sucursales].[Jerarquia x Formato].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM [CuboOLAP_Konecta] WHERE ([Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS").ToString();

        }

        private void button17_Click(object sender, EventArgs e)
        {
            string cName = @"C:\Desarrollo\Konecta\_Resultados MDX\Total por ramo empresa.xml";
            DataSet ds = new DataSet();
            ds.ReadXml(cName, XmlReadMode.Auto);
            MessageBox.Show("xx");
        }

        private void button18_Click(object sender, EventArgs e)
        {

            if(itsMe == null) return;

            itsMe.MisKonexiones = svc.ObtenerTodasMisKonexiones(ref itsMe);

            List<Modelo.Konexiones> kxPending = svc.ObtenerKonexionesPorAprobar(ref itsMe);
            List<Modelo.Konexiones> kxWaiting = svc.ObtenerKonexionesPendientes(ref itsMe);

            int xaprobar = kxPending.Count;
            int xwait = kxWaiting.Count;

            MessageBox.Show(string.Format("Tienes [{0}] konexiones por aprobar/rechazar y [{1}] konexion en Espera por respuesta", xaprobar, xwait));

        }

        Konecta.Modelo.Konectado usr = null;
        Konecta.Modelo.Konectado usr2 = null;

        Konecta.Modelo.Konexiones knxSelected = null;

        private void bLoaduser_Click(object sender, EventArgs e)
        {

            if (tUserToLoad.Text != "")
                usr = svc.ObtenerKonectado(tUserToLoad.Text, "");

            if (usr != null)
            {
                usr.MisKonexiones = svc.ObtenerTodasMisKonexiones(ref usr);
                label7.Text = usr.NombreCompleto;
            }

            if (usr.MisKonexiones.Count > 0)
            {
                Modelo.Konectado kTmp;
                //listBox5.Items.Clear();

                
                listBox5.ValueMember = "Codigo";
                listBox5.DataSource = usr.MisKonexiones;

                //string txt;
                //foreach (Modelo.Konexiones kon in usr.MisKonexiones)
                //{
                //    kTmp = svc.ObtenerKonectado("", "", "", kon.KonectadoRelacion.Identificador);
                //    kon.KonectadoRelacion = kTmp;
                //    txt = kon.Enviada ? "--> " : "<-- ";
                //    listBox5.Items.Add(txt + kTmp.NombreCompleto);
                //}
            }

        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (textBox10.Text != "")
                usr2 = svc.ObtenerKonectado(textBox10.Text, "");

            if (usr2 != null)
            {
                usr2.MisKonexiones = svc.ObtenerTodasMisKonexiones(ref usr2);
                label8.Text = usr2.NombreCompleto;
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (usr == null || usr2 == null)
                return;

            Konecta.Modelo.Konexiones knNew = new Modelo.Konexiones()
            {
                Enviada = true,
                Estatus = new Modelo.Estatus() { Codigo = (long)Konecta.Modelo.Konexiones.EstatusKonexionFiltro.Pendientes },
                FechaRelacion = DateTime.Today,
                TipoKonexion = new Modelo.TipoKonexion() { Codigo = 1, Descripcion = "", GrupoFamiliar = false },
                KonectadoRelacion = usr2
            };

            try
            {
                knNew = svc.InsertarSolicitudKonexion(usr, knNew);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listBox5_Format(object sender, ListControlConvertEventArgs e)
        {
            Modelo.Konexiones kk = e.ListItem as Modelo.Konexiones;

            string sval = kk.Enviada ? "--> " : "<-- ";

            if (!kk.Estatus.Codigo.Equals(17))
            {
                switch (kk.Estatus.Codigo)
                {
                    case 18:
                        sval = "ok- ";
                        break;
                    case 19:
                        sval = "-X- ";
                        break;
                    case 20:
                        sval = "-.- ";
                        break;
                    default:
                        sval = kk.Enviada ? "--> " : "<-- ";
                        break;
                }
            }                

            sval += kk.KonectadoRelacion.NombreCompleto;

            e.Value = sval;

        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (knxSelected.Enviada)
            {
                MessageBox.Show("¡La enviaste tu!");
                return;
            }

            svc.AceptarSolicitudKonexion(knxSelected);

        }

        private void listBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            knxSelected = (Modelo.Konexiones)listBox5.SelectedItem;
        }

        private void button24_Click(object sender, EventArgs e)
        {

            List<Modelo.Beneficio> list = svc.ObtenerBeneficiosFavoritosKonectado(1187179, 0);
            listBox6.ValueMember = "Codigo";
            listBox6.DisplayMember = "Descripcion";

            if (list.Count > 0)
                listBox6.DataSource = list;
        }

        private void button25_Click(object sender, EventArgs e)
        {

            Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
            Modelo.Beneficio bn = (Modelo.Beneficio)listBox6.SelectedItem;

            //bn.Contenido = svc.ObtenerContenidoBneficio (bn, 0);

            //if (svc.GuardarPublicacion(kn.Codigo, 5, bn.Codigo))
            //    MessageBox.Show("Marcado como favorito");

        }

        private void button31_Click(object sender, EventArgs e)
        {
            Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
            Modelo.Beneficio bn = (Modelo.Beneficio)listBox6.SelectedItem;

            if (svc.EliminarBeneficioFavorito(bn.Codigo, kn.Codigo, true))
                MessageBox.Show("Eliminado de favoritos");
        }

        private void button26_Click(object sender, EventArgs e)
        {

            Konecta.Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox1.Text, string.Empty, 0);
            Modelo.Beneficio bn = (Modelo.Beneficio)listBox6.SelectedItem;
            if(svc.NoMeGustaPublicacion(kn.Codigo, 5, bn.Codigo))
                MessageBox.Show("Marcado como NO ME GUSTA");

        }

        Modelo.BeneficioKonectado bkTrivia = null;
        
        private void button27_Click(object sender, EventArgs e)
        {
            //Crea el objeto KONECTADO a partir de un numero de cedula
            Modelo.Konectado kn = svc.ObtenerKonectado(string.Empty, textBox11.Text, string.Empty, 0); 
            List<Modelo.BeneficioKonectado> benesK = null;
            if (kn != null) //Si la persona existe en KONECTA busca sus Beneficios
                benesK = svc.ObtenerBeneficios(kn, 0, 1);


            //Se verifica por cada beneficio activo del KONECTADO si alguno es de trivia
            foreach(Modelo.BeneficioKonectado bn in benesK)
            {
                if(bn.Beneficio.TipoBeneficio.Codigo == 6 && bn.IntentosRestantes > 0)
                {
                    bkTrivia = bn;
                    lBnTrivia.Text = bn.Beneficio.Descripcion;
                    MessageBox.Show("Disparar trivia de: " + bn.Beneficio.Descripcion);

                }
            }

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void button28_Click(object sender, EventArgs e)
        {
            if (bkTrivia == null) return;

            if (svc.ActualizarRespuestaCorrecta(bkTrivia))
                MessageBox.Show("Dirijase a Konecta Kiosco");

        }

        private void button29_Click(object sender, EventArgs e)
        {
            if (bkTrivia == null) return;

            if (svc.ActualizarIntentoFallido(bkTrivia))
            {
                bkTrivia.IntentosRestantes--;
                if (bkTrivia.IntentosRestantes > 1)
                    MessageBox.Show("Intente con su proxima compra");
            }
        }

        private void button30_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(DateTime.Today.ToString("yyyy-MM-ddT00::0000.000"));

            List<Modelo.Cons_UnidxDescripcion> lista = svc.ObtenerConsumoxHoraxSocio(1, int.Parse(comboBox1.SelectedItem.ToString()), "Consumos");
            txtXML.Text = string.Empty;
            foreach (Modelo.Cons_UnidxDescripcion cns in lista)
            {
                txtXML.Text += cns.Descripcion + " >> " + cns.Cons_Unid + Environment.NewLine;
            }

        }

        private void button32_Click(object sender, EventArgs e)
        {
            List<Modelo.Beneficio> bs = svc.ObtenerBeneficiosxSucursal(1685757, 1);

            foreach (Modelo.Beneficio b in bs)
	        {
                MessageBox.Show(b.Descripcion);
	        }

        }

        
        

    }
}