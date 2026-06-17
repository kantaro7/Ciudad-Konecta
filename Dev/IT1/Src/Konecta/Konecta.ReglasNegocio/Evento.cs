using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {

        /// <summary>
        /// Inserta el evento producido por cada konectado
        /// </summary>
        /// <param name="pEvento">El tipo de evento generado</param>
        /// <param name="pKonectado">El konectado que genero el evento</param>
        /// <returns></returns>
        public long InsertarEventoKonectado(Modelo.Evento pEvento, Modelo.Konectado pKonectado)
        {

            if (pEvento == null) throw new ArgumentNullException("pEvento");
            if (pKonectado == null) throw new ArgumentNullException("pKonectado");

            return AD.InsertarEventoKonectado(pEvento, pKonectado.Codigo, pKonectado.TerritorioActual.Codigo); 

        }

        /// <summary>
        /// Guarda la publicacion/beneficio como favorito del konectado
        /// </summary>
        /// <param name="CodigoKonectado">Codigo del Konectado</param>
        /// <param name="CodigoMedioDifusion">Codigo del medio de difusion donde se marco como favorito</param>
        /// <param name="CodigoContenido">Codigo del contenido marcado</param>
        /// <returns>BOOL, representa s se logro realizar la operación</returns>
        public bool GuardarPublicacion(long pKonectado, long pMedioDifusion, long pBeneficio, long TipoBeneficio = 0)
        {
            bool ret = false;
            try
            {
                Modelo.Konectado kn = AD.ObtenerKonectado(pKonectado, null, null);
                if (kn == null) return false;

                if (kn.EstatusKonecta.Codigo != Modelo.Konectado.CompletoActivo) return false;

                Modelo.Beneficio bnf = AD.ObtenerBeneficio(pBeneficio, 0, 0, 0,0).First();

                var Favoritos = ObtenerBeneficiosFavoritosKonectado(pKonectado, 0, 0);

                if (bnf == null) return false;

                List<Modelo.MedioDifusion> mdfs = ObtenerMedioDifusionxBeneficio(pBeneficio);

                List<Modelo.BeneficioKonectado> bks = ObtenerBeneficios(kn, 0, (int)pMedioDifusion);

                var bklista = from bene in Favoritos
                              where bene.Codigo == pBeneficio
                              select bene;

                if (bklista.Count() > 0) throw new Exception("¡Ya lo tienes en tus favoritos!");

                if (bnf.TipoBeneficio.Codigo != 5 && bnf.TipoBeneficio.Codigo != 3 && bnf.TipoBeneficio.Codigo != 2)
                {

                    //bool disponible = true;
                    if (bnf.CantidadDisponible == 0)
                        throw new Exception("¡El beneficio no tiene disponibilidad en este momento!");

                    var FavCupones = Favoritos.Where(x => x.TipoBeneficio.Codigo != 5 && x.TipoBeneficio.Codigo != 3).ToList<Modelo.Beneficio>();

                    //var lista = Favoritos.Where(x => x.Codigo == pBeneficio).ToList<Modelo.Beneficio>();

                    //validar que no tenga mas de 6 elementos en el wallet
                    if (FavCupones.Count > 5) throw new Exception("¡Su lista de favoritos esta llena! Libere un espacio");

                    //validar que el beneficio no lo tenga agregado y el beneficio este disponible
                    //if (bklista.Count() == 0 && disponible)

                    Modelo.BeneficioKonectado bkNew = new Modelo.BeneficioKonectado()
                    {
                        Aplicado = false,
                        Beneficio = bnf,
                        Estatus = new Modelo.Estatus() { Codigo = 6 },

                        Evento = new Modelo.Evento() { Tipo = new Modelo.TipoEvento() { Codigo = Modelo.TipoEvento.MeGusta } },
                        IntentosRestantes = 0
                    };
                    //se inserta en la tabla BeneficioKonectado
                    bkNew = InsertarBeneficioKonectado(bkNew, kn.Codigo, TipoBeneficio);

                }


                foreach (var mdf in mdfs)
                {
                    ret = AD.InsertarBeneficioFavorito(bnf, kn, mdf);
                }

                bnf.Contenido = ObtenerContenidoBeneficio(bnf, (int)pMedioDifusion);
                long CodEventoK = InsertarEventoKonectado(new Modelo.Evento()
                    {
                        Fecha = DateTime.Now,
                        MedioDifusion = new Modelo.MedioDifusion() { Codigo = pMedioDifusion },
                        Tipo = new Modelo.TipoEvento() { Codigo = Modelo.TipoEvento.MeGusta },
                        Contenido = new Modelo.Contenido() { Codigo = bnf.Contenido.Codigo }
                    }, kn);

                if (CodEventoK == 0) return false;


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ret;
        }

        public void CompartirPublicacion(long CodigoKonectado, long CodigoKonectadoComparte, long CodigoMedioDifusion, long Cod_Contenido)
        {
        }

        public bool NoMeGustaPublicacion(long pKonectado, long pMedioDifusion, long pBeneficio)
        {

            if (pKonectado == 0) return false;
            if (pMedioDifusion == 0) return false;
            if (pBeneficio == 0) return false;

            Modelo.Konectado kn = AD.ObtenerKonectado(pKonectado, null, null);
            Modelo.Beneficio ben = null;
            List<Modelo.Beneficio> benes = AD.ObtenerBeneficio(pBeneficio, 0, 0, 0,0);
            if (benes.Count > 0)
                ben = benes.First();

            ben.Contenido = ObtenerContenidoBeneficio(ben, (int)pMedioDifusion);

            if (kn == null) return false;

            long CodEventoK = InsertarEventoKonectado(new Modelo.Evento()
            {
                Fecha = DateTime.Now,
                MedioDifusion = new Modelo.MedioDifusion() { Codigo = pMedioDifusion },
                Tipo = new Modelo.TipoEvento() { Codigo = Modelo.TipoEvento.NOmeGusta },
                Contenido = ben.Contenido
            }, kn);
            
            return true;

        }

        public void ObsequiarBeneficio(long CodigoKonectado, long CodigoKonectadoObsequiar, long CodigoMedioDifusion, long CodigoBeneficio)
        {
        }

        public void CompartirArticulo(long CodigoKonectado, long CodigoKonectadoCompartir, long CodigoMedioDifusion, long CodigoContenido, long CodigoMedioComparte)
        {
        }

    }
}
