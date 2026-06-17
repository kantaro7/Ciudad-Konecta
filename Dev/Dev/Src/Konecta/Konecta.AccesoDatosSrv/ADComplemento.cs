using Microsoft.AnalysisServices.AdomdClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using System.Xml;

namespace Konecta.AccesoDatosSrv
{
    //[ServiceContract]
    //[AspNetCompatibilityRequirements(RequirementsMode=AspNetCompatibilityRequirementsMode.Allowed)]
    public partial class AccesoDatos : IAccesoDatos
    {


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza la contraseña de los operadores
        /// </summary>
        /// <param name="pUser"></param>
        /// <param name="pPasswordNew"></param>
        /// <returns></returns>
        public bool ActualizarContraseniaOperador(Modelo.Usuario pUser, string pPasswordNew)
        {
            
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            try
            {
                //Codigo Operador 
                SqlParameter cod_operador = new SqlParameter("@operador", SqlDbType.Int);
                cod_operador.Value = pUser.Codigo;
                listaParametros.Add(cod_operador);

                //Estatus del Beneficio para el konectado
                SqlParameter pwd = new SqlParameter("@clave", SqlDbType.VarChar);
                pwd.Value = pPasswordNew;
                listaParametros.Add(pwd);

                int res = ejecutarSPScalar("[Transaccion].[ActContraseniaOperador]", Conexiones.CN, listaParametros);

            }
            catch (Exception ex)
            {
                throw new Exception("Error actualizando contraseña", ex);
            }
            
            return true;

        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene todos los medios de difusión por los que se publica un beneficio
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.MedioDifusion> ObtenerMediosDifusionBeneficio(long pCodBeneficio)
        {

            List<Modelo.MedioDifusion> lRet = null;

            List<SqlParameter> parametros = new List<SqlParameter>();
            
            SqlParameter codBen = new SqlParameter("@codbeneficio", SqlDbType.BigInt);
            codBen.Value = pCodBeneficio;
            parametros.Add(codBen);

            string _sql = "select mdb.*, mmd.Des_MedioDifusion from [Transaccion].[MedioDifusionBeneficio] mdb inner join [Maestro].[MediosDifusion] mmd on mdb.Cod_MedioDifusion = mmd.Cod_MedioDifusion where	mdb.Cod_Beneficio = @codbeneficio";

            if (pCodBeneficio == 0)
                return null;

            DataSet ds = ejecutarConsultaOFuncion(_sql, parametros, "MediosDifusion", Conexiones.CN);

            if (ds.Tables["MediosDifusion"].Rows.Count > 0)
            {
                lRet = new List<Modelo.MedioDifusion>();
                foreach (DataRow drmedio in ds.Tables["MediosDifusion"].Rows)
                {

                    long valTemp = 0;
                    long.TryParse(drmedio["Cod_Contenido"].ToString(), out valTemp);

                    Modelo.Contenido contTemp = ObtenerContenido(valTemp).First();
                    if (contTemp != null)
                    {
                        lRet.Add(
                            new Modelo.MedioDifusion()
                            {
                                Codigo = long.Parse(drmedio["Cod_MedioDifusion"].ToString()),
                                Descripcion = drmedio["Des_MedioDifusion"].ToString(),
                                Contenido = contTemp
                            }
                            );
                    }
                }
            }

            return lRet;
        }


        
        //[AspNetCacheProfile("Cache120")]
        /// <summary>
        /// @Autor: Elvis González
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene el listado de konexiones que un konectado invita
        /// </summary>
        /// <param name="pKonSolicita"></param>
        /// <param name="pFiltroKonexiones"></param>
        /// <returns></returns>
        public List<Modelo.Konexiones> ObtenerKonexionesEnviadas(Modelo.Konectado pKonSolicita, Modelo.Konexiones.EstatusKonexionFiltro pFiltroKonexiones)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            List<Modelo.Konexiones> listRet = null;
            try
            {

                string consulta = "SELECT * FROM [Transaccion].[fnObtenerMisKonexiones] (@codKonectadoEnvia)";

                //Codigo KOnectado envía 
                SqlParameter codKonectadoEnvia = new SqlParameter("@codKonectadoEnvia", SqlDbType.Int);
                codKonectadoEnvia.Value = pKonSolicita.Codigo;
                listaParametros.Add(codKonectadoEnvia);

                DataSet dsRet = ejecutarConsultaOFuncion(consulta, listaParametros, "MisKonexiones", Conexiones.CN);

                listRet = new List<Modelo.Konexiones>();
                foreach (DataRow dr in dsRet.Tables[0].Rows)
                {

                    listRet.Add(new Modelo.Konexiones()
                    {
                        Codigo = long.Parse(dr["Cod_Konexion"].ToString())
                        ,
                        Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_Estatus"].ToString()), Descripcion = dr["Des_Estatus"].ToString() }
                        ,
                        TipoKonexion = new Modelo.TipoKonexion() { Codigo = long.Parse(dr["Cod_Tipokonexion"].ToString()), Descripcion = dr["Des_TipoKonexion"].ToString(), GrupoFamiliar = bool.Parse(dr["Ind_GrupoFamiliar"].ToString()) }
                        ,
                        FechaRelacion = DateTime.Parse(dr["FechaEstatus"].ToString())
                        ,
                        Enviada = pKonSolicita.Codigo == int.Parse(dr["Cod_Konectado"].ToString()) ? true : false
                        ,
                        KonectadoRelacion = new Modelo.Konectado()
                        {
                            Codigo = pKonSolicita.Codigo == int.Parse(dr["Cod_Konectado"].ToString()) ? int.Parse(dr["Cod_KonectadoKonexion"].ToString()) : int.Parse(dr["Cod_Konectado"].ToString()),
                            NombreUsuario = pKonSolicita.Codigo == int.Parse(dr["Cod_Konectado"].ToString()) ? dr["NombresR"].ToString() : dr["NombresE"].ToString(),
                            Apellidos = pKonSolicita.Codigo == int.Parse(dr["Cod_Konectado"].ToString()) ? dr["ApellidosR"].ToString() : dr["ApellidosE"].ToString()
                        }
                    });
                }

                

            }
            catch (Exception ex)
            {
                throw new Exception("Error obteniendo lista de konexiones", ex);
            }

            return listRet;
        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Inserta una nueva konexión a un konectado
        /// </summary>
        /// <param name="pKonectadoEnvia"></param>
        /// <param name="pKonexionNueva"></param>
        /// <returns></returns>
        public Modelo.Konexiones InsertarKonexion(Modelo.Konectado pKonectadoEnvia, Modelo.Konexiones pKonexionNueva)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Konectado que envia solicitud
            SqlParameter codKonectadoEnvia = new SqlParameter("@Cod_konectadoEnvia", SqlDbType.BigInt);
            codKonectadoEnvia.Value = pKonectadoEnvia.Codigo;
            listaParametros.Add(codKonectadoEnvia);

            //Konectado que recibe solicitud
            SqlParameter codKonectadoRecibe = new SqlParameter("@Cod_KonectadoRecibe", SqlDbType.BigInt);
            codKonectadoRecibe.Value = pKonexionNueva.KonectadoRelacion.Codigo;
            listaParametros.Add(codKonectadoRecibe);

            //Tipo de konexion
            SqlParameter codTipoKonexion = new SqlParameter("@Cod_TipoKonexion", SqlDbType.TinyInt);
            codTipoKonexion.Value = pKonexionNueva.TipoKonexion.Codigo;
            listaParametros.Add(codTipoKonexion);

            //Estatus de konexion
            SqlParameter codEstatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            codEstatus.Value = pKonexionNueva.Estatus.Codigo;
            listaParametros.Add(codEstatus);

            //Ejecutar
            pKonexionNueva.Codigo = (long)ejecutarSPScalar("[Transaccion].[spInsKonexion]", Conexiones.CN, listaParametros);

            return pKonexionNueva;

        }


        /// <summary>
        /// @Autor: elvis González
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza el estatus de una konexión de un konectado
        /// </summary>
        /// <param name="pKonexionEditar"></param>
        /// <param name="pEstatusNuevo"></param>
        /// <returns></returns>
        public bool ActualizarEstatusKonexion(Modelo.Konexiones pKonexionEditar, Modelo.Konexiones.EstatusKonexionFiltro pEstatusNuevo)
        {

            try
            {
                List<SqlParameter> listaParametros = new List<SqlParameter>();

                //@Konexion que envia solicitud
                SqlParameter codKonexion = new SqlParameter("@CodKonexion", SqlDbType.BigInt);
                codKonexion.Value = pKonexionEditar.Codigo;
                listaParametros.Add(codKonexion);

                //@Tipo de konexion 
                SqlParameter tipoKonexion = new SqlParameter("@CodTipoKonexion", SqlDbType.TinyInt);
                tipoKonexion.Value = pKonexionEditar.TipoKonexion.Codigo;
                listaParametros.Add(tipoKonexion);

                //@Estatus de la konexion
                SqlParameter estatusKonexion = new SqlParameter("@CodEstatus", SqlDbType.Int);
                estatusKonexion.Value = (int)pEstatusNuevo;
                listaParametros.Add(estatusKonexion);


                ejecutarSPScalar("[Transaccion].[spActKonexion]", Conexiones.CN, listaParametros);

                return true;
            }
            catch
            {
                throw;
            }

        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los beneficios activos en konecta para un konectado
        /// </summary>
        /// <param name="pCodTipoBeneficio"></param>
        /// <param name="pCodMedioDifusion"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficiosActivosKonecta(long pCodTipoBeneficio, long pCodMedioDifusion, long pCodKonectado)
        {

            Modelo.Beneficio ben = new Modelo.Beneficio();
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter tipoBen = new SqlParameter("@TipoBeneficio", SqlDbType.BigInt);
            tipoBen.Value = pCodTipoBeneficio;
            parametros.Add(tipoBen);

            SqlParameter medio = new SqlParameter("@MedioDifusion", SqlDbType.Int);
            medio.Value = pCodMedioDifusion;
            parametros.Add(medio);


            string consulta = "select * from [Transaccion].[fnObtBeneficiosActivosKonecta](@TipoBeneficio, @MedioDifusion)";

            if (pCodKonectado != 0)
            {
                SqlParameter cod_konectado = new SqlParameter("@Cod_Konectado", SqlDbType.Int);
                cod_konectado.Value = pCodKonectado;
                parametros.Add(cod_konectado);
                consulta = "SELECT * FROM [Transaccion].[fnObtBeneficiosActivosKonectaFiltroKonectado](@TipoBeneficio, @MedioDifusion, @Cod_Konectado) ";
                consulta += "where Cod_Beneficio not in (";
                consulta += "select mdb.Cod_Beneficio from Transaccion.EventosKonectados ek inner join Transaccion.MedioDifusionBeneficio mdb on ";
                consulta += "(ek.Cod_Contenido = mdb.Cod_Contenido and ek.Cod_MedioDifusion = mdb.Cod_MedioDifusion) ";
                consulta += "where ek.Cod_Konectado = @Cod_Konectado and ek.Cod_TipoEvento = 5 )";
            }

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosActivos", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosActivos"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>()
                    ,Titulo = dr["Des_Beneficio"].ToString()
                    ,TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString())  }
                    ,CantidadBeneficiados = int.Parse(dr["CantidadBeneficiados"].ToString())
                    ,CantidadDisponible = int.Parse(dr["CantDisponible"].ToString())
                    ,Codigo = long.Parse(dr["Cod_Beneficio"].ToString())
                    ,Descripcion = dr["Des_Contenido"].ToString()
                    ,Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()), Descripcion = dr["Des_Empresa"].ToString() }
                    ,Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_estatus"].ToString()) }
                    ,FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString())
                    ,FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString())
                    ,FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime())
                    ,MediosDifusion = new List<Modelo.MedioDifusion>(){new Modelo.MedioDifusion() { Codigo=5, Contenido = ObtenerContenido(1)[0], Descripcion="hola"}}
                    ,Categoria = (dr["Cod_Categoria"].ToString() != string.Empty) ? int.Parse(dr["Cod_Categoria"].ToString()) : 0
                    ,CompraDisponible = bool.Parse(dr["CompraDisponible"].ToString())
                };

                listaRet.Add(ben);

            }

            return listaRet;

        }
        /// <summary>
        /// @Autor: Marisla Vásquez
        /// @Fecha Creacion: 13/07/2015
        /// @Descripción: Obtiene los beneficios Activos Nuevos de un Konectado.
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los beneficios favoritos de un konectado en una empresa
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficiosFavoritos(long pCodKonectado, long pCodEmpresa)
        {
            Modelo.Beneficio ben = new Modelo.Beneficio();
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            konectado.Value = pCodKonectado;
            parametros.Add(konectado);

            SqlParameter empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            empresa.Value = pCodEmpresa;
            parametros.Add(empresa);


            string consulta = "select * from [Transaccion].[fnObtBeneficiosFavoritosKonectado](@Cod_Konectado, @Cod_Empresa)";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosFavoritos", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosFavoritos"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>(),
                    Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                    TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = long.Parse(dr["Cod_TipoBeneficio"].ToString()), Descripcion = dr["Des_TipoBeneficio"].ToString() },
                    Titulo = dr["Des_Beneficio"].ToString(),
                    CantidadBeneficiados = 0,
                    CantidadDisponible = 0,
                    Descripcion = dr["Des_Contenido"].ToString(),
                    Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()), Descripcion = dr["Des_Empresa"].ToString() },
                    Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_estatus"].ToString()) },
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString()),
                    FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString()),
                    FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime()),
                    MaximosIntentos = int.Parse(dr["MaximosIntentos"].ToString()),
                    KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString()),
                    MediosDifusion = ObtenerMediosDifusionBeneficio(long.Parse(dr["Cod_Beneficio"].ToString())),
                    CompraDisponible = bool.Parse(dr["CompraDisponible"].ToString())
                };

                listaRet.Add(ben);

            }

            return listaRet;
        }

        /// <summary>
        /// Obtiene un objeto del tip Beneficio a partir del codigo de un contenido
        /// </summary>
        /// <param name="pContent">Objteto contenido desde el cual se buscará</param>
        /// <returns>Objeto Modelo.Beneficio</returns>
        public Modelo.Beneficio ObtenerBeneficioDesdeContenido(Modelo.Contenido pContent)
        {
            Modelo.Beneficio bnRet = null;

            string sql = "select bn.cod_beneficio from [Transaccion].[Beneficios] b inner join [Transaccion].[MedioDifusionBeneficio] mdf on b.Cod_Beneficio = mdf.Cod_Beneficio ";
            sql += " inner join [Transaccion].[Beneficios] bn on bn.Cod_Beneficio = mdf.Cod_Beneficio where mdf.Cod_Contenido = @codContenido";

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter codContenido = new SqlParameter("@codKontenido", SqlDbType.BigInt);
            codContenido.Value = pContent.Codigo;
            parametros.Add(codContenido);

            DataSet dsRet = ejecutarConsultaOFuncion(sql, parametros, "beneficio", Conexiones.CN);

            long codBene = long.Parse(dsRet.Tables["beneficio"].Rows[0]["Cod_Beneficio"].ToString());

            List<Modelo.Beneficio> lista = ObtenerBeneficio(codBene, 0, 0, 0);

            if (lista.Count == 0) return null;

            bnRet = lista.First();

            return bnRet;
        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Insertar un beneficio como favorito a un konectado
        /// </summary>
        /// <param name="pBenef"></param>
        /// <param name="pKon"></param>
        /// <param name="pMedioDifusion"></param>
        /// <returns></returns>
        public bool InsertarBeneficioFavorito(Modelo.Beneficio pBenef, Modelo.Konectado pKon, Modelo.MedioDifusion pMedioDifusion)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            if (pBenef.MediosDifusion == null) pBenef.MediosDifusion = ObtenerMediosDifusionBeneficio(pBenef.Codigo);

            //Beneficio
            SqlParameter codBene = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            codBene.Value = pBenef.Codigo;
            listaParametros.Add(codBene);

            SqlParameter codKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            codKonectado.Value = pKon.Codigo;
            listaParametros.Add(codKonectado);

            var selectedContent = from conts in pBenef.MediosDifusion
                                  where conts.Codigo == pMedioDifusion.Codigo
                                  select conts;

            Modelo.Contenido conte = null;

            if (selectedContent.Count() == 1)
                conte = (Modelo.Contenido)selectedContent.First().Contenido;

            SqlParameter content = new SqlParameter("@Des_Contenido", SqlDbType.VarChar);
            content.Value = (object)conte.Descripcion ?? DBNull.Value;
            listaParametros.Add(content);

            SqlParameter url = new SqlParameter("@URL", SqlDbType.VarChar);
            //Cambio Osmary por actualización en el modelo
            url.Value = conte.imagen == null ? 0 : conte.imagen.Codigo;//(object)conte.URL ?? DBNull.Value;
            listaParametros.Add(url);

            int res = ejecutarSPScalar("[Resumen].[spInsBeneficioFavoritoKonectado]", Conexiones.CN, listaParametros);

            return res > 0;

        }

        /// <summary>
        /// Elimina un beneficio de la lista de favoritos del konectado
        /// </summary>
        /// <param name="pBenef"></param>
        /// <param name="pKon"></param>
        /// <returns></returns>
        public bool EliminarBeneficioFavorito(long pBenef, long pKon, bool pSumarDisponibilidad)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            List<Modelo.Beneficio> myFavs = ObtenerBeneficiosFavoritosKonectado(pKon, 0);

            if (myFavs.Count == 0) return false;

            var benDelete = from bens in myFavs
                            where bens.Codigo == pBenef
                            select bens;

            //Modelo.Beneficio benTmp = null;
            if (benDelete.Count() == 0) return false;

            //Beneficio
            SqlParameter codBene = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            codBene.Value = pBenef;
            listaParametros.Add(codBene);

            //Konectado
            SqlParameter codKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            codKonectado.Value = pKon;
            listaParametros.Add(codKonectado);

            //SumarDisponibilidad
            SqlParameter sumarDisponibilidad = new SqlParameter("@sumarDisponibilidad", SqlDbType.Bit);
            sumarDisponibilidad.Value = pSumarDisponibilidad;
            listaParametros.Add(sumarDisponibilidad);
            

            int res = ejecutarSPScalar("[Resumen].[spEliBeneficioFavoritoKonectado]", Conexiones.CN, listaParametros);

            return res > 0;
        }

        #region Solicitud de Consultoria



        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Insertar una solicitud de consultoria
        /// </summary>
        /// <param name="pSolicitud"></param>
        /// <returns></returns>
        public long InsertarSolicitudConsultoria(Modelo.SolicitudConsultoria pSolicitud)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_EmpresaSolicita
            SqlParameter cod_EmpresaSolicita = new SqlParameter("@Cod_EmpresaSolicita", SqlDbType.BigInt);
            cod_EmpresaSolicita.Value = pSolicitud.Empresa.Codigo;
            listaParametros.Add(cod_EmpresaSolicita);

            //@Cod_OperadorSolicita
            SqlParameter cod_OperadorSolicita = new SqlParameter("@Cod_OperadorSolicita", SqlDbType.BigInt);
            cod_OperadorSolicita.Value = pSolicitud.Solicitante.Codigo;
            listaParametros.Add(cod_OperadorSolicita);

            //@Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pSolicitud.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //@Descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar, 1000);
            descripcion.Value = pSolicitud.Descripcion;
            listaParametros.Add(descripcion);


            //Ejecutar
            pSolicitud.Codigo = (long)ejecutarSPScalar("[Transaccion].[spInsSolicitudConsultoria]", Conexiones.CN, listaParametros);

            return pSolicitud.Codigo;

        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza una solicitud de consultoria
        /// </summary>
        /// <param name="pSolicitud"></param>
        public void ActualizarSolicitudConsultoria(Modelo.SolicitudConsultoria pSolicitud)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_EmpresaSolicita
            SqlParameter cod_EmpresaSolicita = new SqlParameter("@Cod_SolicitudConsultoria", SqlDbType.BigInt);
            cod_EmpresaSolicita.Value = pSolicitud.Empresa.Codigo;
            listaParametros.Add(cod_EmpresaSolicita);

            //@Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pSolicitud.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //@Descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar, 1000);
            descripcion.Value = pSolicitud.Descripcion;
            listaParametros.Add(descripcion);

            //@Descripcion
            SqlParameter fechaProcesamiento = new SqlParameter("@FechaProcesamiento", SqlDbType.DateTime);
            fechaProcesamiento.Value = pSolicitud.FechaProcesamiento;
            listaParametros.Add(fechaProcesamiento);


            //Ejecutar
            pSolicitud.Codigo = (long)ejecutarSPScalar("[Transaccion].[spActSolicitudConsultoria]", Conexiones.CN, listaParametros);

        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una solicitud de consultoria
        /// </summary>
        /// <param name="pCodSolicitudConsultoria"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEstatus"></param>
        /// <returns></returns>
        public List<Modelo.SolicitudConsultoria> ObtenerSolicitudConsultoria(long pCodSolicitudConsultoria, long pCodEmpresa, long pCodOperador, long pCodEstatus)
        {
            
            string consulta = " SELECT [Cod_SolicitudConsultoria] "
                              + " ,[Cod_EmpresaSolicita] "
                              + " ,[Cod_OperadorSolicita] "
                              + " ,[Cod_Estatus] "
                              + " ,[Descripcion] "
                              + " ,[FechaSolicitud] "
                              + " ,[FechaProcesamiento] "
                              + " FROM [Transaccion].[SolicitudesConsultorias]"
                              + " WHERE 0=0 ";


            List<SqlParameter> parametros = new List<SqlParameter>();
            if (pCodSolicitudConsultoria != 0)
            {
                consulta += " AND [Cod_SolicitudConsultoria] = @Cod_SolicitudConsultoria";
                SqlParameter cod_SolicitudConsultoria = new SqlParameter("@Cod_SolicitudConsultoria", SqlDbType.BigInt);
                cod_SolicitudConsultoria.Value = pCodSolicitudConsultoria;
                parametros.Add(cod_SolicitudConsultoria);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND [Cod_EmpresaSolicita] = @Cod_EmpresaSolicita";
                SqlParameter cod_EmpresaSolicita = new SqlParameter("@Cod_EmpresaSolicita", SqlDbType.Int);
                cod_EmpresaSolicita.Value = pCodEmpresa;
                parametros.Add(cod_EmpresaSolicita);
            }

            if (pCodOperador != 0)
            {
                consulta += " AND [Cod_OperadorSolicita] = @Cod_OperadorSolicita";
                SqlParameter cod_OperadorSolicita = new SqlParameter("@Cod_OperadorSolicita", SqlDbType.BigInt);
                cod_OperadorSolicita.Value = pCodOperador;
                parametros.Add(cod_OperadorSolicita);
            }

            if (pCodEstatus != 0)
            {
                consulta += " AND [Cod_Estatus] = @Cod_Estatus";
                SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.BigInt);
                cod_Estatus.Value = pCodEstatus;
                parametros.Add(cod_Estatus);
            }

            List<Modelo.SolicitudConsultoria> listaRet = new List<Modelo.SolicitudConsultoria>();
            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "Solicitudes", Conexiones.CN);

            foreach (DataRow dr in dsRet.Tables["Solicitudes"].Rows)
            {
                Modelo.SolicitudConsultoria solictud = new Modelo.SolicitudConsultoria()
                {
                    Codigo = long.Parse(dr["Cod_SolicitudConsultoria"].ToString()),
                    Descripcion = dr["Descripcion"].ToString(),
                    Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_EmpresaSolicita"].ToString()) },
                    Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_Estatus"].ToString()) },
                    FechaProcesamiento = DateTime.Parse(dr["FechaSolicitud"].ToString()),
                    FechaSolicitud = DateTime.Parse(dr["FechaProcesamiento"].ToString()),
                    Solicitante = new Modelo.Usuario() { Codigo = long.Parse(dr["Cod_OperadorSolicita"].ToString()) }
                };

                listaRet.Add(solictud);

            }

            return listaRet;
        }



        #endregion Solicitud de Consultoria

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene las sucursales de una empresa
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.Sucursal> ObtenerSucursalesEmpresa(int pCodEmpresa)
        {
            Modelo.Sucursal suc = null;
            List<Modelo.Sucursal> listaRet = new List<Modelo.Sucursal>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter empresa = new SqlParameter("@Empresa", SqlDbType.BigInt);
            empresa.Value = pCodEmpresa;
            parametros.Add(empresa);

            string consulta = "select * from [Maestro].[fnObtenerSucursalesEmpresa](@Empresa)";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "sucursales", Conexiones.CN);

            foreach (DataRow dr in dsRet.Tables["sucursales"].Rows)
            {

                decimal tmpLon = 0;
                decimal tmpLat = 0;

                decimal.TryParse(dr["CoordX"].ToString(), out tmpLon);
                decimal.TryParse(dr["CoordY"].ToString(), out tmpLat);

                suc = new Modelo.Sucursal()
                {
                    Ciudad = new Modelo.Ciudad() { Codigo = long.Parse(dr["Cod_Ciudad"].ToString()) },
                    CodFormato = int.Parse(dr["Cod_FormatoTienda"].ToString()),
                    Codigo = int.Parse(dr["Cod_Sucursal"].ToString()),
                    Descripcion = dr["Des_Sucursal"].ToString(),
                    EsActiva = dr["Ind_Activa"].ToString() == "0" ? false : true,
                    Latitud = tmpLat,
                    Longitud = tmpLon
                };

                listaRet.Add(suc);
            }
            listaRet = VerificarSucPerfilAliado2(pCodEmpresa, listaRet);
            return listaRet;
        }

        //Verifico cual es la sucursal con los datos de perfil aliado
        public List<Modelo.Sucursal> VerificarSucPerfilAliado2(int pCodEmpresa, List<Modelo.Sucursal> ListSucursal)
        {
            //string CadenaSQL = "SELECT * FROM Maestro.Sucursales s ";
            //CadenaSQL += "INNER JOIN Maestro.PerfilEmpresa p ON s.Cod_Empresa = s.Cod_Empresa WHERE s.Cod_Empresa =" + pCodEmpresa + " And p.Cod_Empresa=" + pCodEmpresa;
            string CadenaSQL = "SELECT * FROM Maestro.PerfilEmpresa p WHERE p.Cod_Empresa =" + pCodEmpresa;
            List<SqlParameter> parametros = new List<SqlParameter>();
            DataSet dsPerfilAliado = ejecutarConsultaOFuncion(CadenaSQL,
                                                         parametros, "Sucursal", Conexiones.CN);

            if (dsPerfilAliado.Tables[0].Rows.Count > 0)
                foreach (var item in ListSucursal)
                {
                    foreach (DataRow dr in dsPerfilAliado.Tables["Sucursal"].Rows)
                    {
                        if (item.Codigo == int.Parse(dr["cod_sucursal"].ToString()))
                        {
                            item.EnPerfilAliado = true;
                            break;
                        }
                    }

                }
            return ListSucursal;
        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los beneficios de un konectado en una sucursal
        /// </summary>
        /// <param name="pKnKonectado"></param>
        /// <param name="pSucConsulta"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficiosKonectadoSucursal(long pKnKonectado, int pSucConsulta)
        {
            Modelo.Beneficio ben = new Modelo.Beneficio();
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            konectado.Value = pKnKonectado;
            parametros.Add(konectado);

            SqlParameter sucursal = new SqlParameter("@Cod_Sucursal", SqlDbType.Int);
            sucursal.Value = pSucConsulta;
            parametros.Add(sucursal);


            string consulta = "select * from [Transaccion].[fnObtDatosBeneficiosActivosKonectadoSucursal](@Cod_Konectado, @Cod_Sucursal)";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosKonectadoSucursal", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosKonectadoSucursal"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>(),
                    Titulo = dr["Des_Beneficio"].ToString(),
                    CantidadBeneficiados = 0,
                    CantidadDisponible = int.Parse(dr["CantidadDisponible"].ToString()),
                    Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                    Descripcion = dr["Des_Beneficio"].ToString(),
                    Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()), Descripcion = dr["Des_Empresa"].ToString() },
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString()),
                    FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime())
                };

                listaRet.Add(ben);

            }

            return listaRet;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 28-01-2016
        /// @Descripción: Obtiene los beneficios ofrecidos por un aliado o empresa
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficiosAliado(long pCodAliado, long pCodTipoBeneficio, int pMedioDifusion, long pCodKonectado)
        {
            Modelo.Beneficio ben = new Modelo.Beneficio();
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter aliado = new SqlParameter("@AliadoID", SqlDbType.BigInt);
            aliado.Value = pCodAliado;
            parametros.Add(aliado);

            SqlParameter tipoBen = new SqlParameter("@TipoBeneficio", SqlDbType.BigInt);
            tipoBen.Value = pCodTipoBeneficio;
            parametros.Add(tipoBen);

            SqlParameter medio = new SqlParameter("@MedioDifusion", SqlDbType.Int);
            medio.Value = pMedioDifusion;
            parametros.Add(medio);

            SqlParameter cod_konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_konectado.Value = pCodKonectado;
            parametros.Add(cod_konectado);


            string consulta = "SELECT [Cod_Beneficio], [Cod_TipoBeneficio], [Des_Beneficio], [Cod_Empresa], [Des_Empresa], [Des_Contenido], [URL], [CantidadKonects], [CantDisponible], [FechaInicio], [FechaVencimiento], [FechaEvento], [Cod_Estatus], [CantidadBeneficiados], [Cod_Categoria] "
                                + " FROM [Transaccion].[fnObtBeneficiosActivosKonecta](@AliadoID, @TipoBeneficio, @MedioDifusion, @Cod_Konectado)";

            //if (pCodKonectado != 0)
            //{

            //    consulta = "SELECT * FROM [Transaccion].[fnObtBeneficiosActivosKonectaFiltroKonectado](@TipoBeneficio, @MedioDifusion, @Cod_Konectado) ";
            //    consulta += "where Cod_Beneficio not in (";
            //    consulta += "select mdb.Cod_Beneficio from Transaccion.EventosKonectados ek inner join Transaccion.MedioDifusionBeneficio mdb on ";
            //    consulta += "(ek.Cod_Contenido = mdb.Cod_Contenido and ek.Cod_MedioDifusion = mdb.Cod_MedioDifusion) ";
            //    consulta += "where ek.Cod_Konectado = @Cod_Konectado and ek.Cod_TipoEvento = 5 )";
            //}
            
            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosAliado", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosAliado"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>(),
                    Titulo = dr["Des_Beneficio"].ToString(),
                    TipoBeneficio = new Modelo.TipoBeneficio()
                    { 
                        Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString()) 
                    },
                    CantidadBeneficiados = int.Parse(dr["CantidadBeneficiados"].ToString()),
                    CantidadDisponible = int.Parse(dr["CantDisponible"].ToString()),
                    Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                    Descripcion = dr["Des_Contenido"].ToString(),
                    Empresa = new Modelo.Empresa() 
                    {
                        Codigo = long.Parse(dr["Cod_Empresa"].ToString()), 
                        Descripcion = dr["Des_Empresa"].ToString() 
                    },
                    Estatus = new Modelo.Estatus()
                    { 
                        Codigo = long.Parse(dr["Cod_estatus"].ToString()) 
                    },
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString()),
                    FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime()),
                    MediosDifusion = new List<Modelo.MedioDifusion>() { 
                        new Modelo.MedioDifusion() 
                        { 
                            Codigo = 5, 
                            Contenido = ObtenerContenido(long.Parse(dr["Cod_Beneficio"].ToString())).First(),
                            Descripcion = string.Empty 
                        } 
                    },
                    Categoria = (dr["Cod_Categoria"].ToString() != string.Empty) ? int.Parse(dr["Cod_Categoria"].ToString()) : 0,
                    CompraDisponible = bool.Parse(dr["CompraDisponible"].ToString())
                };

                listaRet.Add(ben);

            }

            return listaRet;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 11-06-2016
        /// @Descripción: Obtiene la imagen de publicidad de los Aliados
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.PublicidadAliado> ObtenerPublicidadAliado(long pCodEmpresa)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter aliado = new SqlParameter("@codEmpresa", SqlDbType.BigInt);
            aliado.Value = pCodEmpresa;
            parametros.Add(aliado);


            string consulta = "SELECT [CodEmpresa], [CodPerfil], [DesPerfil], [url] FROM [Transaccion].[fnObtPublicidadAliados](@codEmpresa)";

            Modelo.PublicidadAliado mpublicidad;
            List<Modelo.PublicidadAliado> mlist = new List<Modelo.PublicidadAliado>();

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "publicidadesAliado", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["publicidadesAliado"].Rows)
            {
                mpublicidad = new Modelo.PublicidadAliado()
                {
                    CodEmpresa = long.Parse(dr["CodEmpresa"].ToString()),
                    CodPerfil = long.Parse(dr["CodPerfil"].ToString()),
                    DesEmpresa = dr["DesPerfil"].ToString(),
                    URLImagen = ImagenURL + dr["url"].ToString()
                };

                mlist.Add(mpublicidad);

            }
            return mlist;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 11-06-2016
        /// @Descripción: cambia el estatus de la publicidad de los Aliados para determinar si seran visualizados desde CiudadKonecta
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pMostrarPublicidad"></param>
        /// <returns></returns>
        public void ActualizarEstatusPublicidadAliado(long pCodEmpresa, bool pMostrarPublicidad)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter aliado = new SqlParameter("@CodEmpresa", SqlDbType.BigInt);
            aliado.Value = pCodEmpresa;
            parametros.Add(aliado);

            SqlParameter mostrar = new SqlParameter("@Estatus", SqlDbType.Int);
            mostrar.Value = (pMostrarPublicidad) ? 1 : 0;
            parametros.Add(mostrar);

            ejecutarSPScalar("[Transaccion].[spActEstatusPublicidadAliado]", Conexiones.CN, parametros);
        }

        public bool InicializarVentaBeneficio(List<Modelo.InformacionVenta> pListCompra, long pCodKonectado, long pCodDetalleCompra, bool pFromCarrito)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            List<Modelo.InformacionVenta> AuxBeneficiosProcesados = new List<Modelo.InformacionVenta>();
            try 
            {
                foreach (Modelo.InformacionVenta inf in pListCompra)
                {
                    List<Modelo.InformacionVenta> ventaDisponible = ObtenerDatosCompraBeneficio(inf.CodBeneficio);
                    if (ventaDisponible.Exists(x => x.CodigoEntrada == inf.CodigoEntrada))
                    {
                        if (ventaDisponible.Find(x => x.CodigoEntrada == inf.CodigoEntrada).Cantidad < inf.Cantidad)
                        {
                            throw new Exception("No hay entradas disponibles para el beneficio: " + inf.CodBeneficio.ToString());
                        }
                        AuxBeneficiosProcesados.Add(new Modelo.InformacionVenta() { Cantidad = inf.Cantidad, CodBeneficio = inf.CodBeneficio, CodigoEntrada = inf.CodigoEntrada });
                        if (pFromCarrito) PrepararItemCarrito(pCodKonectado, inf.CodBeneficio);

                        for (int i = 0; i < inf.Cantidad; i++)
                        {
                            parametros.Clear();
                            SqlParameter Cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
                            Cod_Beneficio.Value = inf.CodBeneficio;
                            parametros.Add(Cod_Beneficio);

                            SqlParameter Cod_TipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.Int);
                            Cod_TipoEntrada.Value = inf.CodigoEntrada;
                            parametros.Add(Cod_TipoEntrada);


                            DataSet ds = ejecutarConsultaOFuncion("Select * from [Transaccion].[fnObtSiguienteTicketCompraBeneficio](@Cod_Beneficio, @Cod_TipoEntrada)", parametros, "TicketBeneficio", Conexiones.CN);
                            long CodTicket = long.Parse(ds.Tables["TicketBeneficio"].Rows[0]["Cod_TicketVenta"].ToString()); ;
                           /* foreach (DataRow dr in ds.Tables["TicketBeneficio"].Rows)
                            {
                                CodTicket = long.Parse(dr["Cod_TicketVenta"].ToString());
                            }*/
                            AsignarTicketBeneficioKonectado(CodTicket, pCodKonectado, inf.CodBeneficio, inf.CodigoEntrada, pCodDetalleCompra);
                        }
                    }
                    else
                    {
                        AbortarReservaCompraBeneficio(AuxBeneficiosProcesados, pCodDetalleCompra,pCodKonectado);
                        throw new Exception("No hay datos de venta para ese beneficio");
                    }
                }
                
                return true;
            }
            catch (Exception ex)
            {
                AbortarReservaCompraBeneficio(AuxBeneficiosProcesados, pCodDetalleCompra, pCodKonectado);
                throw new Exception(ex.Message);
            }
            

        }
        public void PrepararItemCarrito(long pCodKonectado, long pCodBeneficio)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter Cod_Beneficio = new SqlParameter("@CodKonectado", SqlDbType.BigInt);
            Cod_Beneficio.Value = pCodKonectado;
            parametros.Add(Cod_Beneficio);

            SqlParameter Cod_TipoEntrada = new SqlParameter("@CodBeneficio", SqlDbType.Int);
            Cod_TipoEntrada.Value = pCodBeneficio;
            parametros.Add(Cod_TipoEntrada);

            ejecutarSPScalar("[Transaccion].[spPrepararItemCarrito]", Conexiones.CN, parametros);
        }
        public void AsignarTicketBeneficioKonectado(long CodTicketVenta, long CodKonectado, long CodBeneficio, long CodTipoEntrada, long pCodDetalleCompra)
        {
            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter Cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
                Cod_Beneficio.Value = CodBeneficio;
                parametros.Add(Cod_Beneficio);

                SqlParameter Cod_TipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.Int);
                Cod_TipoEntrada.Value = CodTipoEntrada;
                parametros.Add(Cod_TipoEntrada);

                SqlParameter Cod_Ticket = new SqlParameter("@Cod_TicketVenta", SqlDbType.BigInt);
                Cod_Ticket.Value = CodTicketVenta;
                parametros.Add(Cod_Ticket);

                SqlParameter Cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                Cod_Konectado.Value = CodKonectado;
                parametros.Add(Cod_Konectado);

                SqlParameter Cod_DetalleCompra = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
                Cod_DetalleCompra.Value = pCodDetalleCompra;
                parametros.Add(Cod_DetalleCompra);

                ejecutarSPScalar("[Transaccion].[spAsignarTicketBeneficioKonectado]", Conexiones.CN, parametros);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public long InsertarDetalleCompra(string ptokenCompra, long pCodKonectado, int pCantidadElementos, decimal pMontoCompra)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter MontoCompra = new SqlParameter("@MontoCompra", SqlDbType.BigInt);
            MontoCompra.Value = pMontoCompra;
            parametros.Add(MontoCompra);

            SqlParameter CantidadElementos = new SqlParameter("@CantidadElementos", SqlDbType.Int);
            CantidadElementos.Value = pCantidadElementos;
            parametros.Add(CantidadElementos);

            SqlParameter Token = new SqlParameter("@CodigoTokenCompra", SqlDbType.VarChar);
            Token.Value = ptokenCompra;
            parametros.Add(Token);

            SqlParameter Cod_Konectado = new SqlParameter("@CodigoKonectado", SqlDbType.BigInt);
            Cod_Konectado.Value = pCodKonectado;
            parametros.Add(Cod_Konectado);

            long CodDetalleCompra = ejecutarSPScalar("[Transaccion].[spInsDetalleCompraBeneficio]", Conexiones.CN, parametros);
            return CodDetalleCompra;
        }
        public long ObtenerDetalleCompraxToken(string pToken, bool pValidarFecha)
        {
            string consulta = "SELECT [Cod_DetalleCompra] FROM [Transaccion].[fnObtDetalleCompraxToken] (@pToken, @pValidarFecha)";
            List<SqlParameter> param = new List<SqlParameter>();
            SqlParameter token = new SqlParameter("@pToken", SqlDbType.VarChar);
            token.Value = pToken;
            param.Add(token);

            SqlParameter validarFecha = new SqlParameter("@pValidarFecha", SqlDbType.Int);
            validarFecha.Value = (pValidarFecha) ? 1 : 0;
            param.Add(validarFecha);

            DataSet ds = ejecutarConsultaOFuncion(consulta, param, "codigoDetalleCompra", Conexiones.CN);
            if (ds.Tables["codigoDetalleCompra"].Rows.Count > 0)
                return (ds.Tables["codigoDetalleCompra"].Rows[0]["Cod_DetalleCompra"].ToString() != string.Empty) ? long.Parse(ds.Tables["codigoDetalleCompra"].Rows[0]["Cod_DetalleCompra"].ToString()) : -1;
            else
                return -1;
        }
        public void FinalizarCompraBeneficio(string ptoken, string pVoucherCompra)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoToken = new SqlParameter("@tokenCompra", SqlDbType.VarChar);
            CodigoToken.Value = ptoken;
            parametros.Add(CodigoToken);

            SqlParameter VoucherCompra = new SqlParameter("@Voucher", SqlDbType.VarChar);
            VoucherCompra.Value = pVoucherCompra;
            parametros.Add(VoucherCompra);

            long pCodDetalleCompra = ejecutarSPScalar("[Transaccion].[spActDetalleCompraBeneficio]", Conexiones.CN, parametros);
            if (pCodDetalleCompra > 0)
            {
                parametros.Clear();
                SqlParameter CodigoDetalleCompra = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
                CodigoDetalleCompra.Value = pCodDetalleCompra;
                parametros.Add(CodigoDetalleCompra);

                ejecutarSPScalar("[Transaccion].[spFinalizarTicketBeneficioKonectado]", Conexiones.CN, parametros);
            }
                
        }
        public void CancelarCompraBeneficio(string ptoken, long pCodKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            SqlParameter TokenCompra = new SqlParameter("@tokenCompra", SqlDbType.VarChar);
            TokenCompra.Value = ptoken;
            parametros.Add(TokenCompra);
            string consulta = "SELECT [Cod_DetalleCompra] FROM [Transaccion].[DetalleCompraBeneficio] WHERE [CodigoTokenCompra] = @tokenCompra";
            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "CodigoDetalleCompra", Conexiones.CN);
            long CodigoDetalleCompra = 0;
            CodigoDetalleCompra = long.Parse(ds.Tables["CodigoDetalleCompra"].Rows[0]["Cod_DetalleCompra"].ToString());
            /*foreach (DataRow dr in ds.Tables["CodigoDetalleCompra"].Rows)
            {
                CodigoDetalleCompra = long.Parse(dr["Cod_DetalleCompra"].ToString());
            }*/
            parametros.Clear();
            SqlParameter CodDetalleCompra = new SqlParameter("@CodigoDetalleCompra", SqlDbType.BigInt);
            CodDetalleCompra.Value = CodigoDetalleCompra;
            parametros.Add(CodDetalleCompra);
            consulta = "select distinct [Cod_Beneficio], [Cod_TipoEntrada] from [Transaccion].[TicketVentaBeneficio] where Cod_DetalleCompra = @CodigoDetalleCompra";
            DataSet ds2 = ejecutarConsultaOFuncion(consulta, parametros, "BeneficiosReservados", Conexiones.CN);
            foreach (DataRow dr in ds2.Tables["BeneficiosReservados"].Rows){
                CancelarReservaCompraBeneficio(pCodKonectado,
                    long.Parse(dr["Cod_Beneficio"].ToString()),
                    long.Parse(dr["Cod_TipoEntrada"].ToString()),
                    CodigoDetalleCompra);
            }
            parametros.Clear();
            SqlParameter CodDetalleCompraCancelar = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
            CodDetalleCompraCancelar.Value = CodigoDetalleCompra;
            parametros.Add(CodDetalleCompraCancelar);

            ejecutarSPScalar("[Transaccion].[spCancelarDetalleCompraBeneficio]", Conexiones.CN, parametros);
        }
        public void CancelarReservaCompraBeneficio(long pCodKonectado, long pCodBeneficio, long pTipoEntrda, long pCodDetalleCompra)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            SqlParameter CodigoKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            CodigoKonectado.Value = pCodKonectado;
            parametros.Add(CodigoKonectado);

            SqlParameter CodigoDetalleCompra = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
            CodigoDetalleCompra.Value = pCodDetalleCompra;
            parametros.Add(CodigoDetalleCompra);

            SqlParameter CodigoBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            CodigoBeneficio.Value = pCodBeneficio;
            parametros.Add(CodigoBeneficio);

            SqlParameter CodigoTipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.Int);
            CodigoTipoEntrada.Value = pTipoEntrda;
            parametros.Add(CodigoTipoEntrada);

            ejecutarSPScalar("[Transaccion].[spCancelarReservacionTicketsCompraBeneficios]", Conexiones.CN, parametros);

            parametros.Clear();
        }
        public void AbortarReservaCompraBeneficio(List<Modelo.InformacionVenta> pList, long pCodDetalleCompra, long pCodKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();



            if (pList.Count > 0)
            {
                foreach (Modelo.InformacionVenta x in pList)
                {
                    parametros.Clear();

                    SqlParameter CodigoKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                    CodigoKonectado.Value = pCodKonectado;

                    SqlParameter CodigoDetalleCompra = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
                    CodigoDetalleCompra.Value = pCodDetalleCompra;

                    SqlParameter CodigoBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
                    CodigoBeneficio.Value = x.CodBeneficio;
                    parametros.Add(CodigoBeneficio);

                    SqlParameter CodigoTipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.Int);
                    CodigoTipoEntrada.Value = x.CodigoEntrada;
                    parametros.Add(CodigoTipoEntrada);

                    parametros.Add(CodigoKonectado);
                    parametros.Add(CodigoDetalleCompra);

                    ejecutarSPScalar("[Transaccion].[spCancelarReservacionTicketsCompraBeneficios]", Conexiones.CN, parametros);
                }
            }


            SqlParameter CodDetalleCompra = new SqlParameter("@Cod_DetalleCompra", SqlDbType.BigInt);
            CodDetalleCompra.Value = pCodDetalleCompra;
            parametros.Clear();
            parametros.Add(CodDetalleCompra);

            ejecutarSPScalar("[Transaccion].[spCancelarDetalleCompraBeneficio]", Conexiones.CN, parametros);
        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene las compras no procesadas con mas de 10 minutos pasados
        /// </summary>
        /// <returns></returns>
        public List<Modelo.TokenCompra> ObtenerComprasPendientes()
        {
            string consulta = "select [codigoToken], [codigoKonectado] from [Transaccion].[fnObtDetalleCompraVencidas]()";
            List<Modelo.TokenCompra> mComprasVencidas;
            try 
	        {
                DataSet ds = ejecutarConsultaOFuncion(consulta, new List<SqlParameter>(), "ComprasVencidas", Conexiones.CN);
                mComprasVencidas = new List<Modelo.TokenCompra>();
                Modelo.TokenCompra mCompraVencida;
                foreach (DataRow dr in ds.Tables["ComprasVencidas"].Rows)
                {
                    mCompraVencida = new Modelo.TokenCompra()
                    {
                        CodigoToken = dr["codigoToken"].ToString(),
                        CodigoKonectado = long.Parse(dr["codigoKonectado"].ToString())
                    };
                    mComprasVencidas.Add(mCompraVencida);
                }
	        }
	        catch (Exception ex)
	        {
		        throw new Exception(ex.Message);
	        }
            return mComprasVencidas;
        }

        public void InsertarTokenGCMUsuario(long pCodKonectado, string pTokenGCM)
        {
            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter CodKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                CodKonectado.Value = pCodKonectado;
                parametros.Add(CodKonectado);

                SqlParameter Token = new SqlParameter("@TokenGCM", SqlDbType.VarChar);
                Token.Value = pTokenGCM;
                parametros.Add(Token);

                ejecutarSPScalar("[Transaccion].[spInsTokenGCM]", Conexiones.CN, parametros);
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los beneficios favoritos de un konectado
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public List<Modelo.BeneficioKonectado> ObtenerBeneficioKonectadoFavorito(long pCodKonectado)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@cod_konectado";
            cod_Konectado.Value = pCodKonectado;
            parametros.Add(cod_Konectado);

            string sqlConsulta = "select bk.Cod_BeneficioKonectado, bk.Cod_Estatus, bk.[CodigoBarra], ben.[Cod_Empresa], bfk.[Des_Empresa], bfk.[Des_Contenido], ";
            sqlConsulta += " ben.[Des_Beneficio], bfk.[FechaVencimiento], ben.[FechaEvento], bfk.[Cod_TipoBeneficio],ben.NumeroIntentosMaximos,bfk.[CantidadKonects],bk.[NumeroIntentos],bfk.[Cod_Beneficio], est.Des_Estatus ";
            sqlConsulta += " from Transaccion.BeneficiosKonectados bk ";
            sqlConsulta += " inner join Resumen.BeneficiosFavoritosKonectado bfk on (bk.Cod_Konectado = bfk.Cod_Konectado and bk.Cod_Beneficio = bfk.Cod_Beneficio) ";
            sqlConsulta += " inner join Maestro.Estatus est on est.Cod_Estatus = bk.Cod_Estatus ";
            sqlConsulta += " inner join Transaccion.Beneficios ben on ben.Cod_Beneficio = bfk.Cod_Beneficio where bk.Cod_Konectado =  @cod_konectado";

            DataSet dsBeneficios = ejecutarConsultaOFuncion(sqlConsulta, parametros, "Beneficios", Conexiones.CN);
            List<Konecta.Modelo.BeneficioKonectado> listaBeneficios = new List<Modelo.BeneficioKonectado>();

            foreach (DataRow dr in dsBeneficios.Tables["Beneficios"].Rows)
            {
                Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado();
                beneficioKonectado.Codigo = int.Parse(dr["Cod_BeneficioKonectado"].ToString());

                beneficioKonectado.Estatus = new Modelo.Estatus();
                beneficioKonectado.Estatus.Codigo = long.Parse(dr["Cod_Estatus"].ToString());

                beneficioKonectado.Beneficio = new Modelo.Beneficio();

                beneficioKonectado.Beneficio.Codigo = long.Parse(dr["Cod_Beneficio"].ToString());

                //Empresa
                beneficioKonectado.Beneficio.Empresa = new Modelo.Empresa();
                beneficioKonectado.Beneficio.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());
                beneficioKonectado.Beneficio.Empresa.Descripcion = dr["Des_Empresa"].ToString();
                beneficioKonectado.Beneficio.MaximosIntentos = int.Parse(dr["NumeroIntentosMaximos"].ToString());
                beneficioKonectado.Beneficio.TipoBeneficio = new Modelo.TipoBeneficio();
                beneficioKonectado.Beneficio.TipoBeneficio.Codigo = long.Parse(dr["Cod_TipoBeneficio"].ToString());
                //Contenido
                //beneficioKonectado.Beneficio.Contenido = new Modelo.Contenido();
                //beneficioKonectado.Beneficio.Contenido.Descripcion = dr["Des_Contenido"].ToString();

                beneficioKonectado.Beneficio.Descripcion = dr["Des_Beneficio"].ToString();
                beneficioKonectado.Beneficio.FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString());
                beneficioKonectado.Beneficio.FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime());
                beneficioKonectado.Beneficio.KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString());
                beneficioKonectado.CodigoBarra = dr["CodigoBarra"].ToString();
                beneficioKonectado.IntentosRestantes = int.Parse(dr["NumeroIntentos"].ToString());
                listaBeneficios.Add(beneficioKonectado);

            }


            return listaBeneficios;

        }

        #region MXD

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Ejecuta un mdx
        /// </summary>
        /// <param name="pQuery"></param>
        /// <returns></returns>
        private string MDX_Query(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection("Data Source=DIGITALESBI01.DIGITALES2008.COM;Catalog=Konecta_DWH");
                conn.Open();
                AdomdCommand cmd = new AdomdCommand(pQuery, conn);
                System.Xml.XmlReader rd = cmd.ExecuteXmlReader();
                string reader = rd.ReadInnerXml();
                return reader;

            }
            catch (Exception e)
            {

                return e.InnerException.Message.ToString();
            }

        }


       


        //public List<string> ObtenerConsumoxDiaSemanaxMarcax1Semana(int CodMarca, string pValor)
        //{

        //    List<string> lConsumos = new List<string>();
        //    string QueryMDX  = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) "
        //                     + " DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
        //                     + " FROM [CuboOLAP_Konecta] WHERE ([DIM Productos].[Jerarquia Distribuidor x Marca].[DistribuidorxMarca].&["+ CodMarca.ToString() +"],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[DIM_Tiempo].[Year -  Week -  Date].[Week].&[2013-05-26T00:00:00],[Measures].["+ pValor +"]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

        //    string XMLResultado = MDX_Query(QueryMDX);
        //    XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
        //    XmlDocument xdoc = new XmlDocument();
        //    xdoc.LoadXml(XMLResultado);
        //    XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
        //    XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
        //    foreach (XmlElement item in lista)
        //    {
        //        //int i= 0;
        //        XmlNodeList value = item.GetElementsByTagName("Value");
        //        lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

        //    }

        //    return lConsumos;


        //}


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una marca en una semana
        /// </summary>
        /// <param name="pCodMarca"></param>
        /// <param name="pValorMedido"></param>
        /// <param name="pfecha"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax1Semana(int pCodMarca, string pValorMedido, string pfecha)
        {
            //2013-05-26T00:00:00
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) "
                             + " DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS "
                             + " FROM [CuboOLAP_Konecta] WHERE ([DIM Productos].[Jerarquia Distribuidor x Marca].[DistribuidorxMarca].&[" + pCodMarca.ToString() + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pfecha +"],[Measures].[" + pValorMedido + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }



        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una marca en dos semana
        /// </summary>
        /// <param name="pCodMarca"></param>
        /// <param name="pValor"></param>
        /// <param name="pSemana1"></param>
        /// <param name="pSemana2"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax2Semanas(int pCodMarca, string pValor, string pSemana1, string pSemana2)
        {
            //2013-05-26T00:00:00
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) "
                            + " DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
                            + " FROM (SELECT ({[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pSemana1 +"],[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pSemana2 +"]}) ON COLUMNS  "
                            + " FROM [CuboOLAP_Konecta]) WHERE ([DIM Productos].[Jerarquia Distribuidor x Marca].[DistribuidorxMarca].&[" + pCodMarca + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }

        
        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una marca en un mes
        /// </summary>
        /// <param name="pCodMarca"></param>
        /// <param name="pValor"></param>
        /// <param name="pMes"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxMarcax1Mes(int pCodMarca, string pValor, string pMes)
        {
            //2013-05-26T00:00:00
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) "
                            + " DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
                            + " FROM [CuboOLAP_Konecta] WHERE ([DIM Productos].[Jerarquia Distribuidor x Marca].[DistribuidorxMarca].&["+ pCodMarca +"],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[Month].&["+ pMes +"],[DIM_Tiempo].[Year -  Week -  Date].[All],[Measures].["+ pValor +"]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una empresa en una semana
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pValor"></param>
        /// <param name="pSemana"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax1Semana(int pCodEmpresa, string pValor, string pSemana)
        {
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
                             +" FROM [CuboOLAP_Konecta] WHERE ([DIM Sucursales].[Empresa].&["+ pCodEmpresa +"],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pSemana +"],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una empresa en dos semanas
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pValor"></param>
        /// <param name="pSemana1"></param>
        /// <param name="pSemana2"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax2Semanas(int pCodEmpresa, string pValor, string pSemana1, string pSemana2)
        {
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
                            + " FROM (SELECT ({[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pSemana1 +"],[DIM_Tiempo].[Year -  Week -  Date].[Week].&["+ pSemana2 +"]}) ON COLUMNS  "
                            + " FROM [CuboOLAP_Konecta]) WHERE ([DIM Sucursales].[Empresa].&[" + pCodEmpresa + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }

        
        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los consumos por dia de la semana para una empresa en un mes
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pValor"></param>
        /// <param name="pMes"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxDiaSemanaxEmpresax1Mes(int pCodEmpresa, string pValor, string pMes)
        {
            string queryMDX = " SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) "
                            + " DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  "
                            + " FROM [CuboOLAP_Konecta] WHERE ([DIM Sucursales].[Empresa].&[" + pCodEmpresa + "], "
                            + " [DIM_Tiempo].[Year -  Trimester -  Month -  Date].[Month].&[" + pMes + "],[DIM_Tiempo].[Year -  Week -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            
            List<Modelo.Cons_UnidxDescripcion> lConsumos = ObtenerListaConsumosUnidades(queryMDX);
            return lConsumos;
        }

        public List<Modelo.Cons_UnidxDescripcion> ObtenerListaConsumosUnidades(string pQueryMDX)
        {
            List<Modelo.Cons_UnidxDescripcion> lConsumos = new List<Modelo.Cons_UnidxDescripcion>();
            CellSet cs = MDX_QueryCell(pQueryMDX);

            //var valor = cs.Cells[0].Value;

            TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;
            int i = 0;
            foreach (var column in tuplesOnColumns)
            {
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        Konecta.Modelo.Cons_UnidxDescripcion consumo = new Modelo.Cons_UnidxDescripcion();
                        if (cs.Cells[i].Value.ToString() != string.Empty)
                        {
                            consumo.Cons_Unid = decimal.Parse(cs.Cells[i].Value.ToString());
                        }
                        consumo.Descripcion = member.Caption;
                        lConsumos.Add(consumo);
                    }
                    i++;
                }
            }
            return lConsumos;
        }

        private CellSet MDX_QueryCell(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection(Conexiones.CN_KonectaDWH);
                conn.Open();
                AdomdCommand cmd = new AdomdCommand();
                cmd.Connection = conn;
                cmd.CommandText = pQuery;
                CellSet cs = cmd.ExecuteCellSet();
                return cs;
            }
            catch (Exception)
            {
                throw;
            }
        }



        //public List<string> ObtenerConsumoxDiaSemanaxEmpresa(string pFecha, string Empresa, string pValor)
        //{

        //    List<string> lConsumos = new List<string>();
        //    string QueryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Semana].[DiaSemana].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS , NON EMPTY Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON ROWS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

        //    string XMLResultado = MDX_Query(QueryMDX);
        //    XMLResultado = XMLResultado.Substring(XMLResultado.IndexOf("<CellData"));
        //    XmlDocument xdoc = new XmlDocument();
        //    xdoc.LoadXml(XMLResultado);
        //    XmlNodeList celldata = xdoc.GetElementsByTagName("CellData");
        //    XmlNodeList lista = ((XmlElement)celldata[0]).GetElementsByTagName("Cell");
        //    foreach (XmlElement item in lista)
        //    {
        //        //int i= 0;
        //        XmlNodeList value = item.GetElementsByTagName("Value");
        //        lConsumos.Add(decimal.Parse(value[0].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture).ToString("#.##"));

        //    }

        //    return lConsumos;


        //}



        public List<Modelo.Konectado> ObtenerPersonasSeleccionadas_MDX(string pConsulta)
        {

            TupleCollection tuplesOnColumns = MDX_QueryTuplas(pConsulta);

            List<Konecta.Modelo.Konectado> lPersonas = new List<Modelo.Konectado>();
            string cadena = string.Empty;
            int i = 0, contadorColumn = 0;
            string[] auxCaption = null;
            foreach (var column in tuplesOnColumns)
            {
                auxCaption = new string[column.Members.Count];
                foreach (var member in column.Members)
                {
                    if (!member.Caption.Contains("All"))
                    {
                        auxCaption[i] = column.Members[i].Caption;
                        contadorColumn++;
                    }
                    i++;
                }
                i = 0;
                if (contadorColumn == column.Members.Count)
                {
                    Konecta.Modelo.Konectado persona = new Modelo.Konectado();
                    if (column.Members.Count == 2)
                    {
                        persona.NumeroDocumento = auxCaption[0].ToString();
                        persona.NombreUsuario = auxCaption[1].ToString();
                        persona.Apellidos = string.Empty; // auxCaption[2].ToString();
                        lPersonas.Add(persona);
                    }
                }
                contadorColumn = 0;
                auxCaption = null;

            }

            return lPersonas;

        }


        private TupleCollection MDX_QueryTuplas(string pQuery)
        {
            try
            {
                AdomdConnection conn = new AdomdConnection(Conexiones.CN_KonectaDWH);
                conn.Open();
                AdomdCommand cmd = new AdomdCommand();
                cmd.Connection = conn;
                cmd.CommandText = pQuery;
                CellSet cs = cmd.ExecuteCellSet();
                TupleCollection tuplesOnColumns = cs.Axes[0].Set.Tuples;
                return tuplesOnColumns;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion MXD

       
        public List<long> ObtenerCodigosBeneficiosActivosKonecta(long pCodTipoBeneficio, long pCodKonectado)
        {

            List<long> listaRet = new List<long>();
            long codigo = new long();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            konectado.Value = pCodKonectado;
            parametros.Add(konectado);
            SqlParameter tipoBen = new SqlParameter("@TipoBeneficio", SqlDbType.BigInt);
            tipoBen.Value = pCodTipoBeneficio;
            parametros.Add(tipoBen);

            string consulta = "exec Transaccion.spActObtCodBeneficiosNuevosKonectado @Cod_Konectado,@TipoBeneficio";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosNuevos", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosNuevos"].Rows)
            {
                codigo = new long();
                codigo = long.Parse(dr["Cod_Beneficio"].ToString());
                listaRet.Add(codigo);

            }
            return listaRet;
        }

        public List<Konecta.Modelo.Reportes> ObtenerListaReportes()
        {

            //SqlConnection cnnConexion = new SqlConnection(@"Data Source=localhost;Initial Catalog=ReportServer01;Integrated Security=True");
            //cnnConexion.Open();
            //SqlCommand cmdConsulta = new SqlCommand("SELECT Name FROM  Catalog where Type='2'", cnnConexion);
            //SqlDataAdapter adpEjecutar = new SqlDataAdapter(cmdConsulta);

            //DataSet dsResultado = new DataSet();
            //adpEjecutar.Fill(dsResultado, "ReportServer01");

            List<SqlParameter> parametros = new List<SqlParameter>();
            SqlParameter idParent = new SqlParameter();
            idParent.ParameterName = "@idParent";
            idParent.Value = "AEA70E5E-40A8-434D-B30C-8174C5419680";
            parametros.Add(idParent);

            DataSet dsResultado = ejecutarConsultaOFuncion("SELECT Name, ItemID, Path FROM Catalog WHERE Type = 2 and Hidden = 0 and ParentID = @idParent", parametros, "Reportes", Conexiones.CN_ReportServer);

            List<Konecta.Modelo.Reportes> lstResultado = new List<Konecta.Modelo.Reportes>();
            foreach (DataRow fila in dsResultado.Tables["Reportes"].Rows)
            {
                lstResultado.Add(
                    new Konecta.Modelo.Reportes()
                    {
                        Nombre = fila["Name"].ToString(),
                        ID= fila["ItemID"].ToString(),
                        Path = fila["Path"].ToString()
                    }
                    );
            }
            return lstResultado;
        }

        public List<Konecta.Modelo.Reportes> ObtenerPath(string nombre)
        {

            SqlConnection cnnConexion = new SqlConnection(@"Data Source=localhost;Initial Catalog=ReportServer01;Integrated Security=True");
            cnnConexion.Open();
            SqlCommand cmdConsulta = new SqlCommand("SELECT Path FROM  Catalog where Name='" + nombre + "'", cnnConexion);
            SqlDataAdapter adpEjecutar = new SqlDataAdapter(cmdConsulta);

            DataSet dsResultado = new DataSet();
            adpEjecutar.Fill(dsResultado, "ReportServer01");

            List<Konecta.Modelo.Reportes> lstResultado = new List<Konecta.Modelo.Reportes>();
            foreach (DataRow fila in dsResultado.Tables["ReportServer01"].Rows)
            {
                lstResultado.Add(
                    new Konecta.Modelo.Reportes()
                    {
                        Path = fila["Path"].ToString(),


                    }
                    );
            }
            return lstResultado;
        }


    }
}