using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Konecta.HostingPruebas
{
    public partial class Form2 : Form
    {
        public ReglasNegocio.LogicaNegocio _logica = new ReglasNegocio.LogicaNegocio();

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int codBeneficio = 22;
            long medDifusion = 5;
            Modelo.Konectado yo = _logica.ObtenerKonectado("", "11738217", "", 0);

            if (yo != null)
                if (_logica.GuardarPublicacion(yo.Codigo, medDifusion, codBeneficio))
                    MessageBox.Show("Guardado...");


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string cod = _logica.UtilizarbeneficioKonectadoMovil(5, 1713428, 5);
            MessageBox.Show(cod);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            long cod = _logica.InsertarBeneficioKonectado(2, "11738217");
            MessageBox.Show(cod.ToString());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_logica.EliminarBeneficioFavorito(22, 435178, false))
               MessageBox.Show("Eliminado");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Modelo.Konectado k = _logica.ObtenerKonectado("", "11856374", "", 0);

            List<Modelo.Beneficio> bk = _logica.ObtenerBeneficiosActivosKonecta(0, 5, k.Codigo);

            MessageBox.Show(bk.Count.ToString());

        }

        private void button6_Click(object sender, EventArgs e)
        {

            Modelo.MedioDifusion md = new Modelo.MedioDifusion() { Codigo = Modelo.MedioDifusion.AplicacionMovil, Descripcion = "Mobile" };

            Modelo.Konectado k = _logica.LoginKonectado("madelyn.leos@sigosa.com", "12345", md);
            if (k != null) MessageBox.Show("loggeado");

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Modelo.Konectado kn = _logica.ObtenerKonectado("", "11738217", "", 0);
            if (kn != null)
            {

                // ESTABLECES LOS VALORES NUEVOS DEL KONECTADO
                kn.NombreUsuario = "ELVIS E.";
                kn.Apellidos = "GONZALEZ A";
                kn.DatosSeguridad = _logica.ObtenerDatosSeguridadKonectado(kn.Codigo);
                //LLAMAS LA ACTUALIZACION DE DATOS
                _logica.ActualizarDatosKonectado(kn);

                //CAMBIAS LA CONTRASEÑA POR LA ESCRITA EN LA INTERFAZ
                string contrasenia = "EEGA54321.";
                _logica.CambiarContraseniaKonectado(kn, contrasenia);

            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Modelo.Konectado kon = _logica.ObtenerKonectado("", "11738217");

            if (kon == null) return;

            if(_logica.NoMeGustaPublicacion(kon.Codigo, 5, 10))
                MessageBox.Show("Marcado");


        }

        private void button9_Click(object sender, EventArgs e)
        {
            Modelo.Konectado yo = _logica.ObtenerKonectado("", "11738217", "", 0);
            if (yo == null) return;

            List<Modelo.Beneficio> lista = _logica.ObtenerBeneficiosFavoritosKonectado(yo.Codigo, 0, 5);

            MessageBox.Show(lista.Count.ToString());

        } 
    }
}
