using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    partial class LogicaNegocio : ILogicaNegocio
    {

        public List<Modelo.Konexiones> ObtenerTodasMisKonexiones(ref Modelo.Konectado konectadoEnvia)
        {

            List<Modelo.Konexiones> listaKonexiones = AD.ObtenerKonexionesEnviadas(konectadoEnvia, Modelo.Konexiones.EstatusKonexionFiltro.Todas);

            return listaKonexiones;

        }

        public List<Modelo.Konexiones> ObtenerKonexionesPorAprobar(ref Modelo.Konectado konectadoRecibe)
        {

            long codEstatus = (long)Modelo.Konexiones.EstatusKonexionFiltro.Pendientes;

            long konectadoID = konectadoRecibe.Codigo;

            if(konectadoRecibe.MisKonexiones == null)
                konectadoRecibe.MisKonexiones = ObtenerTodasMisKonexiones(ref konectadoRecibe);

            var konexPorAprobar = from allKons in konectadoRecibe.MisKonexiones
                                  where allKons.Estatus.Codigo == codEstatus && allKons.KonectadoRelacion.Codigo == konectadoID
                                  select allKons;

            return konexPorAprobar.ToList<Modelo.Konexiones>();

        }

        public List<Modelo.Konexiones> ObtenerKonexionesPendientes(ref Modelo.Konectado konectadoEnvia)
        {

            long codEstatus = (long)Modelo.Konexiones.EstatusKonexionFiltro.Pendientes;

            long konectadoID = konectadoEnvia.Codigo;

            if (konectadoEnvia.MisKonexiones == null)
                konectadoEnvia.MisKonexiones = ObtenerTodasMisKonexiones(ref konectadoEnvia);

            var konexPorAprobar = from allKons in konectadoEnvia.MisKonexiones
                                  where allKons.Estatus.Codigo == codEstatus && allKons.KonectadoRelacion.Codigo != konectadoID
                                  select allKons;

            return konexPorAprobar.ToList<Modelo.Konexiones>();

        }


        public List<Modelo.Konexiones> ObtenerActividadMisKonexiones(long CodigoKonectado)
        {
            if (CodigoKonectado == 0) throw new ArgumentNullException("Debe especificar el konectado a consultar las konexiones");

            Modelo.Konectado konectado = new Modelo.Konectado();
            konectado.Codigo = CodigoKonectado;
            konectado.MisKonexiones = ObtenerTodasMisKonexiones(ref konectado);

            foreach (Modelo.Konexiones konexion in konectado.MisKonexiones)
            {
                if (konexion.KonectadoRelacion.MisEventos == null)
                    konexion.KonectadoRelacion.MisEventos = new List<Modelo.Evento>();
                if (konexion.KonectadoRelacion.MisEventos.Count == 0)
                    konexion.KonectadoRelacion.MisEventos = AD.ObtenerEventosKonectado(konexion.KonectadoRelacion.Codigo);

                if (konexion.KonectadoRelacion.Beneficios == null)
                    konexion.KonectadoRelacion.Beneficios = new List<Modelo.BeneficioKonectado>();
                if (konexion.KonectadoRelacion.Beneficios.Count == 0)
                    konexion.KonectadoRelacion.Beneficios = AD.ObtenerBeneficiosKonectadoSinMedio(konexion.KonectadoRelacion.Codigo, 0);
            }

            return konectado.MisKonexiones;

        }

        public Modelo.Konexiones InsertarSolicitudKonexion(Modelo.Konectado konectadoEnvia, Modelo.Konexiones konexionNueva)
        {

            if (konectadoEnvia.MisKonexiones == null)
                konectadoEnvia.MisKonexiones = AD.ObtenerKonexionesEnviadas(konectadoEnvia, Modelo.Konexiones.EstatusKonexionFiltro.Todas);

            var kFiltro = from miKons in konectadoEnvia.MisKonexiones
                          where miKons.KonectadoRelacion.Codigo == konexionNueva.KonectadoRelacion.Codigo
                          select miKons;

            if (kFiltro.Count() > 0)
                throw new Exception("Ya existe una relación con esta persona");

            Modelo.Konexiones konResultado = AD.InsertarKonexion(konectadoEnvia, konexionNueva);

            if (konResultado.Codigo > 0) // envía correo de invitación
            {
                AD.EnviarCorreo(konexionNueva.KonectadoRelacion.Correo, "Tienes una invitación a Konectarte!", "");
                konexionNueva = konResultado;
            }

            return konexionNueva;
        }

        public bool AceptarSolicitudKonexion(Modelo.Konexiones konexionAceptar)
        {

            bool respuesta = false;

            if (konexionAceptar != null)
                respuesta = AD.ActualizarEstatusKonexion(konexionAceptar, Modelo.Konexiones.EstatusKonexionFiltro.Aprobadas);
            else
                throw new ArgumentNullException("Debe especificar la konexion");

            return respuesta;

        }

        public bool RechazarSolicitudKonexion(Modelo.Konexiones konexionRechazar)
        {
            bool respuesta = false;

            if (konexionRechazar != null)
                respuesta = AD.ActualizarEstatusKonexion(konexionRechazar, Modelo.Konexiones.EstatusKonexionFiltro.Rechazadas);
            else
                throw new ArgumentNullException("Debe especificar la konexion");

            return respuesta;
        }

        public bool CancelarSolicitudKonexion(Modelo.Konexiones konexionCancelar)
        {
            bool respuesta = false;

            if (konexionCancelar != null)
                respuesta = AD.ActualizarEstatusKonexion(konexionCancelar, Modelo.Konexiones.EstatusKonexionFiltro.Canceladas);
            else
                throw new ArgumentNullException("Debe especificar la konexion");

            return respuesta;

            


        }
    }
}
