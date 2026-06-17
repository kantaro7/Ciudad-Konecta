using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        /// <summary>
        /// @Autor: Osmary Figuera G.
        /// @Fecha Creacion: 
        /// @Versión: 
        /// @Descripción:
        /// </summary>
        public Modelo.Beneficio ObtenerEstatusbeneficio(Modelo.Beneficio benBeneficio)
        {
            if (benBeneficio == null) return null;

            try
            {
                Modelo.Estatus miEst = ObtenerEstatus(int.Parse(benBeneficio.Estatus.Codigo.ToString()));
                benBeneficio.Estatus = miEst;
                return benBeneficio;
            }
            catch (Exception ex)
            {
                throw new Exception("Error obteniendo estatus del beneficio", ex);
            }
        }

        public void ActualizarBeneficioKonectado(int codKonectado, Modelo.BeneficioKonectado beneficioKonectado)
        {
            AD.ActualizarBeneficioKonectado(codKonectado, beneficioKonectado);
        }

        private void ActualizarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado, Konecta.Modelo.Estatus EstatusNuevo)
        {
            //AD.AplicarBeneficioKonectado(codBeneficioKonectado);
            beneficioKonectado.Estatus = EstatusNuevo;

            if (beneficioKonectado.FechaAplicado == DateTime.MinValue) beneficioKonectado.FechaAplicado = DateTime.Now;

            AD.ActualizarBeneficioKonectado(0, beneficioKonectado);

            //AD.ActualizarEstatusBeneficioKonectado(beneficioKonectado);

        }

        public void NotificarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado)
        {

            if (beneficioKonectado.Estatus != null)
            {
                if (beneficioKonectado.Estatus.Descripcion == null)
                    ObtenerEstatusBeneficioKonectado(ref beneficioKonectado);
            }
            else
                return;


            if (beneficioKonectado.Estatus.Codigo == 6)
                ActualizarBeneficioKonectado(beneficioKonectado, new Modelo.Estatus() { Codigo = 7, Descripcion = "Beneficio Konectado - Notificado" });
            else
                throw new InvalidOperationException("El beneficio debe estar en estatus [Emitido]");

        }

        public bool UtilizarBeneficioKonectado(Modelo.BeneficioKonectado beneficioKonectado)
        {

            if (beneficioKonectado.Estatus == null)
                ObtenerEstatusBeneficioKonectado(ref beneficioKonectado);

            if (beneficioKonectado.Estatus.Codigo == 7 || beneficioKonectado.Estatus.Codigo == 6)
            {
                ActualizarBeneficioKonectado(beneficioKonectado, new Modelo.Estatus() { Codigo = 8, Descripcion = "Beneficio Konectado - Utilizado" });
            }
            else
            {
                throw new InvalidOperationException("El beneficio debe estar en estatus [Notificado] o [Emitido]");
            }
            return true;
        }

        public string UtilizarbeneficioKonectadoMovil(long codBeneficio, long codKonectado, int codMedioDifusion)
        {
            bool ret = false;
            Modelo.Konectado knTemp = ObtenerKonectado("", "", "", codKonectado);
            if (knTemp == null) throw new Exception("No existe el Konectado");
            if (knTemp.EstatusKonecta.Codigo != Konectado.CompletoActivo) throw new Exception("El Konectado no tiene permiso de Activar un Beneficio");

            List<Modelo.BeneficioKonectado> lstBenefs = ObtenerBeneficios(knTemp, 0, 0);

            var bnTemp = from benefits in lstBenefs
                         where benefits.Beneficio.Codigo == codBeneficio && benefits.Estatus.Codigo == 6
                         select benefits;

            if (bnTemp.Count() != 1) return "";

            Modelo.BeneficioKonectado bnKonTmp = (Modelo.BeneficioKonectado)bnTemp.First();

            if (bnKonTmp != null)
                if (UtilizarBeneficioKonectado(bnKonTmp))
                    return bnKonTmp.CodigoBarra;

            return "";

        }

        public bool ActualizarIntentoFallido(Modelo.BeneficioKonectado beneficioKOnectado)
        {

            if (beneficioKOnectado == null) return false;
            if (beneficioKOnectado.Beneficio == null) return false;

            try
            {
                beneficioKOnectado.IntentosRestantes--;
                if (beneficioKOnectado.IntentosRestantes == 0)
                {
                    beneficioKOnectado.Estatus = new Modelo.Estatus() { Codigo = Modelo.BeneficioKonectado.BeneficioK_Cancelado, Descripcion = "Beneficio Konectado - Cancelado" };
                }

                ActualizarBeneficioKonectado(beneficioKOnectado, beneficioKOnectado.Estatus);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar intento fallido", ex);
            }

        }

        public bool ActualizarRespuestaCorrecta(Modelo.BeneficioKonectado beneficioKonectado)
        {
            if (beneficioKonectado == null) return false;
            if (beneficioKonectado.Beneficio == null) return false;
            try
            {

                beneficioKonectado.Estatus = new Modelo.Estatus() { Codigo = Modelo.BeneficioKonectado.Emitido, Descripcion = "Beneficio Konectado - Emitido" };
                beneficioKonectado.IntentosRestantes = 0;

                ActualizarBeneficioKonectado(beneficioKonectado, beneficioKonectado.Estatus);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar Respuesta Correcta", ex);
            }
        }

        public void ObtenerEstatusBeneficioKonectado(ref Modelo.BeneficioKonectado miBeneficio)
        {

            if (miBeneficio == null) return;

            try
            {
                Modelo.Estatus miEst = ObtenerEstatus(int.Parse(miBeneficio.Estatus.Codigo.ToString()));
                miBeneficio.Estatus = miEst;
            }
            catch (Exception ex)
            {
                throw new Exception("Error obteniendo estatus del beneficio", ex);
            }

        }

        public List<Modelo.Beneficio> ObtenerListaBeneficios(long CodEstatus, long pSubDiv = 0)
        {
            List<Modelo.Beneficio> lista = new List<Modelo.Beneficio>();
            lista = AD.ObtenerBeneficio(0, CodEstatus, 0, 0, pSubDiv).ToList<Modelo.Beneficio>();
            return lista;
        }

        public List<Modelo.Beneficio> ObtenerListaxTiposBeneficios(long CodEstatus, long CodEmpresa, int CodTipoBeneficio, long pSubDiv = 0)
        {
            List<Modelo.Beneficio> lista = new List<Modelo.Beneficio>();
            lista = AD.ObtenerBeneficio(0, CodEstatus, CodEmpresa, CodTipoBeneficio, pSubDiv).ToList<Modelo.Beneficio>();
            return lista;
        }

        /// <summary>
        /// Busca los beneficios del tipo especificado que contengan las descripcion especificada.
        /// </summary>
        /// <param name="CodEstatus"></param>
        /// <param name="CodEmpresa"></param>
        /// <param name="CodTipoBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerListaxDescripcion(string pDescripcion, long CodEstatus, long CodEmpresa, int CodTipoBeneficio, long pSubDiv)
        {
            List<Modelo.Beneficio> lista = new List<Modelo.Beneficio>();
            lista = AD.BuscarBeneficio(pDescripcion, CodEstatus, CodEmpresa, CodTipoBeneficio, pSubDiv).ToList<Modelo.Beneficio>();
            return lista;
        }

        public  Modelo.Beneficio ObtenerBeneficioPorCodigo(long CodBeneficio, long pSubDiv)
        {
            List<Modelo.Beneficio> lista = new List<Modelo.Beneficio>();
            lista = AD.ObtenerBeneficio(CodBeneficio, 0, 0, 0, pSubDiv).ToList<Modelo.Beneficio>();

            //if (lista.Count > 1) throw new NotFiniteNumberException("Más de una coincidencia");

            return lista.First();
        }

        public List<String> ObtenerNombresMaestros()
        {
            List<String> lista = new List<String>();

            lista = AD.ObtenerNombresMaestros();

            return lista;
        }

        public long EliminarFilaMaestro(string pNombreTabla, string nColumna, int Codigo)
        {
            long a = new long();

            a = AD.EliminarFilaMaestro(pNombreTabla, nColumna, Codigo);

            return a;
        }

        public DataSet ObtenerDataMaestro(String NombreTabla)
        {
            DataSet data = new DataSet();

            try
            {
                data = AD.ObtenerDataMaestro(NombreTabla);

            }
            catch (Exception ex)
            {

                throw;
            }


            return data;

        }

        public List<Modelo.Beneficio> ObtenerBeneficioMesEmpresa(long CodEmpresa)
        {
            List<Modelo.Beneficio> lista = new List<Modelo.Beneficio>();
            lista = AD.ObtenerBeneficioUltimoMesEmpresa(CodEmpresa);

            return lista;
        }






        public List<Modelo.Konectado> ObtenerKonectadosBeneficio(long CodBeneficio)
        {

            if (CodBeneficio == 0) throw new InvalidCastException("Debe especificar el código del beneficio para filtrar");

            List<Modelo.Konectado> listRet = new List<Modelo.Konectado>();
            listRet = AD.ObtenerKonectadosBeneficio(CodBeneficio).ToList<Modelo.Konectado>();
            return listRet;

        }

        public List<Modelo.Konectado> ObtenerPersonasxFiltro(string Cod_Categoria, string Id_Ramo, string Id_Marca, int PeriodoTiempo)
        {
            List<Modelo.Konectado> lista = new List<Modelo.Konectado>();
            lista = AD.ObtenerPersonasxFiltro(Cod_Categoria, Id_Ramo, Id_Marca, PeriodoTiempo);
            return lista;
        }

        public Modelo.Contenido ObtenerContenidoPorCodigo(long CodContenido)
        {
            if (CodContenido == 0) throw new InvalidCastException("El código de contenido no puede ser CERO");

            List<Modelo.Contenido> ret = AD.ObtenerContenido(CodContenido).ToList<Modelo.Contenido>();

            if (ret.Count > 1) throw new NotFiniteNumberException("Más de una coincidencia");

            return ret.First();

        }

        public Modelo.Contenido ObtenerContenidoBeneficio(Modelo.Beneficio benef, int CodMedioDifusion)
        {

            Modelo.Contenido contentRet = new Modelo.Contenido();

            contentRet = AD.ObtenerContenidoBeneficio(benef.Codigo, (long)CodMedioDifusion);

            return contentRet;
        }

        /// Metodo que verifica la imagen y recibe por parametro el arreglo de bytes
        public Boolean VerificaDimensionPeso(byte[] ImagArr, int pMaxpeso, int pMaxAlto, int pMaxAncho)
        {

            MemoryStream mS = new MemoryStream(ImagArr);
            Image ImagenR = Image.FromStream(mS);//Se tranforma la imagen
            /*---------------------------------------------------*/
            int Alto = ImagenR.Height;
            int Ancho = ImagenR.Width;
            int Peso = Int32.Parse(mS.Length.ToString());//Se extrae el peso
            /*---------------------------------------------------*/
            if ((Peso > pMaxpeso) | (Alto > pMaxAlto) | (Ancho > pMaxAncho))
            {
                return false;
            }
            else
            {
                return true;
            }

        }
        public long InsertarSolicitudBeneficio(Beneficio beneficioNuevo, List<string> ListaCodigoBarra, List<Konecta.Modelo.Konectado> listKonectado)
        {
            if (beneficioNuevo.TipoBeneficio.Codigo == Modelo.TipoBeneficio.PostAsignacion)
            {
                int cantkonectados;
                for (cantkonectados = beneficioNuevo.CantidadDisponible; cantkonectados > 0; cantkonectados--)
                    beneficioNuevo.Beneficiados.Add(new Modelo.Konectado() { Codigo = 0, NumeroDocumento = "0" });
            }
            if (beneficioNuevo.IdSubdivision == 0)
                throw new Exception("Error al momento de enviar solicitud beneficio: El código de subdivisión no puede ser igual a 0");
            Modelo.SolicitudBeneficio solicitud = new SolicitudBeneficio()
            {
                TipoBeneficio = beneficioNuevo.TipoBeneficio,
                Titulo = beneficioNuevo.Titulo,
                Descipcion = beneficioNuevo.MediosDifusion.First().Descripcion,
                FechaInicio = beneficioNuevo.FechaInicio,
                FechaFin = beneficioNuevo.FechaVencimiento,
                Solicitante = beneficioNuevo.UsuarioCreador,
                Operador = beneficioNuevo.UsuarioCreador.Codigo,
                KonectsAdicionales = beneficioNuevo.KonectsAdicionales,
                IdSubdivision = beneficioNuevo.IdSubdivision,
                Empresa = beneficioNuevo.Empresa,
                CantidadInicial = beneficioNuevo.Beneficiados.Count(),
                Estatus = new Estatus()
                {
                    Codigo = Modelo.SolicitudBeneficio.Creada
                },
                lKonectado = new List<Modelo.Konectado>(),
                Categoria = beneficioNuevo.Categoria,
                Beneficiados = beneficioNuevo.Beneficiados,
                Imagen = beneficioNuevo.MediosDifusion.First().Contenido.byImagen,
                Konects = beneficioNuevo.MediosDifusion.First().Contenido.CantidadKonects,
                Medio = beneficioNuevo.MediosDifusion.First(),
                ventas = beneficioNuevo.ventas,
                FechaEvento = beneficioNuevo.FechaEvento,
                Regla = beneficioNuevo.Regla

            };
            solicitud.Codigo = AD.InsertarSolicitudBeneficio(solicitud, ListaCodigoBarra, listKonectado);

            //if (newSoli)
            //    AD.InsertarSolicitudBeneficio(solicitud);
            //else
            //    AD.ActualizarSolicitudBeneficio(solicitud);

            return solicitud.Codigo;
        }
            public long InsertarBeneficio(Modelo.Beneficio beneficioNuevo, List<string> ListaCodigoBarra, List<Konecta.Modelo.Konectado> listKonectado)
        {

            

            if (beneficioNuevo == null)
                throw new ArgumentNullException("Debe especificar el BENEFICIO");


            if (beneficioNuevo.MediosDifusion == null)
                throw new ArgumentNullException("Debe especificar los MEDIOS DE DIFUSION del beneficio");

            //-------------

            //foreach(Konecta.Modelo.MedioDifusion cont in beneficioNuevo.MediosDifusion )
            //{
            //    if(!VerificaDimensionPeso(cont.Contenido.byImagen, 256, 128,128))
            //        throw new ArgumentOutOfRangeException(string.Format("La imagen del contenido [{0}] no cumple con los parámetros", cont.Descripcion));
            //}
            // beneficioNuevo.MediosDifusion[0].Contenido.byImagen


            // Se comentó POR NUEVO TIPO DE BENEFICIO POST ASIGNACION

            //if(beneficioNuevo.Beneficiados != null)
            //{
            //    if(beneficioNuevo.Beneficiados.Count == 0)
            //        throw new ArgumentNullException("Debe especificar el BENEFICIARIOS");
            //}
            //else
            //    throw new ArgumentNullException("Debe especificar los BENEFICIARIOS");

            //beneficioNuevo.Contenido.Codigo = AD.InsertarContenido(beneficioNuevo.Contenido);

            //if (beneficioNuevo.Contenido.Codigo == 0) throw new InvalidOperationException("No se pudo agregar el contenido");



            //if (beneficioNuevo.Regla.Codigo == 0)
            //    //if (beneficioNuevo.Regla.Codigo == null || beneficioNuevo.Regla.Codigo == 0)
            //    beneficioNuevo.Regla = InsertarRegla(beneficioNuevo.Regla);
            if (beneficioNuevo.TipoBeneficio.Codigo == Modelo.TipoBeneficio.PostAsignacion)
            {
                int cantkonectados;
                for (cantkonectados = beneficioNuevo.CantidadDisponible; cantkonectados > 0; cantkonectados--)
                    beneficioNuevo.Beneficiados.Add(new Modelo.Konectado() { Codigo = 0, NumeroDocumento = "0" });
            }
            if(beneficioNuevo.IdSubdivision==0)
                throw new Exception("Error al momento de crear beneficio: El código de subdivisión no puede ser igual a 0");

            //beneficioNuevo.Codigo = AD.InsertarBeneficio(beneficioNuevo, ListaCodigoBarra, listKonectado);

            beneficioNuevo.Codigo = AD.InsertarBeneficioCompleto(beneficioNuevo, ListaCodigoBarra, listKonectado);

            //beneficioNuevo.Codigo = AD.InsertarBeneficio(beneficioNuevo);



            

            return beneficioNuevo.Codigo;

        }

        public void ActualizarBeneficio(Modelo.Beneficio Beneficio, List<string> ListaCodigoBarra, List<Konecta.Modelo.Konectado> listKonectado = null)
        {
            if (Beneficio == null)
                throw new ArgumentNullException("Debe especificar el BENEFICIO");
            try
            {

                /*Actualizar beneficio----------------------------------------------------------*/

                if (Beneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.PostAsignacion)
                {
                    int cantkonectados;
                    Beneficio.Beneficiados = new List<Modelo.Konectado>();

                    for (cantkonectados = Beneficio.CantidadBeneficiados; cantkonectados > 0; cantkonectados--)
                        Beneficio.Beneficiados.Add(new Modelo.Konectado() { Codigo = 0, NumeroDocumento = "0" });

                }
                /*------------------------------------------------------------------------------*/

                int cantidadBeneficiosAdicionales = (Beneficio.TipoBeneficio.Codigo == TipoBeneficio.PostAsignacion) ? ListaCodigoBarra.Count : 0;

                Beneficio.FechaVencimiento = Beneficio.FechaVencimiento.AddHours(23).AddMinutes(59);
                if (Beneficio.Descripcion != null && Beneficio.FechaInicio < Beneficio.FechaVencimiento)// && Beneficio.FechaInicio >= DateTime.Now)
                {
                    if (Beneficio.FechaVencimiento > DateTime.Now)
                    {
                        AD.ActualizarBeneficio(Beneficio, cantidadBeneficiosAdicionales);

                        if (Beneficio.TipoBeneficio.Codigo == 2)
                        {
                            if (listKonectado != null)
                            {
                                foreach (var Konectado in listKonectado)
                                {
                                    Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado();
                                    beneficioKonectado.Aplicado = false;
                                    beneficioKonectado.Beneficio = Beneficio;
                                    beneficioKonectado.Estatus = new Modelo.Estatus();
                                    beneficioKonectado.Estatus.Codigo = Beneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido;
                                    beneficioKonectado.Evento = new Modelo.Evento();
                                    beneficioKonectado.Evento.Tipo = new Modelo.TipoEvento();
                                    beneficioKonectado.Evento.Tipo.Codigo = Modelo.TipoEvento.PromocionMercadeo;
                                    beneficioKonectado.IntentosRestantes = Beneficio.MaximosIntentos;

                                    beneficioKonectado.CodigoBarra = string.Empty;

                                    Konectado.Beneficios = new List<Modelo.BeneficioKonectado>();
                                    Konectado.Beneficios.Add(beneficioKonectado);
                                    Konectado.Beneficios[0].Codigo = InsertarBeneficioKonectado(Beneficio.Codigo, Konectado.Codigo, string.Empty);
                                }
                            }
                            else
                            {

                                foreach (Modelo.Konectado konectado in Beneficio.Beneficiados)
                                {
                                    Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado();
                                    beneficioKonectado.Aplicado = false;
                                    beneficioKonectado.Beneficio = Beneficio;
                                    beneficioKonectado.Estatus = new Modelo.Estatus();
                                    beneficioKonectado.Estatus.Codigo = Beneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido;
                                    beneficioKonectado.Evento = new Modelo.Evento();
                                    beneficioKonectado.Evento.Tipo = new Modelo.TipoEvento();
                                    beneficioKonectado.Evento.Tipo.Codigo = Modelo.TipoEvento.PromocionMercadeo;
                                    beneficioKonectado.IntentosRestantes = Beneficio.MaximosIntentos;
                                    konectado.Beneficios = new List<Modelo.BeneficioKonectado>();
                                    konectado.Beneficios.Add(beneficioKonectado);
                                    konectado.Beneficios[0].Codigo = InsertarBeneficioKonectado(Beneficio.Codigo, konectado.Codigo);
                                }

                            }
                            /*----------------------------------*/


                        }



                        if (Beneficio.TipoBeneficio.Codigo == 7)
                        {
                            Modelo.Konectado konectadotmp = new Modelo.Konectado();
                            konectadotmp.Codigo = 0;
                            konectadotmp.NumeroDocumento = "0";
                            if (ListaCodigoBarra != null)
                            {

                                foreach (var codigoBarra in ListaCodigoBarra)
                                {
                                    Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado();
                                    beneficioKonectado.Aplicado = false;
                                    beneficioKonectado.Beneficio = Beneficio;
                                    beneficioKonectado.Estatus = new Modelo.Estatus();
                                    beneficioKonectado.Estatus.Codigo = Beneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido;
                                    beneficioKonectado.Evento = new Modelo.Evento();
                                    beneficioKonectado.Evento.Tipo = new Modelo.TipoEvento();
                                    beneficioKonectado.Evento.Tipo.Codigo = Modelo.TipoEvento.PromocionMercadeo;
                                    beneficioKonectado.IntentosRestantes = Beneficio.MaximosIntentos;
                                    beneficioKonectado.CodigoBarra = codigoBarra;

                                    konectadotmp.Beneficios = new List<Modelo.BeneficioKonectado>();
                                    konectadotmp.Beneficios.Add(beneficioKonectado);
                                    konectadotmp.Beneficios[0].Codigo = InsertarBeneficioKonectado(Beneficio.Codigo, konectadotmp.Codigo, codigoBarra);
                                }
                            }
                            else
                            {

                                foreach (Modelo.Konectado konectado in Beneficio.Beneficiados)
                                {
                                    Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado();
                                    beneficioKonectado.Aplicado = false;
                                    beneficioKonectado.Beneficio = Beneficio;
                                    beneficioKonectado.Estatus = new Modelo.Estatus();
                                    beneficioKonectado.Estatus.Codigo = Beneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido;
                                    beneficioKonectado.Evento = new Modelo.Evento();
                                    beneficioKonectado.Evento.Tipo = new Modelo.TipoEvento();
                                    beneficioKonectado.Evento.Tipo.Codigo = Modelo.TipoEvento.PromocionMercadeo;
                                    beneficioKonectado.IntentosRestantes = Beneficio.MaximosIntentos;
                                    konectado.Beneficios = new List<Modelo.BeneficioKonectado>();
                                    konectado.Beneficios.Add(beneficioKonectado);
                                    konectado.Beneficios[0].Codigo = InsertarBeneficioKonectado(Beneficio.Codigo, konectado.Codigo);
                                }

                            }
                            /*----------------------------------*/


                        }

                    }
                    else
                    {
                        throw new ArgumentNullException("No se pudo actualizar, Verifica las fechas que desea actualizar");
                    }
                }
                else
                {
                    throw new ArgumentNullException("No se pudo actualizar, Verifica los datos del beneficio que desea actualizar");
                }

                foreach (Konecta.Modelo.MedioDifusion medio in Beneficio.MediosDifusion)
                {
                    if (medio.Contenido.Codigo == 0)
                    {
                        medio.Contenido.imagen = new Modelo.Imagen();
                        medio.Contenido.imagen.Codigo = InsertarImagen2(medio.Contenido.byImagen);
                        medio.Contenido.Codigo = InsertarContenido2(medio.Contenido);
                        InsertarMedioDifusionBeneficio2(Beneficio.Codigo, medio.Codigo, medio.Contenido.Codigo);
                    }
                    else
                    {
                        if (medio.Contenido.byImagen != null && medio.Contenido.byImagen.Count() > 0)
                            medio.Contenido.imagen.Codigo = InsertarImagen2(medio.Contenido.byImagen);

                        medio.Contenido.URL = medio.Contenido.imagen.Codigo.ToString();
                        
                        AD.ActualizarContenido(medio.Contenido);
                        //if (medio.Codigo == MedioDifusion.AplicacionMovil)
                        //    AD.ActualizarBeneficioActivoKonecta(Beneficio);
                        
                    }
                }
                //}
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void InsertarMedioDifusionBeneficio2(long pCodBeneficio, long pCodMedioDifusion, long pCodContenido)
        {
            AD.InsertarMedioDifusionBeneficio(pCodBeneficio, pCodMedioDifusion, pCodContenido);
        }


        public long InsertarContenido2(Modelo.Contenido pContenido)
        {

            return AD.InsertarContenido(pContenido);


        }

        public long InsertarImagen2(byte[] pImagen)
        {

            return AD.InsertarImagen(pImagen);

        }

        public void CancelarBeneficio(long Cod_Beneficio, long Cod_Operador)
        {
            if (Cod_Beneficio == 0)
                throw new ArgumentNullException("Debe especificar el BENEFICIO");

            if (Cod_Beneficio == 0)
                throw new ArgumentNullException("Debe especificar el Operador");
            try
            {
                AD.CancelarBeneficio(Cod_Beneficio, Cod_Operador);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Modelo.SolicitudBeneficio> ObtenerSolicitudBeneficio(long CodSolicitudBeneficio, long CodEmpresa, string Titulo, long CodEstatus, long CodTipoBeneficio)
        {

            List<Modelo.SolicitudBeneficio> solBenRet = AD.ObtenerSolicitudBeneficio(CodSolicitudBeneficio, CodEmpresa, Titulo, CodEstatus, CodTipoBeneficio);

            return solBenRet;

        }


        public List<Modelo.Konectado> ObtenerKonectadosSolicitud(long CodSolicitudBeneficio)
        {

            List<Modelo.Konectado> solBenRet = AD.ObtenerPoblacionSolicitudBeneficio(CodSolicitudBeneficio);

            return solBenRet;

        }

        public void AprobarSolicitud(long CodSolicitudBeneficio)
        {
            AD.AprobarSolicitud(CodSolicitudBeneficio);
        }

        public void RechazarSolicitud(long CodSolicitudBeneficio, string Comentario)
        {
            AD.RechazarSolicitud(CodSolicitudBeneficio, Comentario);
        }

        public Modelo.SolicitudBeneficio InsertarSolicitudBeneficio(Modelo.SolicitudBeneficio sbNueva)
        {

            if (sbNueva == null)
                throw new ArgumentNullException("No se envió los datos de la solicitud beneficio");

            if (sbNueva.Titulo.Trim() == string.Empty)
                throw new ArgumentNullException("Debe establecer un Título al Beneficio");

           
            return sbNueva;

        }

        public List<Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long CodigoTipoBeneficio, long CodigoMedioDifusion, long CodigoKonectado)
        {
            List<Modelo.Beneficio> liRet = null;
            try
            {
                liRet = AD.ObtenerBeneficiosActivosKonecta(CodigoTipoBeneficio, CodigoMedioDifusion, CodigoKonectado);

                foreach (Modelo.Beneficio beneficio in liRet)
                    beneficio.MediosDifusion = AD.ObtenerMediosDifusionxBeneficio(beneficio.Codigo);
            }
            catch (Exception ee)
            {

                throw new Exception("Error " + ee.Message);
            }


            return liRet;
        }
        public List<Modelo.BeneficioMobile> OptmizarBeneficio(List<Modelo.Beneficio> pBeneficios)
        {
            if (pBeneficios == null)
                return null;
            try
            {
                List<Konecta.Modelo.BeneficioMobile> nvbeneficios = new List<Modelo.BeneficioMobile>();
                Konecta.Modelo.BeneficioMobile nvben;
                foreach (Konecta.Modelo.Beneficio ben in pBeneficios)
                {
                    if (ben.MediosDifusion == null || ben.MediosDifusion.Count == 0)
                        continue;

                    nvben = new Modelo.BeneficioMobile()
                    {
                        Titulo = ben.Titulo.ToUpper(),
                        Codigo = ben.Codigo,
                        Descripcion = ben.Descripcion.ToUpper(),
                        Categoria = ben.Categoria,
                        CompraDisponible = ben.CompraDisponible,
                        Empresa = (ben.Empresa != null) ? new Modelo.BeneficioMobile.EmpresaMobile()
                        {
                            Codigo = ben.Empresa.Codigo,
                            Nombre = ben.Empresa.Descripcion,
                            Categoria = 0
                        } : null,
                        FechaInicioUniversal = long.Parse(new TimeSpan((ben.FechaInicio - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                        FechaVencimientoUniversal = long.Parse(new TimeSpan((ben.FechaVencimiento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                        FechaEventoUniversal = long.Parse(new TimeSpan((ben.FechaEvento - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),

                        TipoBeneficio = (ben.TipoBeneficio != null) ? new Modelo.BeneficioMobile.TipoBeneficioMobile()
                        {
                            Codigo = ben.TipoBeneficio.Codigo,
                            Descripcion = ben.TipoBeneficio.Descripcion
                        } : null,
                        MediosDifusion = (ben.MediosDifusion != null) ? new Modelo.BeneficioMobile.MedioDifusionMobile()
                        {
                            Codigo = ben.MediosDifusion.First().Codigo,
                            Contenido = (ben.MediosDifusion.First().Contenido != null) ? new Modelo.BeneficioMobile.ContenidoMobile()
                            {
                                Codigo = ben.MediosDifusion.First().Contenido.Codigo,
                                Descripcion = ben.MediosDifusion.First().Contenido.Descripcion,
                                URL = (ben.MediosDifusion.First().Contenido.imagen != null)  ? ben.MediosDifusion.First().Contenido.imagen.URL : null
                            } : null
                        } : null,
                        CantidadDisponible = ben.CantidadDisponible,

                    };
                    nvbeneficios.Add(nvben);
                }

                List<Modelo.PerfilAliado> lAliados = ObtenerPerfilAliado(0);
                if (lAliados != null && lAliados.Count > 0)
                {
                    foreach (Modelo.BeneficioMobile benef in nvbeneficios)
                    {
                        if (benef.Empresa != null)
                        {
                            if (lAliados.Exists(x => x.Codigo == benef.Empresa.Codigo))
                            {
                                benef.Empresa.Categoria = lAliados.Find(y => y.Codigo == benef.Empresa.Codigo).Categoria;
                            }
                        }

                    }
                }

                return nvbeneficios;
            }
            catch (Exception ee)
            {
                throw new Exception("Error " + ee.Message);
            }
        }
        public List<Modelo.InformacionVenta> ObtenerInformacionVentaBeneficio(long pCodBeneficio)
        {
            if (pCodBeneficio == 0)
                throw new Exception("Codigo de Beneficio Incorrecto");

            List<Modelo.InformacionVenta> mList = AD.ObtenerDatosCompraBeneficio(pCodBeneficio);
            return mList;
        }

        public bool IniciarVenta(List<Modelo.InformacionVenta> pListCompra, long pCodKonectado, long pCodDetalleCompra, bool pfromCarrito)
        {
            if (pListCompra.Count <= 0 || pListCompra == null)
                throw new Exception("Debe especificar una lista de compra valida");
            if (pCodKonectado <= 0)
                throw new Exception("Debe especificar un Konectado");
            if (pCodDetalleCompra <= 0)
                throw new Exception("Codigo de detalle compra no valido");
            System.Xml.Serialization.XmlSerializer xmlWriter = new System.Xml.Serialization.XmlSerializer(pListCompra.GetType());
            System.IO.StringWriter xml = new System.IO.StringWriter();
            xmlWriter.Serialize(xml, pListCompra);
            string xmlString = xml.ToString();
            try
            {
                return AD.InicializarVentaBeneficio(pListCompra, pCodKonectado, pCodDetalleCompra, pfromCarrito);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public void FinalizarCompraBeneficio(long pCodKonectado, string pToken, string pVoucher)
        {
            if (pToken.Equals(string.Empty))
                throw new Exception("Codigo de Token Incorrecto");
            if (pVoucher.Equals(string.Empty))
                throw new Exception("Voucher Incorrecto");
            try
            {
                AD.FinalizarCompraBeneficio(pToken, pVoucher);
                EnviarCorreoResumenCompra(pCodKonectado, pToken, pVoucher);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }

        public void EnviarCorreoResumenCompra(long pCodKonectado, string pToken, string pVoucher)
        {
            long pCodDetalleCompra = AD.ObtenerDetalleCompraxToken(pToken, false);
            if (pCodDetalleCompra <= 0)
                throw new Exception("No se encontro el detalle compra para el token indicado");
            if (pCodKonectado <= 0)
                throw new Exception("Codigo Konectado Invalido");

            Modelo.Konectado mKonectado = AD.ObtenerKonectado(pCodKonectado, null, null);

            if (mKonectado == null)
                throw new Exception("No se encontro al Konectado");

            List<Modelo.BeneficioCompra> ComprasKonectado = AD.ObtenerComprasKonectado(pCodKonectado, pCodDetalleCompra, 1);

            if (ComprasKonectado == null || ComprasKonectado.Count <= 0)
                throw new Exception("No se encontraron datos de compra para enviar al correo");

            ComprasKonectado.ForEach(bencompra => 
                bencompra.InfoVenta.ForEach(x => 
                    x.Cantidad = x.ListaTickets.Count));
            string correo = mKonectado.Correo;
            string asunto = "Resumen Compra Ciudad Konecta";
            string contenidoHTML = "<body lang=ES-VE link=blue vlink='#954F72' style='tab-interval:35.4pt'>" +
                "<div class=WordSection1>" +
                "<p class=MsoNormal>Confirmacion de Compra CiudadKonecta</p>" +
                "<p class=MsoNormal>Gracias por tu compra, en este correo encontraras todos los detalles del Evento o Producto</p> </br>" +
                "<p class=MsoNormal>Compraste los siguientes items:</p> </br>" +
                "<div border=black>" +
                "<table>" +
                    ObtenerFormatoHTMLBeneficio(ComprasKonectado) +
                "</table>" +
                "</div>" +
                "<div>" +
                "</br> <p class=MsoNormal>A continuacion el voucher de tu compra: </p>" +
                    pVoucher.Replace("\n", string.Empty).Replace("\r", string.Empty).Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;","\"") +
                "</br> <p class=MsoNormal>Visita tus compras en Ciudad Konecta para mayor informacion</p>"  +
                "</body>";
            AD.EnviarCorreo(correo, asunto, contenidoHTML);

        }

        private string ObtenerFormatoHTMLBeneficio(List<Modelo.BeneficioCompra> pComprasKonectado)
        {
            string benHTML = string.Empty;
            var posixTime = DateTime.SpecifyKind(new DateTime(1970, 1, 1), DateTimeKind.Utc);
            for (int i = 0; i < pComprasKonectado.Count; i+=3)
            {
                benHTML += "<tr>";
                foreach (Modelo.BeneficioCompra beneficio in pComprasKonectado.Skip(i).Take(3))
                {
                    benHTML += 
                        "<td>" +
                        "<div>" +
                        "<table border=black width=300>" +
                        "<tr> <td rowspan = 6><img height=100% width=120px src=" + '"' +beneficio.beneficio.MediosDifusion.Contenido.URL + '"' + "</td>" +
                        "<td colspan = 3 height=70px>" + ((beneficio.beneficio.Descripcion.Length > 63) ? (beneficio.beneficio.Descripcion.Substring(0, 60) + "...") : beneficio.beneficio.Descripcion) + "</td> </tr>" +
                        "<tr> <td> Fecha: " + posixTime.AddMilliseconds(beneficio.beneficio.FechaVencimientoUniversal).ToShortDateString() + "</td> </tr>" +
                        "<tr> <td> Hora: " + posixTime.AddMilliseconds(beneficio.beneficio.FechaVencimientoUniversal).ToShortTimeString() + "</td> </tr>" +
                        "<tr> <td> Cantidad: " + beneficio.InfoVenta.First().Cantidad + "</td> </tr>" +
                        "</table>" +
                        "</div>" +
                        "</td>"; ;
                }
                benHTML += "</tr>";
            }
            return benHTML;
        }

        public long InsertarDetalleCompraBeneficio(string pTokenCompra, long pCodKonectado, int pCantidadElementos, decimal pMonto)
        {
            if (pTokenCompra.Equals(string.Empty))
                throw new Exception("Token de Compra Invalido");
            if (pCodKonectado <= 0)
                throw new Exception("CodigoKonectado Invalido");
            if (pCantidadElementos <= 0)
                throw new Exception("Ingrese una cantidad de elementos valida");
            if (pMonto <= 0)
                throw new Exception("Monto Invalido");

            long CodDetalleCompra = AD.InsertarDetalleCompra(pTokenCompra, pCodKonectado, pCantidadElementos, pMonto);
            if (CodDetalleCompra <= 0)
                throw new Exception("No se ingreso el detalle compra correctamente");

            return CodDetalleCompra;
        }


        public long GuardarTransaccionInstaPago(long pCodKonectado, InstaPagoRS PostData)
        {
            if (PostData.Equals(string.Empty))
                throw new Exception("Token de Compra Invalido");
            if (pCodKonectado <= 0)
                throw new Exception("CodigoKonectado Invalido");

            long CodTransaccion = AD.GuardarTransaccionInstaPago(pCodKonectado, PostData);
         
            //if (CodTransaccion <= 0)
            //    throw new Exception("No se ingreso la transaccion de la compra");

            return CodTransaccion;
        }

        public string  ObtenerVaucherInstaPago(string pTokenCompra)
        {
            if (string.IsNullOrEmpty(pTokenCompra))
                throw new Exception("Token de Compra Invalido");

            string Vaucher = AD.ObtenerVaucherInstaPago(pTokenCompra);

            if (Vaucher == null)
                throw new Exception("El Vaucher no existe");

            return Vaucher;
        }



        public void CancelarVentaBeneficio(long pCodKonectado, string pTokenCompra)
        {
            if (pCodKonectado <= 0)
                throw new Exception("Codigo de Konectado Invalido");
            if (pTokenCompra.Equals(string.Empty))
                throw new Exception("Token Invalido");

            AD.CancelarCompraBeneficio(pTokenCompra, pCodKonectado);
        }
        public List<Modelo.TokenCompra> ObtenerComprasPendientes()
        {
            try
            {
                return AD.ObtenerComprasPendientes();
            }
            catch (Exception ex)
            {
                throw new Exception (ex.Message);
            }
        }
        public List<Modelo.Beneficio> ObtenerBeneficiosActivosKonectaVP(long CodigoTipoBeneficio, long CodigoMedioDifusion)
        {
            List<Modelo.Beneficio> liRet = null;
            liRet = AD.ObtenerBeneficiosActivosKonecta(CodigoTipoBeneficio, CodigoMedioDifusion, 0);

            foreach (Modelo.Beneficio beneficio in liRet)
                beneficio.MediosDifusion = AD.ObtenerMediosDifusionxBeneficioVP(beneficio.Codigo);

            return liRet;
        }

        public List<Modelo.Beneficio> ObtenerBeneficiosActivosKonectado(long CodigoKonectado, long CodigoTipoBeneficio, long CodEmpresa = 0, int CodMedioDifusionConsulta = 0)
        {
            if (CodigoKonectado == 0) throw new Exception("Especifique el Konectado");

            List<Modelo.Beneficio> lista = AD.ObtenerBeneficiosActivosDelKonectado(CodigoKonectado, CodEmpresa);

            foreach (Modelo.Beneficio bn in lista)
            {
                bn.MediosDifusion = AD.ObtenerMediosDifusionxBeneficio(bn.Codigo);
                if (bn.Empresa != null)
                {
                    bn.Empresa = ObtenerEmpresa((int)bn.Empresa.Codigo);
                    bn.Empresa.Sucursales = ObtenerSucursalesEmpresa(int.Parse(bn.Empresa.Codigo.ToString()));
                }
            }

            return lista;

        }

        public List<Modelo.Beneficio> ObtenerBeneficiosFavoritosKonectado(long CodigoKonectado, long codEmpresa = 0, int codTipoBeneficio = 0)
        {
            List<Modelo.Beneficio> lsRet = null;
            lsRet = AD.ObtenerBeneficiosFavoritos(CodigoKonectado, codEmpresa);
            if (codTipoBeneficio != 0)
            {
                var lsFiltrada = (codTipoBeneficio == 7) ? lsRet.Where(x => x.TipoBeneficio.Codigo == codTipoBeneficio || x.TipoBeneficio.Codigo == 2).ToList<Modelo.Beneficio>() :
                    lsRet.Where(x => x.TipoBeneficio.Codigo == codTipoBeneficio).ToList<Modelo.Beneficio>();

                return lsFiltrada;
            }
            else
            {
                var lsFiltrada = lsRet.Where(x => x.TipoBeneficio.Codigo != 5 && x.TipoBeneficio.Codigo != 3 && x.MediosDifusion != null).ToList<Modelo.Beneficio>();
                return lsFiltrada;
            }

        }

        public List<Modelo.Sucursal> ObtenerSucursalesBeneficioKonectado(long codKonectado, long tipoBeneficio = 0, long codEmpresa = 0, int medioDofusion = 0)
        {
            List<Modelo.Beneficio> benes = ObtenerBeneficiosActivosKonectado(codKonectado, 0, 0, 0);
            List<Modelo.Sucursal> sucsReturn = null;
            foreach (Modelo.Beneficio ben in benes)
            {
                ben.Empresa.Sucursales = ObtenerSucursalesEmpresa((int)ben.Empresa.Codigo);
                if (sucsReturn == null) sucsReturn = new List<Modelo.Sucursal>();
                foreach (Modelo.Sucursal suc in ben.Empresa.Sucursales)
                {
                    if (sucsReturn.Find(s => s.Codigo.Equals(suc.Codigo)) == null)
                        sucsReturn.Add(suc);
                }

            }

            return sucsReturn;

        }

        public List<Modelo.Beneficio> ObtenerBeneficiosxSucursal(long codKonectado, int codSucursal)
        {

            List<Modelo.Beneficio> lsRet = null;
            lsRet = AD.ObtenerBeneficiosKonectadoSucursal(codKonectado, codSucursal);
            return lsRet;

        }
        public List<long> ObtenerCodigosBeneficiosActivosKonecta(long CodigoTipoBeneficio, long CodigoKonectado)
        {
            List<long> codigosBeneficios = null;
            try
            {
                codigosBeneficios = AD.ObtenerCodigosBeneficiosActivosKonecta(CodigoTipoBeneficio, CodigoKonectado);


            }
            catch (Exception ee)
            {

                throw new Exception("Error " + ee.Message);
            }


            return codigosBeneficios;
        }


        public long EliminarMedio(int CodigoMedio, int CodBeneficio)
        {
            int res = 0;
            try
            {
                res = AD.EliminarMedio(CodigoMedio, CodBeneficio);
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return res;
        }

        public long LgInsertarDatosVentaBeneficio(Modelo.InformacionVenta pVenta)
        {
            var res = 0;
            try
            {
                res = Convert.ToInt32(AD.InsertarDatosVentaBeneficio(pVenta,0));
            }
            catch (Exception ex)
            {

                throw new Exception("Error " + ex.Message);
            }
            return res;
        }

        public List<Modelo.TipoEntrada> ListarTipoEntrada()
        {
            List<Modelo.TipoEntrada> list = new List<Modelo.TipoEntrada>();
            try
            {
                list = AD.ListarTipoEntrada();
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return list;

        }
        public long InsertarTipoEntrada(Modelo.TipoEntrada pTipoEntrada)
        {
            if (pTipoEntrada == null || pTipoEntrada.Descripcion == String.Empty)
                throw new Exception("Tipo Entrada Incorrecta");
            try
            {
                long codigoTipoEntrada = AD.InsertarTipoEntrada(pTipoEntrada);
                return codigoTipoEntrada;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<ConfiguracionVentaBeneficio> ListarConfiguracionVentaPorBeneficio(int pCodBeneficio)
        {
            List<ConfiguracionVentaBeneficio> list = new List<ConfiguracionVentaBeneficio>();
            try
            {
                list = AD.ListarConfiguracionVentaPorBeneficio(pCodBeneficio);
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return list;
        }

        //public Modelo.MedioDifusion ObtenerMediosDifusionxBeneficioFirstOrDefault(long pCodBeneficio)
        //{
        //    Modelo.MedioDifusion md = new MedioDifusion();
        //    try
        //    {
        //        md = AD.ObtenerMediosDifusionxBeneficioFirstOrDefault(pCodBeneficio);
        //    }
        //    catch (Exception ex)
        //    {
                
        //        throw ex;
        //    }
        //    return md;
        //}




    }
}


