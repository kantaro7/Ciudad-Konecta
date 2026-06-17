using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Konecta.ReglasNegocio
{
    partial  class LogicaNegocio : ILogicaNegocio
    {

        public List<Modelo.SolicitudConsultoria> ObtenerListaSolicitudConsultoriaxEmpresa(long  CodigoEmpresa, long CodigoEstatus)
        {
            if (CodigoEmpresa == 0) throw new ArgumentNullException("Debe especificar el código de solicitud a consultar ");

            try
            {
                Modelo.SolicitudConsultoria solicitud = new Modelo.SolicitudConsultoria();
                return AD.ObtenerSolicitudConsultoria(0, CodigoEmpresa, 0, CodigoEstatus);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Modelo.Konectado> ObtenerListaKonectadoPromocionbyPatronProducto(long CodigoProducto, long CodigoPatron, int CodigoPeriodo)
        {
            if (CodigoProducto == 0) throw new ArgumentNullException("Debe especificar el código del producto");
            if (CodigoPatron == 0) throw new ArgumentNullException("Debe especificar el código del Patron");

            try
            {
                //Modelo.SolicitudConsultoria solicitud = new Modelo.SolicitudConsultoria();
                //Obtener LIstado de Konectados a partir de un patron, producto, periodo
                //AD.obtenerkon
                //return AD.ObtenerSolicitudConsultoria(0, CodigoEmpresa, 0, CodigoEstatus);
                List<Modelo.Konectado> lKonectado = AD.ObtenerKonectadoSolicitudBeneficio(CodigoProducto, CodigoPatron, CodigoPeriodo);
                return lKonectado;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        } 
         
        public long InsertarSolicitudConsultoria(Modelo.SolicitudConsultoria Solicitud)
        {

            if (Solicitud == null)
                throw new ArgumentNullException("No se envió los datos de la solicitud de cosultoría");

            if (Solicitud.Descripcion.Trim() == string.Empty)
                throw new ArgumentNullException("Debe indicar el motivo de la solicitud de consultoría");

            long codigo = AD.InsertarSolicitudConsultoria(Solicitud);
            if (codigo == 0)
                throw new Exception("No se pudo insertar el registro");

            Solicitud.Codigo = codigo;
            return codigo;

        }

        public void ActualizarSolicitudConsultoria(Modelo.SolicitudConsultoria Solicitud)
        {
            if (Solicitud == null)
                throw new ArgumentNullException("No se envió los datos de la solicitud de cosultoría");

            if (Solicitud.Descripcion.Trim() == string.Empty)
                throw new ArgumentNullException("Debe indicar el motivo de la solicitud de consultoría");

            AD.ActualizarSolicitudConsultoria(Solicitud);

        }



    }
}
