using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System.Text;
using System.IO;
using System.Globalization;
using System.Xml;
using Konecta.Modelo;
using Norkut.AccesoDatos;
using System.Web;
using System.Xml.Serialization;

namespace Konecta.AccesoDatosSrv
{


    public class Conexiones
    {
        #region Propiedades
        public static string CN
        {
            get { return ConfigurationSettings.AppSettings["CN"]; }
        }

        public static string CN_EnviarCorreo
        {
            get { return ConfigurationSettings.AppSettings["CN_EnviarCorreo"]; }
        }

        public static string CN_Bandeja
        {
            get { return ConfigurationSettings.AppSettings["CN_BANDEJA"]; }
        }

        public static string CN_DWH
        {
            get { return ConfigurationSettings.AppSettings["DWH"]; }
        }

        public static string CN_KonectaDWH
        {
            get { return ConfigurationSettings.AppSettings["Konecta_DWH"]; }
        }

        public static string CN_OLD
        {
            get { return ConfigurationSettings.AppSettings["CN_OLD"]; }
        }
        public static string CN_ReportServer
        {
            get { return ConfigurationSettings.AppSettings["CN_RS"]; }
        }

        #endregion Propiedades
    }

    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public partial class AccesoDatos : IAccesoDatos
    {
        public static string ImagenURL = ConfigurationManager.AppSettings["URLImagen"];
        #region Konectado 


        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla temporal de Konectados
        /// </summary>
        public string InsertarKonectadoTemporal(Konectado pKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter nombre = new SqlParameter("@Nombres", SqlDbType.VarChar);
            nombre.Value = pKonectado.NombreUsuario;
            parametros.Add(nombre);

            SqlParameter apellido = new SqlParameter("@Apellidos", SqlDbType.VarChar);
            apellido.Value = pKonectado.Apellidos;
            parametros.Add(apellido);

            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar);
            correo.Value = pKonectado.Correo;
            parametros.Add(correo);

            SqlParameter contrasenia = new SqlParameter("@Contrasenia", SqlDbType.VarChar);
            contrasenia.Value = pKonectado.DatosSeguridad.Contrasenia;
            parametros.Add(contrasenia);

            SqlParameter idSubDivision = new SqlParameter("@IdterriTorio", SqlDbType.Int);
            idSubDivision.Value = pKonectado.TerritorioActual.Codigo;
            parametros.Add(idSubDivision);

            SqlConnection conexion = new SqlConnection(Conexiones.CN);
            SqlCommand command = new SqlCommand("[Maestro].[spInsTmpKonectado]", conexion);
            command.CommandType = CommandType.StoredProcedure;


            if (parametros != null)
            {
                foreach (SqlParameter parametro in parametros)
                {
                    command.Parameters.Add(parametro);
                }
            }


            string tokenTmp = string.Empty;

            try
            {
                conexion.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tokenTmp = reader.GetString(1);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conexion.Close();
            }

            return tokenTmp;
        }

        public void ActivarKonectadoTemporal(string pTokenUsuarioTmp)
        {
            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter token = new SqlParameter("@Token", SqlDbType.VarChar);
                token.Value = pTokenUsuarioTmp;
                parametros.Add(token);

                ejecutarSPScalar("[Maestro].[spActTMPKonectado]", Conexiones.CN, parametros);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de Konectados
        /// </summary>
        /// <param name="pKonectado"></param>
        /// <returns></returns>
        public long InsertarKonectado(Modelo.Konectado pKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //1 @Cod_PaisOrigen int,
            SqlParameter cod_PaisOrigen = new SqlParameter("@Cod_PaisOrigen", SqlDbType.Int);
            cod_PaisOrigen.Value = pKonectado.PaisOrigen.Codigo;
            listaParametros.Add(cod_PaisOrigen);

            //3 @Cod_Profesion int,
            SqlParameter cod_Profesion = new SqlParameter("@Cod_Profesion", SqlDbType.Int);
            cod_Profesion.Value = pKonectado.Profesion.Codigo;
            listaParametros.Add(cod_Profesion);

            //4 @Cod_Estatus int,
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pKonectado.EstatusKonecta.Codigo;
            listaParametros.Add(cod_Estatus);

            //5 @Ind_PaisActualizado bit,
            SqlParameter ind_PaisActualizado = new SqlParameter("@Ind_PaisActualizado", SqlDbType.Int);
            ind_PaisActualizado.Value = pKonectado.PaisOrigenActuaizado;
            listaParametros.Add(ind_PaisActualizado);


            //6 @Ind_CiudadActualizado bit,
            SqlParameter ind_CiudadActualizado = new SqlParameter("@Ind_CiudadActualizado", SqlDbType.Int);
            ind_CiudadActualizado.Value = 0;
            listaParametros.Add(ind_CiudadActualizado);

            //7 @ind_ProfesionActualizado bit,
            SqlParameter ind_ProfesionActualizado = new SqlParameter("@Ind_ProfesionActualizado", SqlDbType.Int);
            ind_ProfesionActualizado.Value = pKonectado.ProfesionActualizada;
            listaParametros.Add(ind_ProfesionActualizado);

            //8 @Cod_EstadoCivil tinyint,
            SqlParameter cod_EstadoCivil = new SqlParameter("@EstadoCivil", SqlDbType.Char);
            cod_EstadoCivil.Value = pKonectado.EstadoCivil.Codigo;
            listaParametros.Add(cod_EstadoCivil);

            //9 @Ind_EstadoCivilActualizado bit,
            SqlParameter ind_EstadoCivilActualizado = new SqlParameter("@Ind_EstadoCivilActualizado", SqlDbType.Int);
            ind_EstadoCivilActualizado.Value = pKonectado.EstadoCivilActualizado;
            listaParametros.Add(ind_EstadoCivilActualizado);

            //10 @NumeroDocumento varchar(20),
            SqlParameter numeroDocumento = new SqlParameter("@NumeroDocumento", SqlDbType.VarChar, 20);
            numeroDocumento.Value = pKonectado.NumeroDocumento;
            listaParametros.Add(numeroDocumento);

            //11 @ind_NumeroDocumentoActualizado bit,
            SqlParameter ind_NumeroDocumentoActualizado = new SqlParameter("@Ind_NumeroDocumentoActualizado", SqlDbType.Int);
            ind_NumeroDocumentoActualizado.Value = pKonectado.NumeroDocumentoActualizado;
            listaParametros.Add(ind_NumeroDocumentoActualizado);


            //12 @Nombres varchar(50),
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar, 50);
            nombres.Direction = ParameterDirection.Input;
            nombres.Value = pKonectado.NombreUsuario;
            listaParametros.Add(nombres);

            //13 @ind_NombresActualizado bit,
            SqlParameter ind_NombresActualizado = new SqlParameter("@Ind_NombresActualizado", SqlDbType.Int);
            ind_NombresActualizado.Value = pKonectado.NombreActualizado;
            listaParametros.Add(ind_NombresActualizado);


            //14 @Apellidos varchar(50),
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar, 50);
            apellidos.Value = pKonectado.Apellidos;
            listaParametros.Add(apellidos);

            //15 @ind_ApellidosActualizado bit,
            SqlParameter ind_ApellidosActualizado = new SqlParameter("@Ind_ApellidosActualizado", SqlDbType.Int);
            ind_ApellidosActualizado.Value = pKonectado.ApellidosActualizado;
            listaParametros.Add(ind_ApellidosActualizado);


            //16 @FechaNacimiento date,
            SqlParameter fechaNacimiento = new SqlParameter("@FechaNacimiento", SqlDbType.DateTime);
            fechaNacimiento.Value = pKonectado.FechaNacimiento;
            listaParametros.Add(fechaNacimiento);


            //17 @ind_FechaNacimientoActualizado bit,
            SqlParameter ind_FechaNacimientoActualizado = new SqlParameter("@Ind_FechaNacimientoActualizado", SqlDbType.Int);
            ind_FechaNacimientoActualizado.Value = pKonectado.FechaNacimientoActualizada;
            listaParametros.Add(ind_FechaNacimientoActualizado);

            //18 @Sexo char(1),
            SqlParameter sexo = new SqlParameter("@Sexo", SqlDbType.Char, 1);
            sexo.Direction = ParameterDirection.Input;
            sexo.Value = pKonectado.Sexo;
            listaParametros.Add(sexo);

            //19 @ind_SexoActualizado bit,
            SqlParameter ind_SexoActualizado = new SqlParameter("@Ind_SexoActualizado", SqlDbType.Int);
            ind_SexoActualizado.Value = pKonectado.SexoActualizado;
            listaParametros.Add(ind_SexoActualizado);



            //20 @TelefonoMovil varchar(15),
            SqlParameter telefonoMovil = new SqlParameter("@TelefonoMovil", SqlDbType.VarChar, 15);
            telefonoMovil.Direction = ParameterDirection.Input;
            telefonoMovil.Value = pKonectado.Telefono;
            listaParametros.Add(telefonoMovil);

            //21 @Ind_TelefonoMovilActuaizado bit,
            SqlParameter ind_TelefonoMovilActuaizado = new SqlParameter("@Ind_TelefonoMovilActuaizado", SqlDbType.Int);
            ind_TelefonoMovilActuaizado.Value = pKonectado.TelefonoActualizado;
            listaParametros.Add(ind_TelefonoMovilActuaizado);

            //22 @NumeroHijos int,
            SqlParameter numeroHijos = new SqlParameter("@NumeroHijos", SqlDbType.Int);
            numeroHijos.Value = pKonectado.NroHijos;
            listaParametros.Add(numeroHijos);

            //23 @Ind_NumeroHijosActualizado bit,
            SqlParameter ind_NumeroHijosActualizado = new SqlParameter("@Ind_NumeroHijosActualizado", SqlDbType.Int);
            ind_NumeroHijosActualizado.Value = pKonectado.NroHijosActualizado;
            listaParametros.Add(ind_NumeroHijosActualizado);


            //24 @Correo varchar(150),
            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar, 150);
            correo.Direction = ParameterDirection.Input;
            correo.Value = pKonectado.Correo;
            listaParametros.Add(correo);

            //25 @Ind_CorreoActualizado bit,
            SqlParameter ind_CorreoActualizado = new SqlParameter("@Ind_CorreoActualizado", SqlDbType.Int);
            ind_CorreoActualizado.Value = pKonectado.CorreoActualizado;
            listaParametros.Add(ind_CorreoActualizado);


            //26 @Alias varchar(50),
            SqlParameter alias = new SqlParameter("@Alias", SqlDbType.VarChar, 50);
            alias.Direction = ParameterDirection.Input;
            alias.Value = pKonectado.Alias;
            listaParametros.Add(alias);


            //27 @Contrasenia varchar(100),
            SqlParameter contrasenia = new SqlParameter("@Contrasenia", SqlDbType.VarChar, 100);
            contrasenia.Direction = ParameterDirection.Input;
            contrasenia.Value = pKonectado.DatosSeguridad.Contrasenia;
            listaParametros.Add(contrasenia);

            //30 @Cod_Imagen bigint
            SqlParameter imagen = new SqlParameter("@Cod_Imagen", SqlDbType.BigInt);
            imagen.Direction = ParameterDirection.Input;
            listaParametros.Add(imagen);

            SqlParameter idTerritorio = new SqlParameter("@Idterritorio", SqlDbType.Int);
            idTerritorio.Value = 1;
            listaParametros.Add(idTerritorio);

            SqlParameter ciudadResidencia = new SqlParameter("@Ciudad_residencia", SqlDbType.Int);
            ciudadResidencia.Value = 0;
            listaParametros.Add(ciudadResidencia);

            try
            {

                imagen.Value = pKonectado.MiImagen == null ? 0 : InsertarImagen(pKonectado.MiImagen.ValorImagen);
                //Insertar Maestro
                pKonectado.Codigo = ejecutarSPScalar("[Maestro].[spInsKonectado]", Conexiones.CN, listaParametros);
                if (pKonectado.Codigo > 0)
                    InsertarPreguntaRespuestaKonectado(pKonectado.DatosSeguridad.PreguntaSecreta, pKonectado.Codigo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }




            return pKonectado.Codigo;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite actualizar un registro en la tabla de Konectados
        /// </summary>
        /// <param name="pKonectado"></param>
        public void ActualizarKonectado(Modelo.Konectado pKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();


            //@Cod_konectado bigint
            SqlParameter cod_konectado = new SqlParameter("@Cod_konectado", SqlDbType.BigInt);
            cod_konectado.Value = pKonectado.Codigo;
            listaParametros.Add(cod_konectado);

            //@Cod_PaisOrigen int,
            SqlParameter cod_PaisOrigen = new SqlParameter("@Cod_PaisOrigen", SqlDbType.Int);
            cod_PaisOrigen.Value = pKonectado.PaisOrigen.Codigo;
            listaParametros.Add(cod_PaisOrigen);

            //@@Ind_PaisActualizado int,
            SqlParameter ind_PaisActualizado = new SqlParameter("@Ind_PaisActualizado", SqlDbType.Bit);
            ind_PaisActualizado.Value = pKonectado.PaisOrigenActuaizado;

            //@Cod_Profesion int,
            SqlParameter cod_Profesion = new SqlParameter("@Cod_Profesion", SqlDbType.Int);
            cod_Profesion.Value = pKonectado.Profesion.Codigo;
            listaParametros.Add(cod_Profesion);
            listaParametros.Add(ind_PaisActualizado);

            //@@Ind_CiudadActualizado int,
            SqlParameter ind_CiudadActualizado = new SqlParameter("@Ind_CiudadActualizado", SqlDbType.Bit);
            ind_CiudadActualizado.Value = 0;
            listaParametros.Add(ind_CiudadActualizado);

            //@@Ind_ProfesionActualizado int,
            SqlParameter ind_ProfesionActualizado = new SqlParameter("@Ind_ProfesionActualizado", SqlDbType.Bit);
            ind_ProfesionActualizado.Value = pKonectado.ProfesionActualizada;
            listaParametros.Add(ind_ProfesionActualizado);

            //@Cod_EstadoCivil tinyint,
            SqlParameter cod_EstadoCivil = new SqlParameter("@EstadoCivil", SqlDbType.Char);
            cod_EstadoCivil.Value = pKonectado.EstadoCivil.Codigo;
            listaParametros.Add(cod_EstadoCivil);

            //@@Ind_EstadoCivilActualizado int,
            SqlParameter ind_EstadoCivilActualizado = new SqlParameter("@Ind_EstadoCivilActualizado", SqlDbType.Bit);
            ind_EstadoCivilActualizado.Value = pKonectado.EstadoCivilActualizado;
            listaParametros.Add(ind_EstadoCivilActualizado);


            //@NumeroDocumento varchar(20),
            SqlParameter numeroDocumento = new SqlParameter("@NumeroDocumento", SqlDbType.VarChar, 20);
            numeroDocumento.Direction = ParameterDirection.Input;
            numeroDocumento.Value = pKonectado.NumeroDocumento;
            listaParametros.Add(numeroDocumento);

            //@Ind_NumeroDocumentoActualizado int,
            SqlParameter ind_NumeroDocumentoActualizado = new SqlParameter("@Ind_NumeroDocumentoActualizado", SqlDbType.Bit);
            ind_NumeroDocumentoActualizado.Value = pKonectado.NumeroDocumentoActualizado;
            listaParametros.Add(ind_NumeroDocumentoActualizado);

            //@Nombres varchar(50),
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar, 50);
            nombres.Direction = ParameterDirection.Input;
            nombres.Value = pKonectado.NombreUsuario;
            listaParametros.Add(nombres);

            //@Ind_NombresActualizado int,
            SqlParameter ind_NombresActualizado = new SqlParameter("@Ind_NombresActualizado", SqlDbType.Bit);
            ind_NombresActualizado.Value = pKonectado.NombreActualizado;
            listaParametros.Add(ind_NombresActualizado);

            //@Apellidos varchar(50),
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar, 50);
            apellidos.Direction = ParameterDirection.Input;
            apellidos.Value = pKonectado.Apellidos;
            listaParametros.Add(apellidos);

            //@Ind_ApellidosActualizado int,
            SqlParameter ind_ApellidosActualizado = new SqlParameter("@Ind_ApellidosActualizado", SqlDbType.Bit);
            ind_ApellidosActualizado.Value = pKonectado.ApellidosActualizado;
            listaParametros.Add(ind_ApellidosActualizado);


            //@FechaNacimiento date,
            SqlParameter fechaNacimiento = new SqlParameter("@FechaNacimiento", SqlDbType.DateTime);
            fechaNacimiento.Direction = ParameterDirection.Input;
            fechaNacimiento.Value = pKonectado.FechaNacimiento;
            listaParametros.Add(fechaNacimiento);

            //@ind_FechaNacimientoActualizado int,
            SqlParameter ind_FechaNacimientoActualizado = new SqlParameter("@Ind_FechaNacimientoActualizado", SqlDbType.Bit);
            ind_FechaNacimientoActualizado.Value = pKonectado.FechaNacimientoActualizada;
            listaParametros.Add(ind_FechaNacimientoActualizado);

            //@Sexo char(1),
            SqlParameter sexo = new SqlParameter("@Sexo", SqlDbType.Char, 1);
            sexo.Direction = ParameterDirection.Input;
            sexo.Value = pKonectado.Sexo;
            listaParametros.Add(sexo);

            //@Ind_SexoActualizado int,
            SqlParameter ind_SexoActualizado = new SqlParameter("@Ind_SexoActualizado", SqlDbType.Bit);
            ind_SexoActualizado.Value = pKonectado.SexoActualizado;
            listaParametros.Add(ind_SexoActualizado);


            //@TelefonoMovil varchar(15),
            SqlParameter telefonoMovil = new SqlParameter("@TelefonoMovil", SqlDbType.VarChar, 15);
            telefonoMovil.Direction = ParameterDirection.Input;
            telefonoMovil.Value = pKonectado.Telefono;
            listaParametros.Add(telefonoMovil);


            //@ind_FechaNacimientoActualizado int,
            SqlParameter ind_TelefonoMovilActuaizado = new SqlParameter("@Ind_TelefonoMovilActuaizado", SqlDbType.Bit);
            ind_TelefonoMovilActuaizado.Value = pKonectado.TelefonoActualizado;
            listaParametros.Add(ind_TelefonoMovilActuaizado);


            //@NumeroHijos int,
            SqlParameter numeroHijos = new SqlParameter("@NumeroHijos", SqlDbType.Int);
            numeroHijos.Value = pKonectado.NroHijos;
            listaParametros.Add(numeroHijos);

            //@ind_NumeroHijosActualizado int,
            SqlParameter ind_NumeroHijosActualizado = new SqlParameter("@Ind_NumeroHijosActualizado", SqlDbType.Bit);
            ind_NumeroHijosActualizado.Value = pKonectado.CorreoActualizado;
            listaParametros.Add(ind_NumeroHijosActualizado);


            //@Correo varchar(150),
            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar, 150);
            correo.Direction = ParameterDirection.Input;
            correo.Value = pKonectado.Correo;
            listaParametros.Add(correo);

            //@Ind_CorreoActualizado int,
            SqlParameter ind_CorreoActualizado = new SqlParameter("@Ind_CorreoActualizado", SqlDbType.Bit);
            ind_CorreoActualizado.Value = pKonectado.CorreoActualizado;
            listaParametros.Add(ind_CorreoActualizado);

            //@Cod_Estatus int,
            SqlParameter Cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            Cod_Estatus.Value = pKonectado.EstatusKonecta.Codigo;
            listaParametros.Add(Cod_Estatus);

            SqlParameter IdTerritorio = new SqlParameter("@IdTerritorio", SqlDbType.Int);
            IdTerritorio.Value = pKonectado.TerritorioActual.Codigo;
            listaParametros.Add(IdTerritorio);

            SqlParameter Cod_CiudadResidencia = new SqlParameter("@Cod_CiudadResidencia", SqlDbType.Int);
            Cod_CiudadResidencia.Value = 0;
            listaParametros.Add(Cod_CiudadResidencia);

            try
            {
                //Actualizar
                ejecutarSPScalar("[Maestro].[spActKonectado]", Conexiones.CN, listaParametros);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite actualizar la contraseña de un konectado en la tabla de Konectados
        /// </summary>
        /// <param name="pKonectado"></param>
        public void ActualizarContraseniaKonectado(Modelo.Konectado pKonectado)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();
            try
            {
                //Codigo Operador 
                SqlParameter cod_operador = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                cod_operador.Value = pKonectado.Codigo;
                listaParametros.Add(cod_operador);

                //Estatus del Beneficio para el konectado
                SqlParameter contrasenia = new SqlParameter("@Contrasenia", SqlDbType.VarChar);
                contrasenia.Value = pKonectado.DatosSeguridad.Contrasenia;
                listaParametros.Add(contrasenia);

                //Actualizar
                ejecutarSPScalar("[Maestro].[spActContraseniaKonectado]", Conexiones.CN, listaParametros);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


        }
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite la pregunta y respuesta secreta de un konectado en la tabla de Konectados
        /// </summary>
        /// <param name="pKonectado"></param>
        /// <returns></returns>
        public void InsertarPreguntaRespuestaKonectado(List<Modelo.RespuestaSecreta> pRespuestas, long pCodKonectado)
        {
            //@ bigint, @Cod_Pregunta int, @Respuesta Varchar(300)
            List<SqlParameter> listaParametros;
            if (pRespuestas != null)
            {
                foreach (RespuestaSecreta respSecreta in pRespuestas)
                {
                    listaParametros = new List<SqlParameter>();
                    try
                    {
                        //Codigo Konectado 
                        SqlParameter cod_konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                        cod_konectado.Value = pCodKonectado;
                        listaParametros.Add(cod_konectado);

                        //Codigo PreguntaSecreta del konectado
                        SqlParameter preguntaSecreta = new SqlParameter("@Cod_Pregunta", SqlDbType.Int);
                        preguntaSecreta.Value = respSecreta.CodPregunta;
                        listaParametros.Add(preguntaSecreta);

                        //RespuestaSecreta del konectado
                        SqlParameter respuestaSecreta = new SqlParameter("@Respuesta", SqlDbType.VarChar);
                        respuestaSecreta.Value = respSecreta.Respuesta;
                        listaParametros.Add(respuestaSecreta);

                        //Actualizar
                        ejecutarSPScalar("[Maestro].[spInsPreguntaKonectados]", Conexiones.CN, listaParametros);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Descripción: Obtiene las preguntas secretas disponibles
        /// </summary>
        /// <returns></returns>
        public List<CodigoDescripcion> ObtenerPreguntasSecretas()
        {
            List<CodigoDescripcion> mPreguntas = new List<CodigoDescripcion>();
            string consulta = "Select [Cod_Pregunta], [Descripcion_Pregunta] from [Maestro].[fnObtPreguntas]()";
            DataSet ds = ejecutarConsultaOFuncion(consulta, new List<SqlParameter>(), "Preguntas", Conexiones.CN);
            foreach (DataRow dr in ds.Tables["Preguntas"].Rows)
            {
                mPreguntas.Add(new CodigoDescripcion()
                {
                    Codigo = long.Parse(dr["Cod_Pregunta"].ToString()),
                    Descripcion = dr["Descripcion_Pregunta"].ToString()
                });
            }
            return mPreguntas;
        }
        /// <summary>
        /// @Author: Ervin La Rosa
        /// @Description: Metodo para obtener la lista de paises disponibles para Ciudad Konecta
        /// </summary>
        /// <returns></returns>
        public List<Pais> ObtenerUbicacionesDisponibles()
        {
            List<Pais> ubicaciones = new List<Pais>();
            SqlParameter idPais = new SqlParameter("@IdPais", SqlDbType.Int);
            idPais.Value = 0;

            SqlConnection conexion = new SqlConnection(Conexiones.CN);
            SqlCommand command = new SqlCommand("[Maestro].[spSelSubdivisionxCiudadKonecta]", conexion);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(idPais);

            try
            {
                conexion.Open();
                SqlDataAdapter consultarADP = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                consultarADP.Fill(ds, "Ubicaciones");

                foreach (DataRow dr in ds.Tables["Ubicaciones"].Rows)
                {
                    Pais nuevaUbicacion = new Pais()
                    {

                        Codigo = int.Parse(dr["Cod_Pais"].ToString()),
                        Descripcion = dr["Des_Pais"].ToString(),
                        Estados = new List<Estados>()
                    };
                    nuevaUbicacion.Estados.Add(new Estados()
                    {
                        Codigo = int.Parse(dr["IdDivisionTerritorial"].ToString()),
                        Descripcion = dr["Des_DivisionTerritorial"].ToString(),
                        Ciudades = new List<Ciudad>()
                    });
                    nuevaUbicacion.Estados.First().Ciudades.Add(new Ciudad()
                    {
                        Codigo = long.Parse(dr["IdSubDivision"].ToString()),
                        Descripcion = dr["Des_SubDivisionTerritorial"].ToString(),
                        Latitud = double.Parse(dr["CoordX"].ToString()),
                        Longitud = double.Parse(dr["CoordY"].ToString())
                    });
                    if (ubicaciones.Exists(x => x.Codigo == nuevaUbicacion.Codigo))
                    {
                        if (ubicaciones.Find(x => x.Codigo == nuevaUbicacion.Codigo)
                            .Estados.Exists(y => y.Codigo == nuevaUbicacion.Estados.First().Codigo))
                        {
                            if (!ubicaciones.Find(x => x.Codigo == nuevaUbicacion.Codigo)
                            .Estados.Find(y => y.Codigo == nuevaUbicacion.Estados.First().Codigo)
                            .Ciudades.Exists(z => z.Codigo == nuevaUbicacion.Estados.First().Ciudades.First().Codigo))
                            {
                                ubicaciones.Find(x => x.Codigo == nuevaUbicacion.Codigo)
                            .Estados.Find(y => y.Codigo == nuevaUbicacion.Estados.First().Codigo)
                            .Ciudades.Add(nuevaUbicacion.Estados.First().Ciudades.First());
                            }
                        }
                        else
                        {
                            ubicaciones.Find(x => x.Codigo == nuevaUbicacion.Codigo)
                            .Estados.Add(nuevaUbicacion.Estados.First());
                        }
                    } else
                    {
                        ubicaciones.Add(nuevaUbicacion);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conexion.Close();
            }
            return ubicaciones;
        }

        /// <summary>
        /// Author: Ervin La Rosa
        /// Description: Obtiene el territorio con el id especificado o todos si pasa pTerritorioID = 0, puedes obtener los territorios activos o todos
        /// </summary>
        /// <param name="pTerritorioID"></param>
        /// <param name="pIndActivos"></param>
        /// <returns></returns>
        public List<CodigoDescripcion> obtenerTerritorio(int pTerritorioID, bool pIndActivos)
        {
            List<CodigoDescripcion> territorios = new List<CodigoDescripcion>();
            List<SqlParameter> parametros = new List<SqlParameter>();
            SqlParameter territorioID = new SqlParameter("@Idterritorio", SqlDbType.Int);
            territorioID.Value = pTerritorioID;
            parametros.Add(territorioID);

            try
            {
                DataSet ds = ejecutarConsultaOFuncion("execute [Maestro].[spSelTerritorio] @Idterritorio", parametros, "Territorios", Conexiones.CN);

                foreach (DataRow dr in ds.Tables["Territorios"].Rows)
                {

                    CodigoDescripcion territorio = new CodigoDescripcion()
                    {
                        Codigo = long.Parse(dr["IdTerritorio"].ToString()),
                        Descripcion = dr["Des_Territorio"].ToString()
                    };
                    if (!pIndActivos) {
                        if (!territorios.Exists(x => x.Codigo == territorio.Codigo))
                            territorios.Add(territorio);

                    }
                    else if (pIndActivos && bool.Parse(dr["IndActivo"].ToString()))
                    {
                        if (!territorios.Exists(x => x.Codigo == territorio.Codigo))
                            territorios.Add(territorio);
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return territorios;
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza las preguntas y respuestas secretas del konectado
        /// </summary>
        /// <param name="pKonectado"></param>
        /// <returns></returns>
        public bool ActualizarPreguntaRespuestaKonectado(Modelo.Konectado pKonectado)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();
            try
            {
                //Codigo Operador 
                SqlParameter cod_operador = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                cod_operador.Value = pKonectado.Codigo;
                listaParametros.Add(cod_operador);

                //PreguntaSecreta1 del konectado
                SqlParameter preguntaSecreta1 = new SqlParameter("@Cod_Pregunta1", SqlDbType.Int);
                preguntaSecreta1.Value = pKonectado.DatosSeguridad.PreguntaSecreta.First().CodPregunta;
                listaParametros.Add(preguntaSecreta1);

                //PreguntaSecreta2 del konectado
                SqlParameter preguntaSecreta2 = new SqlParameter("@Cod_Pregunta2", SqlDbType.Int);
                preguntaSecreta2.Value = (pKonectado.DatosSeguridad.PreguntaSecreta.ElementAt(1)).CodPregunta;
                listaParametros.Add(preguntaSecreta2);

                //RespuestaSecreta1 del konectado
                SqlParameter respuestaSecreta1 = new SqlParameter("@Respuesta1", SqlDbType.VarChar);
                respuestaSecreta1.Value = pKonectado.DatosSeguridad.PreguntaSecreta.First().Respuesta;
                listaParametros.Add(respuestaSecreta1);

                //RespuestaSecreta2 del konectado
                SqlParameter respuestaSecreta2 = new SqlParameter("@Respuesta2", SqlDbType.VarChar);
                respuestaSecreta2.Value = pKonectado.DatosSeguridad.PreguntaSecreta.ElementAt(1).Respuesta;
                listaParametros.Add(respuestaSecreta2);

                //Actualizar
                ejecutarSPScalar("[Maestro].[spActPreguntaRespuestaKonectado]", Conexiones.CN, listaParametros);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene un objeto konectado según su código, número de documento o correo
        /// </summary>
        /// <param name="pCod_Konectado"></param>
        /// <param name="pNumeroDocumento"></param>
        /// <param name="pCorreo"></param>
        /// <returns></returns>
        public Konecta.Modelo.Konectado ObtenerKonectado(long pCod_Konectado, string pNumeroDocumento, string pCorreo)
        {


            string consulta = "SELECT [Cod_Konectado] "
                              + " ,[Cod_PaisOrigen] "
                              + " ,[Id_Territorio] "
                              + " ,[Cod_Profesion] "
                              + " ,[Cod_Estatus] "
                              + " ,[Cod_Imagen] "
                              + " ,[Ind_PaisActualizado] "
                              + " ,[Ind_CiudadActualizado] "
                              + " ,[Ind_ProfesionActualizado] "
                              + " ,[EstadoCivil] "
                              + " ,[Ind_EstadoCivilActualizado] "
                              + " ,[NumeroDocumento] "
                              + " ,[Nombres] "
                              + " ,[Ind_NombresActualizado] "
                              + " ,[Apellidos] "
                              + " ,[Ind_ApellidosActualizado] "
                              + " ,[FechaNacimiento] "
                              + " ,[Ind_FechaNacimientoActualizado] "
                              + " ,[Sexo] "
                              + " ,[Ind_SexoActualizado] "
                              + " ,[TelefonoMovil] "
                              + " ,[Ind_TelefonoMovilActuaizado] "
                              + " ,[NumeroHijos] "
                              + " ,[Ind_NumeroHijosActualizado] "
                              + " ,[Correo] "
                              + " ,[Ind_CorreoActualizado] "
                              + " ,[Alias] "
                              + " ,[FechaIngreso]"
                              + ", [FechaUltimaActualizacion]"
                              + ", tt.[Des_Territorio]" +
                              " FROM [Maestro].[fnObtKonectado] (@Cod_Konectado, @correo, @NumeroDocumento) LEFT JOIN [Maestro].[Territorio] as tt" +
                              " on tt.[IdTerritorio] = [Id_Territorio]";



            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_Konectado.Value = pCod_Konectado;
            parametros.Add(cod_Konectado);


            SqlParameter correo = new SqlParameter("@correo", SqlDbType.VarChar);
            correo.Value = (pCorreo != null) ? pCorreo : string.Empty;
            parametros.Add(correo);

            SqlParameter numeroDocumento = new SqlParameter("@NumeroDocumento", SqlDbType.VarChar);
            numeroDocumento.Value = (pNumeroDocumento != null) ? pNumeroDocumento : string.Empty;
            parametros.Add(numeroDocumento);


            //EJECUTAR CONSULTA
            DataSet dsKonectado = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Konectado", Conexiones.CN);

            //LLENAR INFORMACIÓN DEL KONECTADO
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado();

            if (dsKonectado.Tables["Konectado"].Rows.Count > 0)
            {
                konectado = LLenarKonectado(dsKonectado.Tables["Konectado"].Rows[0]);

            }

            return konectado;

        }


        /// <summary>
        /// @Autor: Osmary
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto conectado con los Datos básicos que se llena a partir de un datarow
        /// </summary>
        /// <param name="pdr"></param>
        /// <returns></returns>
        private Modelo.Konectado LLenarDatosBasicosKonectado(DataRow pdr)
        {
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado()
            {
                //Datos básicos
                Codigo = int.Parse(pdr["Cod_konectado"].ToString()),
                NumeroDocumento = pdr["NumeroDocumento"].ToString(),
                Alias = pdr["Alias"].ToString(),
                NombreUsuario = pdr["Nombres"].ToString(),
                Apellidos = pdr["Apellidos"].ToString(),
                Correo = pdr["Correo"].ToString(),
                NroHijos = int.Parse(pdr["NumeroHijos"].ToString()),
                Sexo = char.Parse(pdr["Sexo"].ToString()),
                Telefono = pdr["TelefonoMovil"].ToString(),
                //Estado Civil
                EstadoCivil = new Modelo.EstadoCivil() { Codigo = char.Parse(pdr["EstadoCivil"].ToString()) },
                //Estatus Konecta                
                EstatusKonecta = new Modelo.CodigoDescripcion() { Codigo = int.Parse(pdr["Cod_Estatus"].ToString()) },
                //Profesion
                Profesion = new Modelo.CodigoDescripcion() { Codigo = int.Parse(pdr["Cod_Profesion"].ToString()) },
                //País de Origen
                PaisOrigen = new Modelo.CodigoDescripcion() { Codigo = int.Parse(pdr["Cod_PaisOrigen"].ToString()) },
                //Imagen del konectado
                MiImagen = new Modelo.Imagen() { Codigo = int.Parse(pdr["Cod_Imagen"].ToString()) },
                //Fecha de Ingreso
                FechaIngreso = pdr["FechaIngreso"] == System.DBNull.Value ? DateTime.MinValue : DateTime.Parse(pdr["FechaIngreso"].ToString()),
                //Fecha de Nacimiento
                FechaNacimiento = pdr["FechaNacimiento"] == System.DBNull.Value ? DateTime.MinValue : DateTime.Parse(pdr["FechaNacimiento"].ToString()),
                //Fecha de Última Actualización
                FechaUltimaActualizacion = pdr["FechaUltimaActualizacion"] == System.DBNull.Value ? DateTime.MinValue : DateTime.Parse(pdr["FechaUltimaActualizacion"].ToString())
            };


            return konectado;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto konectado con todos los datos llenos a partir de un datarow
        /// </summary>
        /// <param name="pdr"></param>
        /// <returns></returns>
        private Modelo.Konectado LLenarKonectado(DataRow pdr)
        {
            Konecta.Modelo.Konectado konectado = new Konecta.Modelo.Konectado();

            //Datos básicos
            konectado.Codigo = int.Parse(pdr["Cod_konectado"].ToString());
            konectado.NumeroDocumento = pdr["NumeroDocumento"].ToString();
            konectado.Alias = pdr["Alias"].ToString();

            konectado.NombreUsuario = pdr["Nombres"].ToString();
            konectado.NombreActualizado = bool.Parse(pdr["Ind_NombresActualizado"].ToString());

            konectado.Apellidos = pdr["Apellidos"].ToString();
            konectado.ApellidosActualizado = bool.Parse(pdr["Ind_ApellidosActualizado"].ToString());

            konectado.Correo = pdr["Correo"].ToString();
            konectado.CorreoActualizado = bool.Parse(pdr["Ind_CorreoActualizado"].ToString());

            konectado.NroHijos = int.Parse(pdr["NumeroHijos"].ToString());
            konectado.NroHijosActualizado = bool.Parse(pdr["Ind_NumeroHijosActualizado"].ToString());

            konectado.Sexo = char.Parse(pdr["Sexo"].ToString());
            konectado.SexoActualizado = bool.Parse(pdr["Ind_SexoActualizado"].ToString());

            konectado.Telefono = pdr["TelefonoMovil"].ToString();
            konectado.TelefonoActualizado = bool.Parse(pdr["Ind_TelefonoMovilActuaizado"].ToString());

            //Fecha de Ingreso
            if (pdr["FechaIngreso"] == System.DBNull.Value)
                konectado.FechaIngreso = DateTime.MinValue;
            else
                konectado.FechaIngreso = DateTime.Parse(pdr["FechaIngreso"].ToString());

            //Fecha de Nacimiento
            if (pdr["FechaNacimiento"] == System.DBNull.Value)
                konectado.FechaNacimiento = DateTime.MinValue;
            else
                konectado.FechaNacimiento = DateTime.Parse(pdr["FechaNacimiento"].ToString());
            konectado.FechaNacimientoActualizada = bool.Parse(pdr["Ind_FechaNacimientoActualizado"].ToString());



            //Fecha de Última Actualización
            if (pdr["FechaUltimaActualizacion"] == System.DBNull.Value)
                konectado.FechaUltimaActualizacion = DateTime.MinValue;
            else
                konectado.FechaUltimaActualizacion = DateTime.Parse(pdr["FechaUltimaActualizacion"].ToString());


            //Estado Civil
            konectado.EstadoCivil = new Modelo.EstadoCivil();
            konectado.EstadoCivil.Codigo = char.Parse(pdr["EstadoCivil"].ToString());
            konectado.EstadoCivilActualizado = bool.Parse(pdr["Ind_EstadoCivilActualizado"].ToString());

            //Estatus Konecta                
            konectado.EstatusKonecta = new Modelo.CodigoDescripcion();
            konectado.EstatusKonecta.Codigo = int.Parse(pdr["Cod_Estatus"].ToString());

            //Profesion
            konectado.Profesion = new Modelo.CodigoDescripcion();
            konectado.Profesion.Codigo = int.Parse(pdr["Cod_Profesion"].ToString());
            konectado.ProfesionActualizada = bool.Parse(pdr["Ind_ProfesionActualizado"].ToString());

            //País de Origen
            konectado.PaisOrigen = new Modelo.CodigoDescripcion();
            konectado.PaisOrigen.Codigo = int.Parse(pdr["Cod_PaisOrigen"].ToString());
            konectado.PaisOrigenActuaizado = bool.Parse(pdr["Ind_PaisActualizado"].ToString());

            konectado.TerritorioActual = new CodigoDescripcion()
            {
                Codigo = long.Parse(pdr["Id_Territorio"].ToString()),
                Descripcion = pdr["Des_Territorio"].ToString()
            };
            //Imagen del konectado
            konectado.MiImagen = new Modelo.Imagen();
            konectado.MiImagen.Codigo = int.Parse(pdr["Cod_Imagen"].ToString());

            return konectado;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de autenticaciones de las redes sociales registradas por un konectado
        /// </summary>
        /// <param name="pCod_Konectado"></param>
        /// <returns></returns>
        private List<Modelo.AutenticacionRS> ObtenerRedesSocialesKonectado(int pCod_Konectado)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCod_Konectado;
            parametros.Add(cod_Konectado);


            //Ejecutar Consulta
            DataSet dsAutenticaciones = ejecutarConsultaOFuncion("SELECT [Cod_Konectado], [ID_OAUTH], [RedSocial]  FROM [Maestro].[AutenticacionesRS] WHERE Cod_Konectado = @Cod_Konectado",
                                                           parametros, "AutenticacionesRS", Conexiones.CN);


            List<Modelo.AutenticacionRS> listaAutenticaciones = new List<Modelo.AutenticacionRS>();

            foreach (DataRow dr in dsAutenticaciones.Tables[0].Rows)
            {
                Modelo.AutenticacionRS autenticacion = new Modelo.AutenticacionRS();
                autenticacion.ID_OAUTH = dr["ID_OAUTH"].ToString();
                autenticacion.RedSocial = dr["RedSocial"].ToString();
                listaAutenticaciones.Add(autenticacion);
            }

            return listaAutenticaciones;
        }

        //PARA APLICACIONES SATELITES
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtienen una lista d elos beneficios que tiene asignado el konectado, está configurado para ser utilizado por las aplicaciones satélites
        /// </summary>
        /// <param name="pCod_Konectado"></param>
        /// <param name="pCod_Empresa"></param>
        /// <param name="pCodigoMedioDifusion"></param>
        /// <returns></returns>
        public List<Modelo.BeneficioKonectado> ObtenerBeneficiosKonectado(long pCod_Konectado, int pCod_Empresa, int pCodigoMedioDifusion)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCod_Konectado;
            parametros.Add(cod_Konectado);


            //Empresa donde se va a promocionar el Beneficio
            SqlParameter cod_Empresa = new SqlParameter();
            cod_Empresa.ParameterName = "@Cod_Empresa";
            cod_Empresa.Value = pCod_Empresa;
            parametros.Add(cod_Empresa);

            //Parámetro @Cod_Konectado
            SqlParameter cod_MedioDif = new SqlParameter();
            cod_MedioDif.ParameterName = "@MedioDifusionConsulta";
            cod_MedioDif.Value = pCodigoMedioDifusion;
            parametros.Add(cod_MedioDif);

            DataSet dsBeneficios = ejecutarConsultaOFuncion("SELECT [Cod_BeneficioKonectado], [Cod_Estatus], [CodigoBarra], [Cod_Empresa], [Des_Empresa], [Des_Contenido], [Des_Beneficio], [FechaVencimiento], [FechaEvento], [Cod_TipoBeneficio],[MaximoIntentos],[CantidadKonects],[NumeroIntentos],[Cod_Beneficio],[Cod_Categoria],[CompraDisponible]  FROM [Transaccion].[fnObtBeneficiosActivosKonectado] (@Cod_Konectado, @Cod_Empresa, @MedioDifusionConsulta)",
                                                           parametros, "Beneficios", Conexiones.CN);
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
                beneficioKonectado.Beneficio.MaximosIntentos = int.Parse(dr["MaximoIntentos"].ToString());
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
                beneficioKonectado.Beneficio.Categoria = (dr["Cod_Categoria"].ToString() != string.Empty) ? int.Parse(dr["Cod_Categoria"].ToString()) : 0;
                beneficioKonectado.Beneficio.CompraDisponible = (int.Parse(dr["CompraDisponible"].ToString()) != 0) ? true : false; //bool.Parse(dr["CompraDisponible"].ToString()) : false;
                listaBeneficios.Add(beneficioKonectado);

            }


            return listaBeneficios;

        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene el siguiente registro a asignar por un beneficio
        /// </summary>
        /// <param name="pCodbeneficio"></param>
        /// <returns></returns>
        public Modelo.BeneficioKonectado ObtenerBeneficiosKonectadoxAsignar(long pCodbeneficio)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_beneficio
            SqlParameter cod_beneficio = new SqlParameter();
            cod_beneficio.ParameterName = "@Cod_beneficio";
            cod_beneficio.Value = pCodbeneficio;
            parametros.Add(cod_beneficio);

            DataSet dsBeneficio = ejecutarConsultaOFuncion("SELECT [Cod_BeneficioKonectado], [CodigoBarra], [Cod_Empresa], [Des_Empresa], [Des_Contenido], [Des_Beneficio], [FechaInicio], [FechaVencimiento], [FechaEvento]"
                                                            + ", [Cod_TipoBeneficio], [NumeroIntentos], [CantidadKonects], [Cod_Estatus], [NumeroIntentos], [Cod_Beneficio]"
                                                            + " FROM [Transaccion].[fnObtSiguienteBeneficioKonectadoPost] (@Cod_Beneficio)",
                                                           parametros, "Beneficios", Conexiones.CN);


            if (dsBeneficio.Tables["Beneficios"].Rows.Count > 0)
            {
                Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado()
                {
                    Codigo = int.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["Cod_BeneficioKonectado"].ToString()),
                    Estatus = new Modelo.Estatus() { Codigo = long.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["Cod_Estatus"].ToString()) },
                    Beneficio = new Modelo.Beneficio()
                    {
                        Empresa = new Modelo.Empresa() { Codigo = int.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["Cod_Empresa"].ToString()), Descripcion = dsBeneficio.Tables["Beneficios"].Rows[0]["Des_Empresa"].ToString() },
                        MaximosIntentos = int.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["NumeroIntentos"].ToString()),
                        TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = long.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["Cod_TipoBeneficio"].ToString()) },
                        Descripcion = dsBeneficio.Tables["Beneficios"].Rows[0]["Des_Beneficio"].ToString(),
                        FechaVencimiento = DateTime.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["FechaVencimiento"].ToString()),
                        FechaEvento = ((dsBeneficio.Tables["Beneficios"].Rows[0]["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["FechaEvento"].ToString()) : new DateTime()),
                    },
                    CodigoBarra = dsBeneficio.Tables["Beneficios"].Rows[0]["CodigoBarra"].ToString(),
                    IntentosRestantes = int.Parse(dsBeneficio.Tables["Beneficios"].Rows[0]["NumeroIntentos"].ToString())
                };
                return beneficioKonectado;
            }

            return null;

        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de beneficios de un konectado sin filtrar el medio de difusión
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.BeneficioKonectado> ObtenerBeneficiosKonectadoSinMedio(long pCodKonectado, int pCodEmpresa)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCodKonectado;
            parametros.Add(cod_Konectado);


            //Empresa donde se va a promocionar el Beneficio
            SqlParameter cod_Empresa = new SqlParameter();
            cod_Empresa.ParameterName = "@Cod_Empresa";
            cod_Empresa.Value = pCodEmpresa;
            parametros.Add(cod_Empresa);


            DataSet dsBeneficios = ejecutarConsultaOFuncion("SELECT [Cod_BeneficioKonectado], [Cod_Estatus], [CodigoBarra], [Des_Empresa], [Des_Contenido], [Des_Beneficio], [FechaInicio], [FechaVencimiento], [FechaEvento], [Cod_TipoBeneficio],[MaximoIntentos],[CantidadKonects],[NumeroIntentos],[Cod_Beneficio]  FROM [Transaccion].[fnObtBeneficiosActivosKonectadoTodosMedios] (@Cod_Konectado, @Cod_Empresa)",
                                                           parametros, "Beneficios", Conexiones.CN);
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
                beneficioKonectado.Beneficio.Empresa.Descripcion = dr["Des_Empresa"].ToString();
                beneficioKonectado.Beneficio.MaximosIntentos = int.Parse(dr["MaximoIntentos"].ToString());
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


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza los datos de un beneficio konectado en la tabla de Beneficios Konectados
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pBeneficioKonectado"></param>
        public void ActualizarBeneficioKonectado(int pCodKonectado, Modelo.BeneficioKonectado pBeneficioKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Identity 
            SqlParameter cod_BeneficioKonectado = new SqlParameter("@Cod_BeneficioKonectado", SqlDbType.BigInt);
            cod_BeneficioKonectado.Value = pBeneficioKonectado.Codigo;
            listaParametros.Add(cod_BeneficioKonectado);

            //Beneficio
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pBeneficioKonectado.Beneficio.Codigo;
            listaParametros.Add(cod_Beneficio);

            //Konectado
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_Konectado.Value = pCodKonectado;
            listaParametros.Add(cod_Konectado);


            //Estatus del Beneficio para el konectado
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pBeneficioKonectado.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //Indicador de si aplicó al beneficio
            SqlParameter ind_Aplicado = new SqlParameter("@Ind_Aplicado", SqlDbType.Bit);
            ind_Aplicado.Value = pBeneficioKonectado.Aplicado;
            listaParametros.Add(ind_Aplicado);

            //Fecha en que aplicó el beneficio
            SqlParameter fechaAplicado = new SqlParameter("@FechaAplicado", SqlDbType.DateTime);
            fechaAplicado.Value = pBeneficioKonectado.FechaAplicado;
            listaParametros.Add(fechaAplicado);

            SqlParameter nIntentos = new SqlParameter("@NumIntentos", SqlDbType.Int);
            nIntentos.Value = pBeneficioKonectado.IntentosRestantes;
            listaParametros.Add(nIntentos);

            SqlParameter sBarra = new SqlParameter("@CodigoBarra", SqlDbType.VarChar);
            sBarra.Value = pBeneficioKonectado.CodigoBarra;
            listaParametros.Add(sBarra);

            ejecutarSPScalar("[Transaccion].[ActBeneficioKonectado]", Conexiones.CN, listaParametros);
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Asigna un beneficio a un konectado para los tipos post asignación
        /// </summary>
        /// <param name="pNumeroDocumento"></param>
        /// <param name="pCodBeneficioKonectado"></param>
        public void ActualizarBeneficioKonectadoPostAsignacion(long pCodigoKonectado, long pCodBeneficioKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Identity 
            SqlParameter cod_BeneficioKonectado = new SqlParameter("@Cod_BeneficioKonectado", SqlDbType.BigInt);
            cod_BeneficioKonectado.Value = pCodBeneficioKonectado;
            listaParametros.Add(cod_BeneficioKonectado);

            //Konectado
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_Konectado.Value = pCodigoKonectado;
            listaParametros.Add(cod_Konectado);

            ejecutarSPScalar("[Transaccion].[ActAsignarkonectadoBeneficioKonectado]", Conexiones.CN, listaParametros);
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza el estatus de un beneficio konectado en la tabla beneficioskonectados
        /// </summary>
        /// <param name="pBeneficioKonectado"></param>
        public void ActualizarEstatusBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Identity 
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_BeneficioKonectado", SqlDbType.BigInt);
            cod_Beneficio.Value = pBeneficioKonectado.Codigo;
            listaParametros.Add(cod_Beneficio);

            //Estatus del Beneficio para el konectado
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pBeneficioKonectado.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            ejecutarSPScalar("[Transaccion].[ActEstatusBeneficioKonectado]", Conexiones.CN, listaParametros);
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Marca un beneficio konectado como aplicado en la tabla de beneficios konectados
        /// </summary>
        /// <param name="pBeneficioKonectado"></param>
        public void ActualizarBeneficioAplicadoKonectado(Modelo.BeneficioKonectado pBeneficioKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Identity 
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_BeneficioKonectado", SqlDbType.BigInt);
            cod_Beneficio.Value = pBeneficioKonectado.Codigo;
            listaParametros.Add(cod_Beneficio);

            ejecutarSPScalar("[Transaccion].[ActBeneficioAplicadoKonectado]", Conexiones.CN, listaParametros);
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 04-05-2016
        /// @Descripción: Obtiene la información de Compra de una beneficio por medio de su codigo
        /// </summary>
        /// <param name="pBeneficioKonectado"></param>
        public List<Modelo.InformacionVenta> ObtenerDatosCompraBeneficio(long pCodigoBeneficio)
        {
            List<Modelo.InformacionVenta> mList = new List<Modelo.InformacionVenta>();
            String consulta = "SELECT [CodBeneficio], [CodigoTipoEntrada] ,[NombreEntrada] ,[Cantidad] ,[Precio] ,[Comision] FROM [Transaccion].[fnObtInformacionVentaBeneficio](@CodigoBeneficio)";
            List<SqlParameter> listParametros = new List<SqlParameter>();
            SqlParameter Cod_Beneficio = new SqlParameter("@CodigoBeneficio", SqlDbType.BigInt);
            Cod_Beneficio.Value = pCodigoBeneficio;
            listParametros.Add(Cod_Beneficio);
            DataSet ds = ejecutarConsultaOFuncion(consulta, listParametros, "informacionVentaBeneficio", Conexiones.CN);
            Modelo.InformacionVenta infoVenta;
            foreach (DataRow dr in ds.Tables["informacionVentaBeneficio"].Rows)
            {
                infoVenta = new Modelo.InformacionVenta()
                {
                    CodBeneficio = long.Parse(dr["CodBeneficio"].ToString()),
                    Cantidad = int.Parse(dr["Cantidad"].ToString()),
                    CodigoEntrada = long.Parse(dr["CodigoTipoEntrada"].ToString()),
                    DescripcionEntrada = dr["NombreEntrada"].ToString(),
                    Precio = long.Parse(dr["Precio"].ToString())
                };
                mList.Add(infoVenta);
            }
            return (mList.Count > 0) ? mList : null;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve los datos de seguridad de acceso de un konectado
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectado(long pCodKonectado)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCodKonectado;
            parametros.Add(cod_Konectado);
            string consulta = "SELECT [Cod_Konectado], [Cod_Pregunta], [Des_Pregunta] ,[Contrasenia] FROM [Maestro].[fnObtDatosSeguridadKonectado] (@Cod_Konectado)";

            DataSet dsdDatosSeguridad = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "SeguridadKonectado", Conexiones.CN);
            Konecta.Modelo.SeguridadKonectado datosSeguridad = new Modelo.SeguridadKonectado();

            if (dsdDatosSeguridad.Tables["SeguridadKonectado"].Rows.Count > 0)
            {
                datosSeguridad.Contrasenia = dsdDatosSeguridad.Tables["SeguridadKonectado"].Rows[0]["Contrasenia"].ToString();
                datosSeguridad.PreguntaSecreta = new List<RespuestaSecreta>();
                foreach (DataRow dr in dsdDatosSeguridad.Tables["SeguridadKonectado"].Rows)
                {
                    datosSeguridad.PreguntaSecreta.Add(new RespuestaSecreta()
                    {
                        CodPregunta = (dr["Cod_Pregunta"].ToString() != string.Empty) ? long.Parse(dr["Cod_Pregunta"].ToString()) : 0,
                        DesPregunta = dr["Des_Pregunta"].ToString(),
                    });
                }
            }
            return datosSeguridad;
        }


        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve los datos de seguridad de acceso de un konectado temporal
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public Modelo.SeguridadKonectado ObtenerDatosSeguridadKonectadoTemporal(long pCodKonectado)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCodKonectado;
            parametros.Add(cod_Konectado);

            DataSet dsdDatosSeguridad = ejecutarConsultaOFuncion("SELECT [Cod_TMPKonectado] ,[Contrasenia] FROM [Maestro].[KonectadosTMP] WHERE [Cod_TMPKonectado] = @Cod_Konectado",
                                                           parametros, "DatosSeguridad", Conexiones.CN);
            Konecta.Modelo.SeguridadKonectado datosSeguridad = new Modelo.SeguridadKonectado();

            if (dsdDatosSeguridad.Tables["DatosSeguridad"].Rows.Count > 0)
            {
                datosSeguridad.Contrasenia = dsdDatosSeguridad.Tables["DatosSeguridad"].Rows[0]["Contrasenia"].ToString();
            }
            return datosSeguridad;

        }
        /// <summary>
        /// Author: Ervin La Rosa
        /// </summary>
        /// <param name="pCorreo"></param>
        /// <param name="pCodPregunta"></param>
        /// <param name="pValorRespuesta"></param>
        /// <returns></returns>
        public bool ValidarRespuestaSecretaKonectado(long pCodKonectado, int pCodPregunta, string pValorRespuesta)
        {
            try
            {

                string Consulta = "Select [Maestro].[fnObtRespuesta](@Cod_Konectado, @Cod_Pregunta)";
                List<SqlParameter> parametros = new List<SqlParameter>();

                //Parámetro @Cod_Konectado
                SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.VarChar);
                cod_Konectado.Value = pCodKonectado;
                parametros.Add(cod_Konectado);

                SqlParameter cod_Pregunta = new SqlParameter("@Cod_Pregunta", SqlDbType.Int);
                cod_Pregunta.Value = pCodPregunta;
                parametros.Add(cod_Pregunta);

                SqlCommand command = new SqlCommand(Consulta, new SqlConnection(Conexiones.CN));
                command.CommandType = CommandType.Text;

                foreach (SqlParameter parametro in parametros)
                {
                    command.Parameters.Add(parametro);
                }
                string respuesta = string.Empty;
                try
                {
                    command.Connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            respuesta = reader.GetString(0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    command.Connection.Close();
                }

                //string respuesta = ejecutarSPScalar("[Maestro].[fnObtRespuesta]", Conexiones.CN, parametros);

                return pValorRespuesta.Equals(respuesta);


            }
            catch (Exception)
            {
                throw;
            }


            //      [Maestro].[fnObtRespuesta]
        }

        #endregion Konectado



        #region Reglas



        string ObtenerConsultaRegla(long pCodRegla)
        {
            string consulta = string.Empty;



            return consulta;
        }

        public List<String> ObtenerNombresMaestros()
        {

            List<String> listado = new List<String>();
            String pNombreTabla = "";

            string consulta = "SELECT [TABLE_NAME] FROM Information_Schema.Tables WHERE table_schema = 'Maestro' order by [TABLE_NAME] asc ";

            listado = ejecutarConsultaMaestros(consulta, pNombreTabla, Conexiones.CN);



            return listado;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto regla
        /// </summary>
        /// <param name="pCodRegla"></param>
        /// <returns></returns>
        public Konecta.Modelo.Regla ObtenerRegla(long pCodRegla)
        {

            string consulta = "SELECT [Cod_Regla]"
                                + ", [Cod_Operador]"
                                + ", [Fecha]"
                                + ", [Des_Regla]"
                                + " FROM [Maestro].[Reglas]"
                                + "  WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodRegla != 0)
            {
                consulta += " AND Cod_Regla = @Cod_Regla";
                SqlParameter cod_Contenido = new SqlParameter();
                cod_Contenido.ParameterName = "@Cod_Regla";
                cod_Contenido.Value = pCodRegla;
                parametros.Add(cod_Contenido);
            }


            //EJECUTAR CONSULTA
            DataSet dsRegla = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Regla", Conexiones.CN);
            Modelo.Regla regla = new Modelo.Regla();

            if (dsRegla.Tables["Regla"].Rows.Count > 0)
            {
                regla.Codigo = int.Parse(dsRegla.Tables["Regla"].Rows[0]["Cod_Regla"].ToString());
                regla.Descripcion = dsRegla.Tables["Regla"].Rows[0]["Des_Regla"].ToString();
                regla.Fecha = DateTime.Parse(dsRegla.Tables["Regla"].Rows[0]["Fecha"].ToString());
                //Operador 
                regla.Operador = new Modelo.Usuario();
                regla.Operador.Codigo = int.Parse(dsRegla.Tables["Regla"].Rows[0]["Cod_Operador"].ToString());
            }
            return regla;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve los filtros asociados a una regla
        /// </summary>
        /// <param name="pCodRegla"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Filtro> ObtenerFiltrosRegla(long pCodRegla)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Regla
            SqlParameter cod_Regla = new SqlParameter();
            cod_Regla.ParameterName = "@Cod_Regla";
            cod_Regla.Value = pCodRegla;
            parametros.Add(cod_Regla);

            DataSet dsFiltros = ejecutarConsultaOFuncion("SELECT [Cod_FiltroRegla], [Cod_Regla] ,[ValorInicial] ,[Condicion] ,[ValorFinal] ,[Des_FiltroRegla] ,[Cod_CampoFiltroRegla] ,[Campo] ,[Tabla]  FROM [Transaccion].[fnObtFiltrosRegla] (@Cod_Regla)",
                                                           parametros, "Filtros", Conexiones.CN);
            List<Konecta.Modelo.Filtro> listaFiltros = new List<Modelo.Filtro>();
            string consulta = "SELECT ";

            foreach (DataRow dr in dsFiltros.Tables["Filtros"].Rows)
            {
                Modelo.Filtro filtro = new Modelo.Filtro();
                filtro.Cod_FiltroRegla = int.Parse(dr["Cod_FiltroRegla"].ToString());
                filtro.Campo = new Modelo.CampoFiltro();
                filtro.Campo.Cod_CampoFiltroReglas = int.Parse(dr["Cod_CampoFiltroRegla"].ToString());
                filtro.Campo.Campo = dr["Campo"].ToString();
                filtro.Campo.Tabla = dr["Tabla"].ToString();
                filtro.Condicion = dr["Condicion"].ToString();
                filtro.ValorInicial = dr["ValorInicial"].ToString();
                filtro.ValorFinal = dr["ValorFinal"].ToString();
                filtro.Des_FiltroRegla = dr["Des_FiltroRegla"].ToString();
                consulta += " ";


                listaFiltros.Add(filtro);

            }

            return listaFiltros;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un nuevo registro en la tabla Reglas
        /// </summary>
        /// <param name="pRegla"></param>
        /// <returns></returns>
        public long InsertarRegla(Modelo.Regla pRegla)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_Operador
            SqlParameter cod_OperadorContacto = new SqlParameter("@Cod_Operador", SqlDbType.BigInt);
            cod_OperadorContacto.Value = pRegla.Operador.Codigo;
            listaParametros.Add(cod_OperadorContacto);

            //Cod_Empresa
            SqlParameter des_Empresa = new SqlParameter("@Des_Regla", SqlDbType.VarChar);
            des_Empresa.Value = pRegla.Descripcion;
            listaParametros.Add(des_Empresa);

            //Insertar
            pRegla.Codigo = ejecutarSPScalar("[Maestro].[spInsRegla]", Conexiones.CN, listaParametros);

            if (pRegla.Codigo > 0)
            {
                //Insertar filtros de la regla
                listaParametros = new List<SqlParameter>();
                foreach (Modelo.Filtro filtro in pRegla.Filtros)
                {
                    //@codregla
                    SqlParameter codRegla = new SqlParameter("@Cod_Regla", SqlDbType.Int);
                    codRegla.Value = pRegla.Codigo;
                    listaParametros.Add(codRegla);

                    SqlParameter codCampoFiltro = new SqlParameter("@Cod_CampoFiltroRegla", SqlDbType.Int);
                    codCampoFiltro.Value = filtro.Campo.Cod_CampoFiltroReglas;
                    listaParametros.Add(codCampoFiltro);

                    SqlParameter valorInicial = new SqlParameter("@ValorInicial", SqlDbType.VarChar);
                    valorInicial.Value = filtro.ValorInicial;
                    listaParametros.Add(valorInicial);

                    SqlParameter condicion = new SqlParameter("@Condicion", SqlDbType.VarChar);
                    condicion.Value = filtro.Condicion;
                    listaParametros.Add(condicion);

                    SqlParameter valorFinal = new SqlParameter("@ValorFinal", SqlDbType.VarChar);
                    valorFinal.Value = filtro.ValorFinal;
                    listaParametros.Add(valorFinal);

                    SqlParameter desFiltro = new SqlParameter("@Des_FiltroRegla", SqlDbType.VarChar);
                    desFiltro.Value = filtro.Des_FiltroRegla;
                    listaParametros.Add(desFiltro);

                    ejecutarSPScalar("[Maestro].[spInsFiltroRegla]", Conexiones.CN, listaParametros);

                }
            }
            return pRegla.Codigo;
        }
        #endregion Reglas



        #region Diccionarios

        /// <summary>
        /// Obtiene una lista de productos del diccionario de productos
        /// </summary>
        /// <param name="pCodDiccionarioProducto"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRelacionado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.DiccionarioProducto> ObtenerDiccionarioProducto(int pCodDiccionarioProducto, int pCodEmpresa, bool? pRelacionado)
        {

            string consulta = "SELECT [Cod_DiccionarioProducto]"
                                + ", [Cod_ProductoKonecta]"
                                + ", [Cod_Empresa]"
                                + ", [Cod_ProductoEmpresa]"
                                + ", [Cod_MarcaEmpresa]"
                                + ", [Cod_CategoriaEmpresa]"
                                + ", [Des_ProductoEmpresa]"
                                + ", [ReferenciaEmpresa]"
                                + " FROM [Transaccion].[DiccionarioProductos]"
                                + "  WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodDiccionarioProducto != 0)
            {
                consulta += " AND Cod_DiccionarioProducto = @Cod_DiccionarioProducto";
                SqlParameter cod_DiccionarioProducto = new SqlParameter();
                cod_DiccionarioProducto.ParameterName = "@Cod_DiccionarioProducto";
                cod_DiccionarioProducto.Value = pCodDiccionarioProducto;
                parametros.Add(cod_DiccionarioProducto);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pRelacionado != null)
            {
                consulta += " AND Cod_ProductoKonecta IS " + (pRelacionado == true ? " NOT NULL" : " NULL");
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "DiccionarioProductos", Conexiones.CN_Bandeja);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.DiccionarioProducto> listaDiccionario = new List<Modelo.DiccionarioProducto>();

            foreach (DataRow dr in dsDiccionario.Tables["DiccionarioProductos"].Rows)
            {

                Konecta.Modelo.DiccionarioProducto diccionario = new Modelo.DiccionarioProducto();
                diccionario.Codigo = long.Parse(dr["Cod_DiccionarioProducto"].ToString());
                diccionario.CodigoKonecta = dr["Cod_ProductoKonecta"] == DBNull.Value ? 0 : long.Parse(dr["Cod_ProductoKonecta"].ToString());
                diccionario.CodigoEmpresa = dr["Cod_ProductoEmpresa"].ToString();
                diccionario.DescripcionEmpresa = dr["Des_ProductoEmpresa"].ToString();
                diccionario.Empresa = new Modelo.Empresa();
                diccionario.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());
                diccionario.CodigoMarcaEmpresa = dr["Cod_MarcaEmpresa"].ToString();
                diccionario.CodigoCategoriaEmpresa = dr["Cod_CategoriaEmpresa"].ToString();
                diccionario.ReferenciaEmpresa = dr["ReferenciaEmpresa"].ToString();
                listaDiccionario.Add(diccionario);
            }

            return listaDiccionario;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de las categorias en el diccionario de categorías
        /// </summary>
        /// <param name="pCodDiccionarioCategoria"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRelacionado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Diccionario> ObtenerDiccionarioCategoria(int pCodDiccionarioCategoria, int pCodEmpresa, bool? pRelacionado)
        {


            string consulta = "SELECT [Cod_DiccionarioCategoria]"
                                + ", [Cod_CategoriaKonecta]"
                                + ", [Cod_CategoriaEmpresa]"
                                + ", [Cod_Empresa]"
                                + ", [Des_CategoriaEmpresa]"
                                + " FROM [Transaccion].[DiccionarioCategorias]"
                                + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodDiccionarioCategoria != 0)
            {
                consulta += " AND Cod_DiccionarioCategoria = @Cod_DiccionarioCategoria";
                SqlParameter cod_DiccionarioCategoria = new SqlParameter();
                cod_DiccionarioCategoria.ParameterName = "@Cod_DiccionarioCategoria";
                cod_DiccionarioCategoria.Value = pCodDiccionarioCategoria;
                parametros.Add(cod_DiccionarioCategoria);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pRelacionado != null)
            {
                consulta += " AND [Cod_CategoriaKonecta] IS " + (pRelacionado == true ? " NOT NULL" : " NULL");
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "DiccionarioCategorias", Conexiones.CN_Bandeja);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.Diccionario> listaDiccionario = new List<Modelo.Diccionario>();

            foreach (DataRow dr in dsDiccionario.Tables["DiccionarioCategorias"].Rows)
            {

                Konecta.Modelo.Diccionario diccionario = new Modelo.Diccionario();
                diccionario.Codigo = long.Parse(dr["Cod_DiccionarioCategoria"].ToString());
                diccionario.CodigoKonecta = dr["Cod_CategoriaKonecta"] == DBNull.Value ? 0 : long.Parse(dr["Cod_CategoriaKonecta"].ToString());
                diccionario.CodigoEmpresa = dr["Cod_CategoriaEmpresa"].ToString();
                diccionario.DescripcionEmpresa = dr["Des_CategoriaEmpresa"].ToString();
                diccionario.Empresa = new Modelo.Empresa();
                diccionario.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                listaDiccionario.Add(diccionario);
            }

            return listaDiccionario;

        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de marcas del diccionario de marcas
        /// </summary>
        /// <param name="pCodDiccionarioMarca"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRelacionado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Diccionario> ObtenerDiccionarioMarca(int pCodDiccionarioMarca, int pCodEmpresa, bool? pRelacionado)
        {


            string consulta = "SELECT [Cod_DiccionarioMarca]"
                                + ", [Cod_MarcaKonecta]"
                                + ", [Cod_MarcaEmpresa]"
                                + ", [Cod_Empresa]"
                                + ", [Des_MarcaEmpresa]"
                                + " FROM [Transaccion].[DiccionarioMarcas]"
                                + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodDiccionarioMarca != 0)
            {
                consulta += " AND Cod_DiccionarioMarca = @Cod_DiccionarioMarca";
                SqlParameter cod_DiccionarioMarca = new SqlParameter();
                cod_DiccionarioMarca.ParameterName = "@Cod_DiccionarioMarca";
                cod_DiccionarioMarca.Value = pCodDiccionarioMarca;
                parametros.Add(cod_DiccionarioMarca);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pRelacionado != null)
            {
                consulta += " AND [Cod_MarcaKonecta] IS " + (pRelacionado == true ? " NOT NULL" : " NULL");
            }

            consulta += " ORDER BY  Des_MarcaEmpresa ASC";
            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "DiccionarioMarcas", Conexiones.CN_Bandeja);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.Diccionario> listaDiccionario = new List<Modelo.Diccionario>();

            foreach (DataRow dr in dsDiccionario.Tables["DiccionarioMarcas"].Rows)
            {

                Konecta.Modelo.Diccionario diccionario = new Modelo.Diccionario();
                diccionario.Codigo = long.Parse(dr["Cod_DiccionarioMarca"].ToString());
                diccionario.CodigoKonecta = dr["Cod_MarcaKonecta"] == DBNull.Value ? 0 : long.Parse(dr["Cod_MarcaKonecta"].ToString());
                diccionario.CodigoEmpresa = dr["Cod_MarcaEmpresa"].ToString();
                diccionario.DescripcionEmpresa = dr["Des_MarcaEmpresa"].ToString();
                diccionario.Empresa = new Modelo.Empresa();
                diccionario.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                listaDiccionario.Add(diccionario);
            }

            return listaDiccionario;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de ciudades del diccionario de ciudades
        /// </summary>
        /// <param name="pCodDiccionarioCiudad"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRelacionado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Diccionario> ObtenerDiccionarioCiudad(int pCodDiccionarioCiudad, int pCodEmpresa, bool? pRelacionado)
        {


            string consulta = "SELECT [Cod_DiccionarioCiudad]"
                                + ", [Cod_CiudadKonecta]"
                                + ", [Cod_CiudadEmpresa]"
                                + ", [Cod_Empresa]"
                                + ", [Des_CiudadEmpresa]"
                                + " FROM [Transaccion].[DiccionarioCiudades]"
                                + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodDiccionarioCiudad != 0)
            {
                consulta += " AND Cod_DiccionarioCiudad = @Cod_DiccionarioCiudad";
                SqlParameter cod_DiccionarioCiudad = new SqlParameter();
                cod_DiccionarioCiudad.ParameterName = "@Cod_DiccionarioCiudad";
                cod_DiccionarioCiudad.Value = cod_DiccionarioCiudad;
                parametros.Add(cod_DiccionarioCiudad);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pRelacionado != null)
            {
                consulta += " AND [Cod_CiudadKonecta] IS " + (pRelacionado == true ? " NOT NULL" : " NULL");
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "DiccionarioCiudad", Conexiones.CN_Bandeja);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.Diccionario> listaDiccionario = new List<Modelo.Diccionario>();

            foreach (DataRow dr in dsDiccionario.Tables["DiccionarioCiudad"].Rows)
            {

                Konecta.Modelo.Diccionario diccionario = new Modelo.Diccionario();
                diccionario.Codigo = long.Parse(dr["Cod_DiccionarioCiudad"].ToString());
                diccionario.CodigoKonecta = dr["Cod_CiudadKonecta"] == DBNull.Value ? 0 : long.Parse(dr["Cod_CiudadKonecta"].ToString());
                diccionario.CodigoEmpresa = dr["Cod_CiudadEmpresa"].ToString();
                diccionario.DescripcionEmpresa = dr["Des_CiudadEmpresa"].ToString();
                diccionario.Empresa = new Modelo.Empresa();
                diccionario.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                listaDiccionario.Add(diccionario);
            }

            return listaDiccionario;

        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene una lista de paises del diccionario de paises
        /// </summary>
        /// <param name="pCodDiccionarioPais"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRelacionado"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Diccionario> ObtenerDiccionarioPais(int pCodDiccionarioPais, int pCodEmpresa, bool? pRelacionado)
        {


            string consulta = "SELECT [Cod_DiccionarioPais]"
                                + ", [Cod_PaisKonecta]"
                                + ", [Cod_PaisEmpresa]"
                                + ", [Cod_Empresa]"
                                + ", [Des_PaisEmpresa]"
                                + " FROM [Transaccion].[DiccionarioPaises]"
                                + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodDiccionarioPais != 0)
            {
                consulta += " AND Cod_DiccionarioPais = @Cod_DiccionarioPais";
                SqlParameter cod_DiccionarioPais = new SqlParameter();
                cod_DiccionarioPais.ParameterName = "@Cod_DiccionarioPais";
                cod_DiccionarioPais.Value = cod_DiccionarioPais;
                parametros.Add(cod_DiccionarioPais);
            }

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pRelacionado != null)
            {
                consulta += " AND [Cod_PaisKonecta] IS " + (pRelacionado == true ? " NOT NULL" : " NULL");
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "DiccionarioPais", Conexiones.CN_Bandeja);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.Diccionario> listaDiccionario = new List<Modelo.Diccionario>();

            foreach (DataRow dr in dsDiccionario.Tables["DiccionarioPais"].Rows)
            {

                Konecta.Modelo.Diccionario diccionario = new Modelo.Diccionario();
                diccionario.Codigo = long.Parse(dr["Cod_DiccionarioPais"].ToString());
                diccionario.CodigoKonecta = dr["Cod_PaisKonecta"] == DBNull.Value ? 0 : long.Parse(dr["Cod_PaisKonecta"].ToString());
                diccionario.CodigoEmpresa = dr["Cod_PaisEmpresa"].ToString();
                diccionario.DescripcionEmpresa = dr["Des_PaisEmpresa"].ToString();
                diccionario.Empresa = new Modelo.Empresa();
                diccionario.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                listaDiccionario.Add(diccionario);
            }

            return listaDiccionario;

        }


        #endregion Diccionarios



        #region Beneficios

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtienen una lista de beneficios por su código, estatus, empresa o tipo
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pCodEstatus"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pCodTipoBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficio(long pCodBeneficio, long pCodEstatus, long pCodEmpresa, long pCodTipoBeneficio, long pTerritorio)
        {

            string consulta = @"SELECT b.[Cod_Beneficio], b.[Cod_TipoBeneficio], b.[Cod_Operador], b.[Cod_Empresa]
                                 , b.[Cod_Estatus]
                                , b.[Cod_Regla]
                                ,b.[Des_Beneficio]
                                , b.[FechaCreacion]
                                , b.[FechaVencimiento]
                                , b.[FechaInicio]
                                , b.[FechaEvento]
                                , b.[CantidadKonects]
                                , b.[CantidadDisponible]
                                , b.[NumeroIntentosMaximos]
                                ,  mdb.[Cod_MedioDifusion]
				                ,  mdb.[Cod_Contenido]
					            ,  c.[Des_Contenido]
                                ,  c.[URL],i.[Imagen],i.[Cod_Imagen],cb.FK_Categoria
                                 FROM [Transaccion].[Beneficios] b 
                                INNER JOIN Transaccion.MedioDifusionBeneficio mdb ON b.Cod_Beneficio = mdb.Cod_Beneficio 
                                INNER JOIN Transaccion.Contenidos c ON mdb.Cod_Contenido = c.Cod_Contenido 
                                INNER JOIN Transaccion.Imagenes i on i.Cod_Imagen = c.URL 
                                INNER JOIN Transaccion.CategoriasBeneficio cb ON cb.FK_Beneficio= b.Cod_Beneficio 
								Inner join Maestro.SubDivisionTerritorial Sb on Sb.IdSubDivision = b.IdSubDivisionTerritorial
                                  WHERE 0=0 ";



            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodBeneficio != 0)
            {
                consulta += " AND b.Cod_Beneficio = @Cod_Beneficio";
                SqlParameter cod_Beneficio = new SqlParameter();
                cod_Beneficio.ParameterName = "@Cod_Beneficio";
                cod_Beneficio.Value = pCodBeneficio;
                parametros.Add(cod_Beneficio);
            }

            if (pCodEstatus != 0)
            {
                consulta += " AND Cod_Estatus = @Cod_Estatus";
                SqlParameter cod_Estatus = new SqlParameter();
                cod_Estatus.ParameterName = "@Cod_Estatus";
                cod_Estatus.Value = pCodEstatus;
                parametros.Add(cod_Estatus);
            }
            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pCodTipoBeneficio != 0)
            {
                consulta += " AND Cod_TipoBeneficio = @Cod_TipoBeneficio";
                SqlParameter cod_TipoBeneficio = new SqlParameter();
                cod_TipoBeneficio.ParameterName = "@Cod_TipoBeneficio";
                cod_TipoBeneficio.Value = pCodTipoBeneficio;
                parametros.Add(cod_TipoBeneficio);
            }
            if (pTerritorio != 0)
            {
                consulta += " and Sb.IdSubDivision in(SELECT [IdSubdivision] FROM [Maestro].[SubdivisionTerritorialxTerritorio] where IdTerritorio = @Territorio AND IndEstatus = 1)";
                SqlParameter cod_sub = new SqlParameter();
                cod_sub.ParameterName = "@Territorio";
                cod_sub.Value = pTerritorio;
                parametros.Add(cod_sub);
            }

            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Beneficios", Conexiones.CN);

            List<Modelo.Beneficio> listaBeneficios = new List<Modelo.Beneficio>();

            foreach (DataRow dr in dsBeneficio.Tables["Beneficios"].Rows)
            {
                Modelo.Beneficio beneficio = new Modelo.Beneficio();
                beneficio.Codigo = int.Parse(dr["Cod_Beneficio"].ToString());

                beneficio.Titulo = dr["Des_Beneficio"].ToString();

                //Tipo Beneficio 
                beneficio.TipoBeneficio = new Modelo.TipoBeneficio();
                beneficio.TipoBeneficio.Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString());

                //Usuario creó la promoción
                beneficio.UsuarioCreador = new Modelo.Usuario();

                //OJO REVISAR
                beneficio.UsuarioCreador.Codigo = int.Parse(dr["Cod_Operador"].ToString());

                //Empresa
                beneficio.Empresa = new Modelo.Empresa();
                beneficio.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                //Contenido
                //beneficio.Contenido = new Modelo.Contenido();
                //beneficio.Contenido.Codigo = int.Parse(dr["Cod_Contenido"].ToString());

                //Estatus
                beneficio.Estatus = new Modelo.Estatus();
                beneficio.Estatus.Codigo = int.Parse(dr["Cod_Estatus"].ToString());

                //Regla
                beneficio.Regla = new Modelo.Regla();
                beneficio.Regla.Codigo = long.Parse(dr["Cod_Regla"].ToString());

                beneficio.Descripcion = dr["Des_Beneficio"].ToString();
                beneficio.FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString());
                beneficio.FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString());

                beneficio.FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString());

                beneficio.FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime());

                beneficio.KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString());

                //List<MedioDifusion> listMedios = new List<MedioDifusion>();
                Contenido newCont = new Contenido();
                newCont.Descripcion = dr["Des_Contenido"].ToString();
                newCont.imagen = ObtenerImagen(Convert.ToInt32(dr["Cod_Imagen"]));
                newCont.imagen.ValorImagen = ObtenerImagenByte(Convert.ToInt32(dr["Cod_Imagen"]));
                beneficio.Contenido = newCont;
                //MedioDifusion md = new MedioDifusion();
                //md.Contenido = newCont;

                //beneficio.Contenido = md.Contenido;


                //beneficio.Contenido.imagen.ValorImagen.

                listaBeneficios.Add(beneficio);
                beneficio.Categoria = int.Parse(dr["FK_Categoria"].ToString());
                beneficio.MaximosIntentos = int.Parse(dr["NumeroIntentosMaximos"].ToString());
                int tCanti = 0;
                int.TryParse(dr["CantidadDisponible"].ToString(), out tCanti);
                beneficio.CantidadDisponible = tCanti;



            }
            return listaBeneficios;

        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene los beneficios asociados al últimos mes de una empresa
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.Beneficio> ObtenerBeneficioUltimoMesEmpresa(long pCodEmpresa)
        {

            string consulta = "SELECT [Cod_Beneficio], "
                            + " [Cod_TipoBeneficio], "
                            + " [Des_TipoBeneficio],"
                            + " [Cod_Operador], "
                            + " [Cod_Empresa], "
                            + " [Cod_Estatus], "
                            + " [Cod_Regla], "
                            + " [Des_Beneficio], "
                            + " [FechaCreacion], "
                            + " [FechaVencimiento], "
                            + " [FechaInicio], "
                            + " [FechaEvento], "
                            + " [CantidadKonects]  "
                            + " FROM [Transaccion].[fnObtBeneficiosMesEmpresa] (@Cod_Empresa)";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter cod_Empresa = new SqlParameter();
            cod_Empresa.ParameterName = "@Cod_Empresa";
            cod_Empresa.Value = pCodEmpresa;
            parametros.Add(cod_Empresa);

            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Beneficios", Conexiones.CN);

            List<Modelo.Beneficio> listaBeneficios = new List<Modelo.Beneficio>();

            foreach (DataRow dr in dsBeneficio.Tables["Beneficios"].Rows)
            {
                Modelo.Beneficio beneficio = new Modelo.Beneficio();
                beneficio.Codigo = int.Parse(dr["Cod_Beneficio"].ToString());

                //Tipo Beneficio 
                beneficio.TipoBeneficio = new Modelo.TipoBeneficio();
                beneficio.TipoBeneficio.Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString());
                beneficio.TipoBeneficio.Descripcion = dr["Des_TipoBeneficio"].ToString();

                //Usuario creó la promoción
                beneficio.UsuarioCreador = new Modelo.Usuario();

                //OJO REVISAR
                beneficio.UsuarioCreador.Codigo = int.Parse(dr["Cod_Operador"].ToString());

                //Empresa
                beneficio.Empresa = new Modelo.Empresa();
                beneficio.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                //Contenido
                //beneficio.Contenido = new Modelo.Contenido();
                //beneficio.Contenido.Codigo = int.Parse(dr["Cod_Contenido"].ToString());

                //Estatus
                beneficio.Estatus = new Modelo.Estatus();
                beneficio.Estatus.Codigo = int.Parse(dr["Cod_Estatus"].ToString());

                //Regla
                beneficio.Regla = new Modelo.Regla();
                beneficio.Regla.Codigo = long.Parse(dr["Cod_Regla"].ToString());
                beneficio.Titulo = dr["Des_Beneficio"].ToString();
                beneficio.Descripcion = dr["Des_Beneficio"].ToString();
                beneficio.FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString());
                beneficio.FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString());
                beneficio.FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString());
                beneficio.FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime());

                beneficio.KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString());
                listaBeneficios.Add(beneficio);

            }
            return listaBeneficios;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de konectados asociados a un beneficio
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.Konectado> ObtenerKonectadosBeneficio(long pCodBeneficio)
        {

            string consulta = "SELECT  Cod_Konectado,"
                            + " Cod_PaisOrigen,"
                            + " Cod_Profesion,"
                            + " Cod_Estatus,"
                            + " Cod_Imagen,"
                            + " EstadoCivil,"
                            + " NumeroDocumento,"
                            + " Nombres,"
                            + " Apellidos,"
                            + " FechaNacimiento,"
                            + " Sexo,"
                            + " TelefonoMovil,"
                            + " NumeroHijos,"
                            + " Correo,"
                            + " Alias,"
                            + " FechaIngreso ,"
                            + " FechaUltimaActualizacion"
                            + " FROM [Transaccion].[fnObtKonectadosBeneficio] (@Cod_Beneficio)";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodBeneficio != 0)
            {
                SqlParameter cod_Promocion = new SqlParameter();
                cod_Promocion.ParameterName = "@Cod_Beneficio";
                cod_Promocion.Value = pCodBeneficio;
                parametros.Add(cod_Promocion);
            }


            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Konetados", Conexiones.CN);

            List<Modelo.Konectado> listaKonectados = new List<Modelo.Konectado>();

            foreach (DataRow dr in dsBeneficio.Tables["Konetados"].Rows)
            {

                Modelo.Konectado konectado = LLenarDatosBasicosKonectado(dr); //LLenarKonectado(dr);

                listaKonectados.Add(konectado);

            }
            return listaKonectados;
        }


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de konectados que cumplen con unos filtros en las tablas de resumen de consumos
        /// </summary>
        /// <param name="pCodCategoria"></param>
        /// <param name="pIdRamo"></param>
        /// <param name="pIdMarca"></param>
        /// <param name="pPeriodoTiempo"></param>
        /// <returns></returns>
        public List<Modelo.Konectado> ObtenerPersonasxFiltro(string pCodCategoria, string pIdRamo, string pIdMarca, int pPeriodoTiempo)
        {
            string tablaNombre = string.Empty;

            //NO ENTENDI
            switch (pPeriodoTiempo)
            {
                case 1:
                    tablaNombre = "resumenmes";
                    break;
                case 2:
                    tablaNombre = "resumenmes";
                    break;
                case 3:
                    tablaNombre = "resumenmes";
                    break;
                default:
                    tablaNombre = "resumenmes";
                    break;
            }

            string consulta = "SELECT R.[idcliente]"
                    + ",R.[Cod_Categoria]"
                    + ",R.[IdRamoEmpresa]"
                    + ",R.[IdMarca]"
                    + ",K.[NumeroDocumento]"
                    + ",K.[Nombres]"
                    + ",K.[Apellidos]"
                    + " FROM [Konecta_OLD].[dbo].[" + tablaNombre + "] R "
                    //+ " INNER JOIN  [dbo].[Maestro.Konectados] K ON  R.[idcliente]=K.[Cod_Konectado]"
                    + " INNER JOIN [Konecta_DWH].[dbo].[DIM_Clientes] K ON R.[idcliente]=K.[IdCliente]"
                    + " WHERE 0=0 ";
            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodCategoria != string.Empty)
            {
                consulta += " AND R.[Cod_Categoria] IN (" + pCodCategoria + ")";
            }

            if (pIdMarca != string.Empty)
            {
                consulta += " AND R.[IdMarca] IN (" + pIdMarca + ")";
            }


            if (pIdRamo != string.Empty)
            {
                consulta += " AND R.[IdRamoEmpresa] IN (" + pIdRamo + ")";
            }


            //EJECUTAR CONSULTA
            DataSet dsPersonas = ejecutarConsultaOFuncion(consulta,
                                                           parametros, tablaNombre, Conexiones.CN_OLD);

            List<Modelo.Konectado> listaPersonas = new List<Modelo.Konectado>();

            if (dsPersonas.Tables[tablaNombre].Rows.Count > 0)
            {
                foreach (DataRow dr in dsPersonas.Tables[tablaNombre].Rows)
                {
                    Modelo.Konectado konectado = new Modelo.Konectado();
                    konectado.NumeroDocumento = dr["NumeroDocumento"].ToString();
                    konectado.NombreUsuario = dr["Nombres"].ToString();
                    konectado.Apellidos = dr["Apellidos"].ToString();
                    listaPersonas.Add(konectado);
                }
            }
            return listaPersonas;
        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 29/11/2018
        /// @Descripción: Obtiene el codigo en string de un Konectado
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <returns></returns>
        public string ConvertidorKonectaCodigo(Konectado var){

            return var.Codigo.ToString();

        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 29/11/2018
        /// @Descripción: Permite crear un dataset de codigos
        /// </summary>
        /// <param name="pCodigos"></param>
        /// <returns></returns>
        public DataSet DataSetCodigosXML(List<string> codigos, bool barra)
        {
            DataSet dataSetCodigos = new DataSet("Datos");
            dataSetCodigos.Tables.Add("Codigos");
            if (barra) dataSetCodigos.Tables["Codigos"].Columns.Add("CodigoBarra");
            else dataSetCodigos.Tables["Codigos"].Columns.Add("Cod_Konectado");
            
            foreach (var item in codigos)
            {
                dataSetCodigos.Tables["Codigos"].Rows.Add(item);
            }


            return dataSetCodigos;
        }


        public static string SerializarXMLNew(object pObjectoASerializar)
        {
            XmlWriterSettings xmlSettings = new XmlWriterSettings();
            xmlSettings.OmitXmlDeclaration = true;                             //Omito la declaracion XML al inicio del string.
            xmlSettings.NewLineOnAttributes = true; xmlSettings.Indent = true; //Propiedades para incluir saltos de linea (para mejor legibilidad).
            //xmlSettings.NewLineHandling = NewLineHandling.None;
            XmlSerializerNamespaces names = new XmlSerializerNamespaces(); names.Add("", ""); //De esta forma de omite la declaracion del namespace en el root elemente del xml.

            XmlSerializer xmlSerializer = new XmlSerializer(pObjectoASerializar.GetType());

            using (StringWriter stringWriter = new StringWriter())                            //stringWritter donde se generara el xml resultado.
            using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlSettings))         // xmlWritter, necesario para aplicarle al xml la configuracion que se realizo al principio del metodo.
            {
                xmlSerializer.Serialize(xmlWriter, pObjectoASerializar, names);               //se serializa el objeto generando el xml resultado en el stringWriter.
                return stringWriter.ToString().Replace("true", "1").Replace("false", "0");
            }
        }

        public static string removeTags(string xml, string nodoPrincipal, List<string> tags)
        {
            List<XmlNode> nodosBorrar = new List<XmlNode>();
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);
            XmlNodeList nodes = doc.GetElementsByTagName(nodoPrincipal);
            for (int i = 0; i < nodes.Count; i++)
            {
                XmlNode node = nodes[i];
                for (int j = 0; j < node.ChildNodes.Count; j++)
                {
                    var nodo = node.ChildNodes.Item(j);

                    if (!tags.Contains(nodo.Name)) nodosBorrar.Add(nodo);
                }
            }
            foreach (var item in nodosBorrar)
                item.ParentNode.RemoveChild(item);

            
            return doc.OuterXml;
        }

        public DataSet[] DataSetVentasXML(List<InformacionVenta> ventas)
        {
            //string xml = SerializarXMLNew(ventas);
            //xml = removeTags(xml, "InformacionVenta", new List<string>()
            //    {
            //        "CodigoEntrada", "Precio", "Cantidad", "Comision","ListaTickets"
            //    });

            //xml = xml.Replace("CodigoEntrada", "Cod_TipoEntrada");
            //xml = xml.Replace("Cantidad", "CantidadEntradas");
            //xml = xml.Replace("<ListaTickets>", "");
            //xml = xml.Replace("</ListaTickets>", "");
            //xml = xml.Replace("Precio", "PrecioEntrada");
            //xml = xml.Replace("Comision", "ComisionVenta");
            //xml = xml.Replace("ListaTickets", "Tickets");


            DataSet[] datasets = new DataSet[2];

            DataSet dataSetVentas = new DataSet("Datos");
            dataSetVentas.Tables.Add("Configuracion");
            dataSetVentas.Tables["Configuracion"].Columns.Add("Codigo");
            dataSetVentas.Tables["Configuracion"].Columns.Add("Cod_TipoEntrada");
            dataSetVentas.Tables["Configuracion"].Columns.Add("CantidadEntradas");
            dataSetVentas.Tables["Configuracion"].Columns.Add("PrecioEntrada");
            dataSetVentas.Tables["Configuracion"].Columns.Add("ComisionVenta");

            DataSet dataSetTickets = new DataSet("Datos");
            dataSetTickets.Tables.Add("Tickets");
            dataSetTickets.Tables["Tickets"].Columns.Add("Codigo");
            dataSetTickets.Tables["Tickets"].Columns.Add("CodigoVenta");
            dataSetTickets.Tables["Tickets"].Columns.Add("Ticket");
            int i = 1;
            int j = 1;
            foreach (var venta in ventas)
            {
                dataSetVentas.Tables["Configuracion"].Rows.Add(i,venta.CodigoEntrada,venta.Cantidad,venta.Precio,venta.Comision);

                foreach (var ticket in venta.ListaTickets)
                {
                    dataSetTickets.Tables["Tickets"].Rows.Add(j,i,ticket);
                    j++;
                }
                i++;
            }

            datasets[0] = dataSetVentas;
            datasets[1] = dataSetTickets;


            return datasets;
        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 12/12/2018
        /// @Descripción: Crea un SqlParameter en una sola linea, se puede insertar de una vez en la lista de parametros (ver linea 2777 de AD)
        /// </summary>
        /// <param name="nombre"></param>
        /// <param name="tipo"></param>
        /// <param name="valor"></param>
        /// <returns>SqlParameter</returns>
        public static SqlParameter CrearSqlParameter(string nombre, SqlDbType tipo, object valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, tipo);
            parametro.Value = valor;
            parametro.Direction = ParameterDirection.Input;
            return parametro;
        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 12/12/2018
        /// @Descripción: Inserta un nuevo registro beneficio en una sola consulta
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <param name="plstCodigosBarra"></param>
        /// <param name="listKonectado"></param>
        /// <returns>long</returns>
        public long InsertarBeneficioCompleto(Modelo.Beneficio pBeneficio, List<string> plstCodigosBarra, List<Konecta.Modelo.Konectado> listKonectado)
        {
            Modelo.BeneficioKonectado beneficioKonectado = null;
            DataSet[] xmlVentas = new DataSet[2];
            bool venta = false;
            if (pBeneficio.ventas.Count() > 0)
            {
                xmlVentas = DataSetVentasXML(pBeneficio.ventas);
                venta = true;
            }
           
            bool barra;

            List<string> codigos = new List<string>();
            if (listKonectado != null && listKonectado.Count > 0)
            {
                codigos = listKonectado.ConvertAll(ConvertidorKonectaCodigo);
                barra = false;
                beneficioKonectado = new Modelo.BeneficioKonectado
                {
                    Aplicado = false,
                    Beneficio = pBeneficio,
                    Estatus = new Modelo.Estatus()
                    {
                        Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                    },
                    Evento = new Modelo.Evento()
                    {
                        Tipo = new Modelo.TipoEvento()
                        {
                            Codigo = Modelo.TipoEvento.PromocionMercadeo
                        }
                    },
                    IntentosRestantes = pBeneficio.MaximosIntentos,
                    CodigoBarra = string.Empty
                };
                
            }
            else
            {
                if (plstCodigosBarra != null)
                {
                    
                    barra = true;
                    Modelo.Konectado konectadotmp = new Modelo.Konectado();
                    konectadotmp.Codigo = 0;
                    konectadotmp.NumeroDocumento = "0";

                    beneficioKonectado = new Modelo.BeneficioKonectado()
                    {
                        Aplicado = false,
                        Beneficio = pBeneficio,
                        Estatus = new Modelo.Estatus()
                        {
                            Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido,
                        },
                        Evento = new Modelo.Evento()
                        {
                            Tipo = new Modelo.TipoEvento()
                            {
                                Codigo = Modelo.TipoEvento.PromocionMercadeo
                            }

                        },
                        IntentosRestantes = pBeneficio.MaximosIntentos,
                        CodigoBarra = "1"

                    };
                    codigos = plstCodigosBarra;
                    //InsertarBeneficioKonectado(beneficioKonectado, pBeneficio.Codigo, plstCodigosBarra);

                }
                else //Verificar si hay konectados a los que aplica el beneficio e insertar
                {
                    barra = false;
                    if (pBeneficio.Beneficiados != null && pBeneficio.Beneficiados.Count() > 0)
                    {
                        
                        beneficioKonectado = new Modelo.BeneficioKonectado
                        {
                            Aplicado = false,
                            Beneficio = pBeneficio,
                            Estatus = new Modelo.Estatus()
                            {
                                Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                            },
                            Evento = new Modelo.Evento()
                            {
                                Tipo = new Modelo.TipoEvento()
                                {
                                    Codigo = Modelo.TipoEvento.PromocionMercadeo
                                }
                            },
                            IntentosRestantes = pBeneficio.MaximosIntentos,
                            CodigoBarra = ""
                        };

                        codigos = pBeneficio.Beneficiados.ConvertAll(ConvertidorKonectaCodigo);

                        //InsertarBeneficioKonectado(beneficioKonectado, pBeneficio.Codigo, codigos);

                    }
                }
            }
            //if (pBeneficio.MediosDifusion != null)
            //{
            //    foreach (Modelo.MedioDifusion medio in pBeneficio.MediosDifusion)
            //    {
            //        medio.Contenido.imagen = new Modelo.Imagen()
            //        {
            //            //Codigo = InsertarImagen(medio.Contenido.byImagen)
            //        };
            //        medio.Contenido.Codigo = InsertarContenido(medio.Contenido);
            //        //InsertarMedioDifusionBeneficio(pBeneficio.Codigo, medio.Codigo, medio.Contenido.Codigo);
            //    }


            //}

            DataSet ds = (codigos.Count() > 0) ? DataSetCodigosXML(codigos, barra) : null;



            //Guardando los parametros del Super SP 
            try
            {
                List<SqlParameter> listaParametros = new List<SqlParameter>()
                {
                    //Parametros del beneficio
                    CrearSqlParameter("@Cod_TipoBeneficio", SqlDbType.TinyInt, pBeneficio.TipoBeneficio.Codigo),
                    CrearSqlParameter("@Cod_Operador", SqlDbType.BigInt, pBeneficio.UsuarioCreador.Codigo),
                    CrearSqlParameter("@Cod_Empresa", SqlDbType.Int, pBeneficio.Empresa.Codigo),
                    CrearSqlParameter("@Cod_Estatus", SqlDbType.Int, pBeneficio.Estatus.Codigo),
                    CrearSqlParameter("@Cod_Regla", SqlDbType.Int, pBeneficio.Regla.Codigo),
                    CrearSqlParameter("@Cod_SubDivisionTerritorial", SqlDbType.Int, pBeneficio.IdSubdivision),
                    CrearSqlParameter("@Des_Beneficio", SqlDbType.VarChar, pBeneficio.Descripcion),
                    CrearSqlParameter("@FechaVencimiento", SqlDbType.DateTime, pBeneficio.FechaVencimiento),
                    CrearSqlParameter("@FechaInicio", SqlDbType.DateTime, pBeneficio.FechaInicio),
                    (pBeneficio.TipoBeneficio.Codigo == TipoBeneficio.Evento) ? CrearSqlParameter("@FechaEvento", SqlDbType.DateTime, pBeneficio.FechaEvento) : CrearSqlParameter("@FechaEvento", SqlDbType.DateTime, DBNull.Value),
                    CrearSqlParameter("@CantidadKonects", SqlDbType.Int, pBeneficio.KonectsAdicionales),
                    CrearSqlParameter("@NumeroIntentosMaximos", SqlDbType.Int, pBeneficio.MaximosIntentos),
                    CrearSqlParameter("@CantidadDisponible", SqlDbType.Int, pBeneficio.CantidadDisponible),
                    CrearSqlParameter("@Cod_Categoria", SqlDbType.Int, pBeneficio.Categoria),
                    CrearSqlParameter("@IdSubdivisionTerritorial", SqlDbType.Int, pBeneficio.IdSubdivision),

                    //Elementos de BeneficioKonectados
                    (ds != null) ? CrearSqlParameter("@Codigos", SqlDbType.Xml, ds.GetXml()) : CrearSqlParameter("@Codigos", SqlDbType.Xml, DBNull.Value),
                    (beneficioKonectado != null) ? CrearSqlParameter("@Cod_EstatusKonectado", SqlDbType.Int, beneficioKonectado.Estatus.Codigo) : CrearSqlParameter("@Cod_EstatusKonectado", SqlDbType.Int, 0),
                    (beneficioKonectado != null) ? CrearSqlParameter("@Cod_TipoEvento", SqlDbType.BigInt, beneficioKonectado.Evento.Tipo.Codigo) : CrearSqlParameter("@Cod_TipoEvento", SqlDbType.BigInt, 0),
                    (beneficioKonectado != null) ? CrearSqlParameter("@Ind_Aplicado", SqlDbType.Bit, beneficioKonectado.Aplicado) : CrearSqlParameter("@Ind_Aplicado", SqlDbType.Bit, false),
                    (beneficioKonectado != null) ? CrearSqlParameter("@Barra", SqlDbType.Bit, barra) : CrearSqlParameter("@Barra", SqlDbType.Bit, false),

                    //Elementos del medio de Difusion
                    CrearSqlParameter("@Imagen", SqlDbType.Image, pBeneficio.MediosDifusion.First().Contenido.byImagen),
                    CrearSqlParameter("@Des_Contenido", SqlDbType.VarChar, pBeneficio.MediosDifusion.First().Contenido.Descripcion),
                    CrearSqlParameter("@Cod_MedioDifusion", SqlDbType.Int, pBeneficio.MediosDifusion.First().Codigo),

                    //Elementos de Ventas
                    (venta) ? CrearSqlParameter("@Ventas", SqlDbType.Xml, xmlVentas[0].GetXml()) : CrearSqlParameter("@Ventas", SqlDbType.Xml, DBNull.Value),
                    (venta) ? CrearSqlParameter("@Tickets", SqlDbType.Xml, xmlVentas[1].GetXml()) : CrearSqlParameter("@Tickets", SqlDbType.Xml, DBNull.Value),

                };

                pBeneficio.Codigo = ejecutarSPScalar("[Transaccion].[spCrearBeneficioCompleto]", Conexiones.CN, listaParametros);
            }
            catch (Exception ex)
            {
                throw (ex);
            }


            return pBeneficio.Codigo;
        }


        /// <summary>
            /// @Autor: Osmary Figuera
            /// @Edicion: Jesus Reyes
            /// @Fecha Creacion: 29/11/2018
            /// @Descripción: Inserta un nuevo registro en la ObtenerBeneficiosActivosKonectatabla de beneficios
            /// </summary>
            /// <param name="pBeneficio"></param>
            /// <returns></returns>
        public long InsertarBeneficio(Modelo.Beneficio pBeneficio, List<string> plstCodigosBarra, List<Konecta.Modelo.Konectado> listKonectado)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter cod_TipoBeneficio = new SqlParameter("@Cod_TipoBeneficio", SqlDbType.TinyInt);
            cod_TipoBeneficio.Value = pBeneficio.TipoBeneficio.Codigo;
            listaParametros.Add(cod_TipoBeneficio);

            //@Cod_Operador
            SqlParameter cod_Operador = new SqlParameter("@Cod_Operador", SqlDbType.BigInt);
            cod_Operador.Value = pBeneficio.UsuarioCreador.Codigo;
            listaParametros.Add(cod_Operador);

            //Cod_Empresa
            SqlParameter cod_Empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            cod_Empresa.Value = pBeneficio.Empresa.Codigo;
            listaParametros.Add(cod_Empresa);


            //@Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pBeneficio.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //Cod_Regla
            SqlParameter cod_Regla = new SqlParameter("@Cod_Regla", SqlDbType.Int);
            cod_Regla.Direction = ParameterDirection.Input;
            cod_Regla.Value = pBeneficio.Regla.Codigo;
            listaParametros.Add(cod_Regla);

            //Des_Beneficio
            SqlParameter des_Beneficio = new SqlParameter("@Des_Beneficio", SqlDbType.VarChar, 300);
            des_Beneficio.Direction = ParameterDirection.Input;
            des_Beneficio.Value = pBeneficio.Descripcion;
            listaParametros.Add(des_Beneficio);

            //FechaVencimiento
            SqlParameter fechaVencimiento = new SqlParameter("@FechaVencimiento", SqlDbType.DateTime);
            fechaVencimiento.Direction = ParameterDirection.Input;
            fechaVencimiento.Value = pBeneficio.FechaVencimiento;
            listaParametros.Add(fechaVencimiento);

            //FechaInicio
            SqlParameter fechaInicio = new SqlParameter("@FechaInicio", SqlDbType.DateTime);
            fechaInicio.Direction = ParameterDirection.Input;
            fechaInicio.Value = pBeneficio.FechaInicio;
            listaParametros.Add(fechaInicio);

            //FechaEvento
            if (pBeneficio.TipoBeneficio.Codigo == TipoBeneficio.Evento)
            {
                SqlParameter fechaEvento = new SqlParameter("@FechaEvento", SqlDbType.DateTime);
                fechaEvento.Direction = ParameterDirection.Input;
                fechaEvento.Value = pBeneficio.FechaEvento;
                listaParametros.Add(fechaEvento);
            }

            //@CantidadKonects
            SqlParameter cantidadKonects = new SqlParameter("@CantidadKonects", SqlDbType.Int);
            cantidadKonects.Direction = ParameterDirection.Input;
            cantidadKonects.Value = pBeneficio.KonectsAdicionales;
            listaParametros.Add(cantidadKonects);

            //@NumeroIntentosMaximos
            SqlParameter numeroIntentosMaximos = new SqlParameter("@NumeroIntentosMaximos", SqlDbType.Int);
            numeroIntentosMaximos.Direction = ParameterDirection.Input;
            numeroIntentosMaximos.Value = pBeneficio.MaximosIntentos;
            listaParametros.Add(numeroIntentosMaximos);

            //@CantidadDisponible
            SqlParameter cantidadDisponible = new SqlParameter("@CantidadDisponible", SqlDbType.Int);
            cantidadDisponible.Direction = ParameterDirection.Input;
            cantidadDisponible.Value = pBeneficio.CantidadDisponible;
            listaParametros.Add(cantidadDisponible);

            //@Categoria
            SqlParameter categoria = new SqlParameter("@Cod_Categoria", SqlDbType.Int);
            categoria.Direction = ParameterDirection.Input;
            categoria.Value = pBeneficio.Categoria;
            listaParametros.Add(categoria);

            listaParametros.Add(new SqlParameter("@Cod_SubDivisionTerritorial",pBeneficio.IdSubdivision)); 
            listaParametros.Add(new SqlParameter("@IdSubdivisionTerritorial", pBeneficio.IdSubdivision));


            //if (pBeneficio.FechaInicio > DateTime.Now)
            //{
            //    //Insertar
            //    pBeneficio.Codigo = ejecutarSPScalar("[Transaccion].[spInsBeneficio]", Conexiones.CN, listaParametros);

            //}
            //else
            //{
            //    if (pBeneficio.FechaInicio == DateTime.Now)
            //    {
            //        //Insertar
            //        pBeneficio.Codigo = ejecutarSPScalar("[Transaccion].[spInsBeneficio]", Conexiones.CN, listaParametros);
            //    }
               
            //}

            pBeneficio.Codigo = ejecutarSPScalar("[Transaccion].[spInsBeneficio]", Conexiones.CN, listaParametros);


            if (listKonectado != null && listKonectado.Count > 0)
            {
                Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado
                {
                    Aplicado = false,
                    Beneficio = pBeneficio,
                    Estatus = new Modelo.Estatus()
                    {
                        Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                    },
                    Evento = new Modelo.Evento()
                    {
                        Tipo = new Modelo.TipoEvento()
                        {
                            Codigo = Modelo.TipoEvento.PromocionMercadeo
                        }
                    },
                    IntentosRestantes = pBeneficio.MaximosIntentos,
                    CodigoBarra = string.Empty
                };
                //sigo sin saber
                //foreach (var Konectado in listKonectado)
                //{
                //    Konectado.Beneficios = new List<Modelo.BeneficioKonectado>();
                //    Konectado.Beneficios.Add(beneficioKonectado);
                //    Konectado.Beneficios[0].Codigo = InsertarBeneficioKonectado(Konectado.Beneficios[0], pBeneficio.Codigo, Konectado.Codigo);
                //}

                List<string> codigos = listKonectado.ConvertAll(ConvertidorKonectaCodigo);
 
                InsertarBeneficioKonectado(beneficioKonectado, pBeneficio.Codigo, codigos);
                
            }
            else
            {
                if (plstCodigosBarra != null)
                {
                    Modelo.Konectado konectadotmp = new Modelo.Konectado();
                    konectadotmp.Codigo = 0;
                    konectadotmp.NumeroDocumento = "0";

                    BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado()
                    {
                        Aplicado = false,
                        Beneficio = pBeneficio,
                        Estatus = new Modelo.Estatus()
                        {
                            Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido,
                        },
                        Evento = new Modelo.Evento()
                        {
                            Tipo = new Modelo.TipoEvento()
                            {
                                Codigo = Modelo.TipoEvento.PromocionMercadeo
                            }

                        },
                        IntentosRestantes = pBeneficio.MaximosIntentos,
                        CodigoBarra = "1"

                    };
                    //no entendi
                    //foreach (var codigoBarra in plstCodigosBarra)
                    //{
                    //    beneficioKonectado.CodigoBarra = codigoBarra;
                    //    konectadotmp.Beneficios = new List<Modelo.BeneficioKonectado>();
                    //    konectadotmp.Beneficios.Add(beneficioKonectado);
                    //    konectadotmp.Beneficios[0].Codigo = InsertarBeneficioKonectado(konectadotmp.Beneficios[0], pBeneficio.Codigo, konectadotmp.Codigo);
                    //}


                    InsertarBeneficioKonectado(beneficioKonectado, pBeneficio.Codigo, plstCodigosBarra);
                    
                }
                else //Verificar si hay konectados a los que aplica el beneficio e insertar
                {
                    if (pBeneficio.Beneficiados != null)
                    {
                        Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado
                        {
                            Aplicado = false,
                            Beneficio = pBeneficio,
                            Estatus = new Modelo.Estatus()
                            {
                                Codigo = pBeneficio.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                            },
                            Evento = new Modelo.Evento()
                            {
                                Tipo = new Modelo.TipoEvento()
                                {
                                    Codigo = Modelo.TipoEvento.PromocionMercadeo
                                }
                            },
                            IntentosRestantes = pBeneficio.MaximosIntentos,
                            CodigoBarra = ""
                        };
                        //En este codigo se crea una lista, le agrego un elemento y mando ese elemento a una funcion... luego vuelvo a crear a lista y meterle otro elemento
                        //foreach (Modelo.Konectado konectado in pBeneficio.Beneficiados)
                        //{
                        //    konectado.Beneficios = new List<Modelo.BeneficioKonectado>();
                        //    konectado.Beneficios.Add(beneficioKonectado);
                        //    konectado.Beneficios[0].Codigo = InsertarBeneficioKonectado(konectado.Beneficios[0], pBeneficio.Codigo, konectado.Codigo);
                        //}

                        List<string> codigos = pBeneficio.Beneficiados.ConvertAll(ConvertidorKonectaCodigo);
                                    
                        InsertarBeneficioKonectado(beneficioKonectado, pBeneficio.Codigo, codigos);
                        
                    }
                }
            }
            if (pBeneficio.MediosDifusion != null)
            {
                foreach (Modelo.MedioDifusion medio in pBeneficio.MediosDifusion)
                {
                    medio.Contenido.imagen = new Modelo.Imagen()
                    {
                        Codigo = InsertarImagen(medio.Contenido.byImagen)
                    };
                    medio.Contenido.Codigo = InsertarContenido(medio.Contenido);
                    InsertarMedioDifusionBeneficio(pBeneficio.Codigo, medio.Codigo, medio.Contenido.Codigo);
                }


            }

            if(pBeneficio.ventas.Count() > 0)
            {
                foreach (var item in pBeneficio.ventas)
                {
                    InsertarDatosVentaBeneficio(item, pBeneficio.Codigo);
                }
            }



            return pBeneficio.Codigo;


        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza un benefio en la tabla de beneficios
        /// </summary>
        /// <param name="pBeneficio"></param>
        public void ActualizarBeneficio(Modelo.Beneficio pBeneficio, int pCantidadBeneficiosAdicionales)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_Contenido
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pBeneficio.Codigo;
            listaParametros.Add(cod_Beneficio);

            //Descripcion
            SqlParameter des_Contenido = new SqlParameter("@Des_Beneficio", SqlDbType.VarChar);
            des_Contenido.Value = pBeneficio.Descripcion;
            listaParametros.Add(des_Contenido);

            //fecha inicio
            SqlParameter fechaInicio = new SqlParameter("@FechaInicio", SqlDbType.DateTime);
            fechaInicio.Value = pBeneficio.FechaInicio;
            listaParametros.Add(fechaInicio);


            //fecha fin
            SqlParameter fechaFin = new SqlParameter("@FechaVencimiento", SqlDbType.Date);
            fechaFin.Value = pBeneficio.FechaVencimiento;
            listaParametros.Add(fechaFin);

            //fecha evento
            if (pBeneficio.TipoBeneficio.Codigo == TipoBeneficio.Evento)
            {
                SqlParameter fechaEvento = new SqlParameter("@FechaEvento", SqlDbType.DateTime);
                fechaEvento.Direction = ParameterDirection.Input;
                fechaEvento.Value = pBeneficio.FechaEvento;
                listaParametros.Add(fechaEvento);
            }

            //CantidadKonects
            SqlParameter cantidadKonects = new SqlParameter("@CantidadKonects", SqlDbType.Decimal);
            cantidadKonects.Value = pBeneficio.KonectsAdicionales;
            listaParametros.Add(cantidadKonects);

            //@NumeroIntentosMaximos
            SqlParameter numeroIntentosMaximos = new SqlParameter("@NumeroIntentosMaximos", SqlDbType.Int);
            numeroIntentosMaximos.Value = pBeneficio.MaximosIntentos;
            listaParametros.Add(numeroIntentosMaximos);

            //CantidadDisponible //Comente esto porque no se modificara la cantidad disponible directamente, si no que se efectuara una suma a la cantidad de disponibles. kml
            ////SqlParameter cantidadDisponible = new SqlParameter("@CantidadDisponible", SqlDbType.Int);
            ////cantidadDisponible.Value = pBeneficio.CantidadDisponible;
            ////listaParametros.Add(cantidadDisponible);

            //Cantidad disponible a agregar. kml.
            SqlParameter cantidadDisponible = new SqlParameter("@CantidadBeneficiosAdicionales", SqlDbType.Int);
            cantidadDisponible.Value = pCantidadBeneficiosAdicionales;
            listaParametros.Add(cantidadDisponible);

            //Categoria
            SqlParameter categoria = new SqlParameter("@CodigoCategoria", SqlDbType.Int);
            categoria.Value = pBeneficio.Categoria;
            listaParametros.Add(categoria);

            listaParametros.Add(new SqlParameter("@IdSubdivisionTerritorial", pBeneficio.IdSubdivision));

            ejecutarSPScalar("[Transaccion].[spActBeneficio]", Conexiones.CN, listaParametros);
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza un benefio en la tabla de beneficiosActivosKonecta
        /// </summary>
        /// <param name="pBeneficio"></param>
        public void ActualizarBeneficioActivoKonecta(Modelo.Beneficio pBeneficio)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //CodBeneficio
            SqlParameter cod_Beneficio = new SqlParameter("@CodigoBeneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pBeneficio.Codigo;
            listaParametros.Add(cod_Beneficio);

            //CodTipoBeneficio
            SqlParameter cod_TipoBeneficio = new SqlParameter("@CodTipoBeneficio", SqlDbType.BigInt);
            cod_TipoBeneficio.Value = pBeneficio.TipoBeneficio.Codigo;
            listaParametros.Add(cod_TipoBeneficio);

            //CodigoEmpresa
            SqlParameter cod_Empresa = new SqlParameter("@CodigoEmpresa", SqlDbType.BigInt);
            cod_Empresa.Value = pBeneficio.Empresa.Codigo;
            listaParametros.Add(cod_Empresa);

            //DescripcionEmpresa
            SqlParameter des_Empresa = new SqlParameter("@DescripcionEmpresa", SqlDbType.VarChar);
            des_Empresa.Value = pBeneficio.Empresa.Descripcion;
            listaParametros.Add(des_Empresa);

            //Descripcion
            SqlParameter des_Contenido = new SqlParameter("@DesContenido", SqlDbType.VarChar);
            des_Contenido.Value = pBeneficio.MediosDifusion.Find(x => x.Codigo == MedioDifusion.AplicacionMovil).Contenido.Codigo;
            listaParametros.Add(des_Contenido);

            //URL
            SqlParameter imagen = new SqlParameter("@URL", SqlDbType.VarChar);
            imagen.Value = pBeneficio.MediosDifusion.Find(x => x.Codigo == MedioDifusion.AplicacionMovil).Contenido.imagen.Codigo;
            listaParametros.Add(imagen);

            //CantidadDisponible
            SqlParameter cantidad = new SqlParameter("@CantidadDisponible", SqlDbType.BigInt);
            cantidad.Value = pBeneficio.CantidadDisponible;
            listaParametros.Add(cantidad);

            //fecha inicio
            SqlParameter fechaInicio = new SqlParameter("@FechaInicio", SqlDbType.DateTime);
            fechaInicio.Value = pBeneficio.FechaInicio;
            listaParametros.Add(fechaInicio);


            //fecha fin
            SqlParameter fechaFin = new SqlParameter("@FechaFin", SqlDbType.Date);
            fechaFin.Value = pBeneficio.FechaVencimiento;
            listaParametros.Add(fechaFin);


            ejecutarSPScalar("[Resumen].[ActBeneficioActivoKonecta] ", Conexiones.CN, listaParametros);
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Actualiza el estatus de un beneficio a cancelado
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pCodOperador"></param>
        public void CancelarBeneficio(long pCodBeneficio, long pCodOperador)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_Contenido
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pCodBeneficio;
            listaParametros.Add(cod_Beneficio);

            //Cod_Operador
            SqlParameter cod_Operador = new SqlParameter("@Cod_Operador", SqlDbType.BigInt);
            cod_Operador.Value = pCodOperador;
            listaParametros.Add(cod_Operador);



            ejecutarSPScalar("[Transaccion].[spCancelarBeneficio]", Conexiones.CN, listaParametros);
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un medio de difusion asociado a un beneficio
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pCodMedioDifusion"></param>
        /// <param name="pCodContenido"></param>
        public void InsertarMedioDifusionBeneficio(long pCodBeneficio, long pCodMedioDifusion, long pCodContenido)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_Beneficio
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pCodBeneficio;
            listaParametros.Add(cod_Beneficio);


            //@Cod_MedioDifusion
            SqlParameter cod_MedioDifusion = new SqlParameter("@Cod_MedioDifusion", SqlDbType.BigInt);
            cod_MedioDifusion.Value = pCodMedioDifusion;
            listaParametros.Add(cod_MedioDifusion);

            //Cod_Contenido
            SqlParameter cod_Contenido = new SqlParameter("@Cod_Contenido", SqlDbType.BigInt);
            cod_Contenido.Value = pCodContenido;
            listaParametros.Add(cod_Contenido);

            //Insertar
            ejecutarSPScalar("[Transaccion].[spInsMedioDifusionBeneficio]", Conexiones.CN, listaParametros);
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Edicion: Jesus Reyes
        /// @Fecha Creacion: 29/11/2018
        /// @Descripción: Permite insertar un registro en la tabla de beneficios konectados
        /// </summary>
        /// <param name="pBeneficioKonectado"></param>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pCodigos"></param>
        /// <returns></returns>
        public long InsertarBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado, long pCodBeneficio, List<string> pCodigos)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            bool barra = (pBeneficioKonectado.CodigoBarra == "1") ? true : false;

            DataSet ds = DataSetCodigosXML(pCodigos, barra);

            //Cod_Beneficio
            SqlParameter cod_Beneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            cod_Beneficio.Value = pCodBeneficio;
            listaParametros.Add(cod_Beneficio);
             

            //@Barra
            //SqlParameter Barra = new SqlParameter("@Barra", SqlDbType.TinyInt);
            //Barra.Value = (barra) ? 1 : 0;
            //listaParametros.Add(Barra);

            //Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pBeneficioKonectado.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //Cod_TipoEvento
            SqlParameter cod_TipoEvento = new SqlParameter("@Cod_TipoEvento", SqlDbType.BigInt);
            cod_TipoEvento.Value = pBeneficioKonectado.Evento.Tipo.Codigo;
            listaParametros.Add(cod_TipoEvento);

            //Ind_Aplicado
            SqlParameter ind_Aplicado = new SqlParameter("@Ind_Aplicado", SqlDbType.Bit);
            ind_Aplicado.Direction = ParameterDirection.Input;
            ind_Aplicado.Value = pBeneficioKonectado.Aplicado;
            listaParametros.Add(ind_Aplicado);


            SqlParameter numeroIntentos = new SqlParameter("@NumeroIntentos", SqlDbType.Int);
            numeroIntentos.Direction = ParameterDirection.Input;
            numeroIntentos.Value = pBeneficioKonectado.IntentosRestantes;
            listaParametros.Add(numeroIntentos);

            //SqlParameter codigos = new SqlParameter("@XMLcodigos", SqlDbType.Xml);
            //codigos.Value = ds.GetXml();
            //listaParametros.Add(codigos); 

            if (barra)
            {
                //Cod_Konectado
                SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                cod_Konectado.Value = 0;
                listaParametros.Add(cod_Konectado);

                foreach (var codigo in pCodigos)
                {
                    List<SqlParameter> temporal = listaParametros;

                    //codigoBarra
                    SqlParameter codigoBarra = new SqlParameter("@codigoBarra", SqlDbType.VarChar);
                    codigoBarra.Value = codigo;
                    temporal.Add(codigoBarra);
                    ejecutarSPScalar("[Transaccion].[spInsBeneficioKonectado]", Conexiones.CN, temporal);
                }
            }
            else
            {
                SqlParameter codigoBarra = new SqlParameter("@codigoBarra", SqlDbType.VarChar);
                codigoBarra.Value = "";
                listaParametros.Add(codigoBarra);
                foreach (var codigo in pCodigos)
                {
                    List<SqlParameter> temporal = listaParametros;

                    //Cod_Konectado
                    SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                    cod_Konectado.Value = codigo;
                    temporal.Add(cod_Beneficio);
                    ejecutarSPScalar("[Transaccion].[spInsBeneficioKonectado]", Conexiones.CN, temporal);
                }
            }
            //Insertar
            
            //pBeneficioKonectado.Codigo = ejecutarSPScalar("[Transaccion].[spInsBeneficioKonectado]", Conexiones.CN, listaParametros);
            //if (pBeneficioKonectado.CodigoBarra == "" || pBeneficioKonectado.CodigoBarra == null)
            //    pBeneficioKonectado.CodigoBarra = "BK-" + pBeneficioKonectado.Codigo.ToString().PadLeft(10, '0');
            return pBeneficioKonectado.Codigo;
        }
 
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 03-05-2016
        /// @Descripción: Inserta los Datos de Venta de un Beneficio Los Campos de InformacionVenta: Cantidad, CodBeneficio, CodigoEntrada, ListaTickets son obligatorios
        /// </summary>
        /// <param name="pVenta"></param>
        /// <returns></returns>
        public long InsertarDatosVentaBeneficio(Modelo.InformacionVenta pVenta, long pBeneficio)
        {
            if (pVenta.Cantidad <= 0)
                throw new Exception("Cantidad Incorrecta");
            if (pBeneficio <= 0)
                throw new Exception("Codigo Beneficio Incorrecto");
            if (pVenta.CodigoEntrada < 0)
                throw new Exception("Codigo de Entrada Incorrecto");
            if (pVenta.ListaTickets == null || pVenta.ListaTickets.Count <= 0)
                throw new Exception("No hay items en la lista de tickets");
            //if (pVenta.ListaTickets.Count != pVenta.Cantidad)
            //    throw new Exception("La cantidad de entradas especificada debe coincidir con la cantidad de tickets ingresados");

            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter CodBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
                CodBeneficio.Value = pBeneficio;
                parametros.Add(CodBeneficio);
                SqlParameter CodTipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.BigInt);
                CodTipoEntrada.Value = pVenta.CodigoEntrada;
                parametros.Add(CodTipoEntrada);
                SqlParameter Cantidad = new SqlParameter("@CantidadEntradas", SqlDbType.Int);
                Cantidad.Value = pVenta.Cantidad;
                parametros.Add(Cantidad);
                SqlParameter Precio = new SqlParameter("@PrecioEntrada", SqlDbType.BigInt);
                Precio.Value = pVenta.Precio;
                parametros.Add(Precio);
                SqlParameter Comision = new SqlParameter("@ComisionVenta", SqlDbType.BigInt);
                Comision.Value = pVenta.Comision;
                parametros.Add(Comision);

                long ConfiguracionVenta = ejecutarSPScalar("[Transaccion].[spInsConfiguracionVentaBeneficio]", Conexiones.CN, parametros);

                if (ConfiguracionVenta > 0)
                {
                    foreach (string x in pVenta.ListaTickets)
                    {
                        InsertarTicketVentaBeneficio(x, pBeneficio, pVenta.CodigoEntrada);
                    }
                }
                else
                    throw new Exception("Error al insertar ConfiguracionVentaBeneficio");

                return ConfiguracionVenta;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void InsertarTicketVentaBeneficio(string pCodigoTicket, long CodBeneficio, long CodTipoEntrada)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            CodigoBeneficio.Value = CodBeneficio;
            parametros.Add(CodigoBeneficio);
            SqlParameter CodigoTicket = new SqlParameter("@codigoTicket", SqlDbType.VarChar);
            CodigoTicket.Value = pCodigoTicket;
            parametros.Add(CodigoTicket);
            SqlParameter TipoEntrada = new SqlParameter("@codigoTipoEntrada", SqlDbType.BigInt);
            TipoEntrada.Value = CodTipoEntrada;
            parametros.Add(TipoEntrada);

            long CodTicketVenta = ejecutarSPScalar("[Transaccion].[spInsTicketVentaBeneficiospInsTicketVentaBeneficio]", Conexiones.CN, parametros);
        }

        /// <summary>
        /// @Autor: Ivan Maiolino
        /// @Fecha Creacion: 26-05-2016
        /// @Descripción: Devuelve listado de configuracion de venta por beneficio (tipo entrada,precio,cantidad,comision), pCodBeneficio obligatorio.
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <returns>Listado de Configuracion de Venta Beneficio</returns>
        public List<ConfiguracionVentaBeneficio> ListarConfiguracionVentaPorBeneficio(int pCodBeneficio)
        {


            string CadenaSQL = "SELECT cvb.Cod_Beneficio,cvb.Cod_TipoEntrada,cvb.Cantidad,cvb.Precio,cvb.Comision,te.nombre ";
            CadenaSQL += "FROM Transaccion.ConfiguracionVentaBeneficio cvb ";
            CadenaSQL += "INNER JOIN Maestro.TipoEntrada te ON cvb.Cod_TipoEntrada = te.codigo WHERE cvb.Cod_Beneficio=" + pCodBeneficio;
            List<SqlParameter> parametros = new List<SqlParameter>();
            DataSet dsSolicitud = ejecutarConsultaOFuncion(CadenaSQL,
                                                            parametros, "ConfiguracionVentaBeneficio", Conexiones.CN);

            List<ConfiguracionVentaBeneficio> listaConfiguracion = new List<ConfiguracionVentaBeneficio>();
            
            listaConfiguracion.Clear();
            foreach (DataRow dr in dsSolicitud.Tables[0].Rows)
            {
                ConfiguracionVentaBeneficio objConf = new ConfiguracionVentaBeneficio();
                objConf.Cod_TipoEntrada = Convert.ToInt32(dr["Cod_TipoEntrada"]);
                objConf.Cantidad = Convert.ToInt32(dr["Cantidad"]);
                objConf.Precio = Convert.ToDouble(dr["Precio"]);
                objConf.Comision = Convert.ToDouble(dr["Comision"]);
                objConf.Descripcion = dr["nombre"].ToString();


                //Agregar a la lista
                listaConfiguracion.Add(objConf);

            }

            return listaConfiguracion;
        }

        /// <summary>
        /// @Autor: Miguel Ramirez
        /// @Fecha Creacion: 30/11/2016
        /// @Descripción: Obtienen una lista de beneficios por estatus, empresa tipo y descripcion.
        /// </summary>
        /// <param name="pDescripcionBeneficio">Filtro de descripcion del beneficio</param>
        /// <param name="pCodEstatus">Filtro de estatus del beneficio</param>
        /// <param name="pCodEmpresa">Filtro del codigo de la empresa del beneficio</param>
        /// <param name="pCodTipoBeneficio">Filtro del tipo de beneficio</param>
        /// <returns></returns>
        public List<Modelo.Beneficio> BuscarBeneficio(string pDescripcionBeneficio, long pCodEstatus, long pCodEmpresa, long pCodTipoBeneficio, long pSubdivision)
        {

            string consulta = @"SELECT b.[Cod_Beneficio]
                                 , b.[Cod_TipoBeneficio]
                                 , b.[Cod_Operador]
                                 , b.[Cod_Empresa]
                                 , b.[Cod_Estatus]
                                 , b.[Cod_Regla]
                                 , b.[Des_Beneficio]
                                 , b.[FechaCreacion]
                                 , b.[FechaVencimiento]
                                 , b.[FechaInicio]
                                 , b.[FechaEvento]
                                 , b.[CantidadKonects]
                                 , b.[CantidadDisponible]
                                 , b.[NumeroIntentosMaximos]
                                 ,  mdb.[Cod_MedioDifusion]
                                 ,  mdb.[Cod_Contenido]
                                 ,  c.[Des_Contenido]
                                 ,  c.[URL],i.[Imagen],i.[Cod_Imagen],cb.FK_Categoria
                                 
                                  FROM [Transaccion].[Beneficios] b 
                                 INNER JOIN Transaccion.MedioDifusionBeneficio mdb ON b.Cod_Beneficio = mdb.Cod_Beneficio 
                                 INNER JOIN Transaccion.Contenidos c ON mdb.Cod_Contenido = c.Cod_Contenido 
                                 INNER JOIN Transaccion.Imagenes i on i.Cod_Imagen = c.URL 
                                 INNER JOIN Transaccion.CategoriasBeneficio cb ON cb.FK_Beneficio= b.Cod_Beneficio 
                                 Inner join Maestro.SubDivisionTerritorial Sb on Sb.IdSubDivision = b.IdSubDivisionTerritorial
                                   WHERE 0=0 ";



            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (!String.IsNullOrWhiteSpace(pDescripcionBeneficio))
            {
                consulta += " AND b.Des_Beneficio like @Des_Beneficio";
                SqlParameter des_Beneficio = new SqlParameter();
                des_Beneficio.ParameterName = "@Des_Beneficio";
                des_Beneficio.Value = "%" + pDescripcionBeneficio + "%";
                parametros.Add(des_Beneficio);
            }

            if (pCodEstatus != 0)
            {
                consulta += " AND Cod_Estatus = @Cod_Estatus";
                SqlParameter cod_Estatus = new SqlParameter();
                cod_Estatus.ParameterName = "@Cod_Estatus";
                cod_Estatus.Value = pCodEstatus;
                parametros.Add(cod_Estatus);
            }


            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pCodTipoBeneficio != 0)
            {
                consulta += " AND Cod_TipoBeneficio = @Cod_TipoBeneficio";
                SqlParameter cod_TipoBeneficio = new SqlParameter();
                cod_TipoBeneficio.ParameterName = "@Cod_TipoBeneficio";
                cod_TipoBeneficio.Value = pCodTipoBeneficio;
                parametros.Add(cod_TipoBeneficio);
            }
            if (pSubdivision != 0)
            {
                consulta += " AND b.IdSubDivisionTerritorial = @SubDivision";
                SqlParameter cod = new SqlParameter();
                cod.ParameterName = "@SubDivision";
                cod.Value = pSubdivision;
                parametros.Add(cod);
            }


            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Beneficios", Conexiones.CN);

            List<Modelo.Beneficio> listaBeneficios = new List<Modelo.Beneficio>();

            foreach (DataRow dr in dsBeneficio.Tables["Beneficios"].Rows)
            {
                Modelo.Beneficio beneficio = new Modelo.Beneficio();
                beneficio.Codigo = int.Parse(dr["Cod_Beneficio"].ToString());

                beneficio.Titulo = dr["Des_Beneficio"].ToString();

                //Tipo Beneficio 
                beneficio.TipoBeneficio = new Modelo.TipoBeneficio();
                beneficio.TipoBeneficio.Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString());

                //Usuario creó la promoción
                beneficio.UsuarioCreador = new Modelo.Usuario();

                //OJO REVISAR
                beneficio.UsuarioCreador.Codigo = int.Parse(dr["Cod_Operador"].ToString());

                //Empresa
                beneficio.Empresa = new Modelo.Empresa();
                beneficio.Empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                //Contenido
                //beneficio.Contenido = new Modelo.Contenido();
                //beneficio.Contenido.Codigo = int.Parse(dr["Cod_Contenido"].ToString());

                //Estatus
                beneficio.Estatus = new Modelo.Estatus();
                beneficio.Estatus.Codigo = int.Parse(dr["Cod_Estatus"].ToString());

                //Regla
                beneficio.Regla = new Modelo.Regla();
                beneficio.Regla.Codigo = long.Parse(dr["Cod_Regla"].ToString());

                beneficio.Descripcion = dr["Des_Beneficio"].ToString();
                beneficio.FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString());
                beneficio.FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString());

                beneficio.FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString());

                beneficio.FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime());

                beneficio.KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString());

                //List<MedioDifusion> listMedios = new List<MedioDifusion>();
                Contenido newCont = new Contenido();
                newCont.Descripcion = dr["Des_Contenido"].ToString();
                newCont.imagen = ObtenerImagen(Convert.ToInt32(dr["Cod_Imagen"]));
                newCont.imagen.ValorImagen = ObtenerImagenByte(Convert.ToInt32(dr["Cod_Imagen"]));
                beneficio.Contenido = newCont;
                //MedioDifusion md = new MedioDifusion();
                //md.Contenido = newCont;

                //beneficio.Contenido = md.Contenido;


                //beneficio.Contenido.imagen.ValorImagen.

                listaBeneficios.Add(beneficio);
                beneficio.Categoria = int.Parse(dr["FK_Categoria"].ToString());
                beneficio.MaximosIntentos = int.Parse(dr["NumeroIntentosMaximos"].ToString());
                int tCanti = 0;
                int.TryParse(dr["CantidadDisponible"].ToString(), out tCanti);
                beneficio.CantidadDisponible = tCanti;

            }

            return listaBeneficios;

        }

        #endregion Beneficios




        #region SolicitudBeneficio

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 10-12-2018
        /// @Descripción: Procesos varios para aprobar la solicitud        
        /// </summary>
        /// <param name="pSolicitud"></param>
        /// <returns></returns>
        public void AprobarSolicitud(long pSolicitud)
        {

            try
            {
                List<SqlParameter> listaParametros = new List<SqlParameter>();

                //Des_Contenido
                SqlParameter cod_solicitud = new SqlParameter("@Cod_Solicitud", SqlDbType.BigInt);
                cod_solicitud.Value = pSolicitud;
                listaParametros.Add(cod_solicitud);


                ejecutarSPScalar("[Transaccion].[spAprobarSolicitudBeneficio]", Conexiones.CN, listaParametros);

                SolicitudBeneficio solicitud = ObtenerSolicitudBeneficio(pSolicitud, 0, "", 0, 0).FirstOrDefault();

                Usuario operador = ObtenerOperador(solicitud.Operador, "", "", "");

                string contenido = "<div style=\"text-align:center; \"><h1>Aprobación de Solicitud</h1></div><br><br><h4><strong>Se ha Aprobado su solicitud titulada: " + solicitud.Titulo + "</strong></h4><br><p>Su solicitud fue aprobada exitosamente y ya esta disponible en nuestra plataforma, para mas información sirvase de nuestro aplicativo o página administrativa, cualquer duda consulte con su Socio correspondiente</p>";

                EnviarCorreo(operador.Correo, "Rechazo de Solicitud", contenido);
            }
            catch(Exception exe)
            {
                throw (exe);
            }
            
        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 10-12-2018
        /// @Descripción: Procesos varios para rechazar la solicitud        
        /// </summary>
        /// <param name="pSolicitud"></param>
        /// <returns></returns>
        public void RechazarSolicitud(long pSolicitud, string pComentario)
        {
            SolicitudBeneficio solicitud = new SolicitudBeneficio();
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            

            string consulta = "UPDATE [Transaccion].[SolicitudesBeneficios] SET [Cod_Estatus] = "+SolicitudBeneficio.Rechazada+" WHERE Cod_Solicitud = " + pSolicitud;

            ejecutarEjecutarConsulta(consulta, listaParametros, Conexiones.CN);

            consulta = "SELECT [Cod_Operador] FROM [Transaccion].[SolicitudesBeneficios] WHERE Cod_Solicitud = " + pSolicitud;

            long cod_operador = ejecutarEjecutarConsulta(consulta, listaParametros, Conexiones.CN);

            Usuario operador = ObtenerOperador(cod_operador, "", "", "");

            string contenido = "<div style=\"text-align:center; \"><h1>Rechazo de Solicitud</h1></div><br><br><h4><strong>Se ha Rechazado su solicitud debido al siguiente motivo:</strong></h4><br><p>" + pComentario+"</p>";

            EnviarCorreo(operador.Correo, "Rechazo de Solicitud", contenido);

        }

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 10-12-2018
        /// @Descripción: Inserta los Datos de Venta de una SOlicitud en Los Campos de InformacionVenta
        /// </summary>
        /// <param name="pVenta","pSolicitud"></param>
        /// <returns></returns>
        public void InsertarVentaSolicitudBeneficio(Modelo.InformacionVenta pVenta, long pSolicitud)
        {
            if (pVenta.Cantidad <= 0)
                throw new Exception("Cantidad Incorrecta");
            if (pSolicitud <= 0)
                throw new Exception("Codigo Beneficio Incorrecto");
            if (pVenta.CodigoEntrada < 0)
                throw new Exception("Codigo de Entrada Incorrecto");
            if (pVenta.ListaTickets == null || pVenta.ListaTickets.Count <= 0)
                throw new Exception("No hay items en la lista de tickets");
            //if (pVenta.ListaTickets.Count != pVenta.Cantidad)
            //    throw new Exception("La cantidad de entradas especificada debe coincidir con la cantidad de tickets ingresados");

            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();

                SqlParameter CodSolicitud = new SqlParameter("@Cod_Solicitud", SqlDbType.BigInt);
                CodSolicitud.Value = pSolicitud;
                parametros.Add(CodSolicitud);
                SqlParameter CodTipoEntrada = new SqlParameter("@Cod_TipoEntrada", SqlDbType.BigInt);
                CodTipoEntrada.Value = pVenta.CodigoEntrada;
                parametros.Add(CodTipoEntrada);
                SqlParameter Cantidad = new SqlParameter("@Cantidad", SqlDbType.Int);
                Cantidad.Value = pVenta.Cantidad;
                parametros.Add(Cantidad);
                SqlParameter Precio = new SqlParameter("@Precio", SqlDbType.BigInt);
                Precio.Value = pVenta.Precio;
                parametros.Add(Precio);


                string consulta = "INSERT INTO [Transaccion].[SolicitudVentaBeneficio] ([Cod_Solicitud],[Cod_TipoEntrada],[Cantidad],[Precio]) " +
                    "VALUES(@Cod_Solicitud,@Cod_TipoEntrada,@Cantidad,@Precio)";

                ejecutarEjecutarConsulta(consulta, parametros, Conexiones.CN);


                foreach (string x in pVenta.ListaTickets)
                {
                    InsertarTicketSolicitudVentaBeneficio(x, pSolicitud);
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void InsertarTicketSolicitudVentaBeneficio(string pCodigoTicket, long CodBeneficio)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoBeneficio = new SqlParameter("@Cod_Solicitud", SqlDbType.BigInt);
            CodigoBeneficio.Value = CodBeneficio;
            parametros.Add(CodigoBeneficio);
            SqlParameter CodigoTicket = new SqlParameter("@CodigoBarra", SqlDbType.VarChar);
            CodigoTicket.Value = pCodigoTicket;
            parametros.Add(CodigoTicket);
            SqlParameter Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            Konectado.Value = 0;
            parametros.Add(Konectado);
            SqlParameter Cod_Tipo = new SqlParameter("@Cod_Tipo", SqlDbType.BigInt);
            Cod_Tipo.Value = 4;
            parametros.Add(Cod_Tipo);

            string consulta = "INSERT INTO [Transaccion].[SolicitudCodigoBeneficio] ([Cod_Solicitud],[Cod_Konectado],[CodigoBarra],[Cod_Tipo]) " +
                    "VALUES(@Cod_Solicitud,@CodigoBarra,@Cod_Konectado,@Cod_Tipo)";

            ejecutarEjecutarConsulta(consulta, parametros, Conexiones.CN);
        }
        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de solicitudKonectados
        /// </summary>
        /// <param name="pSolicitud"></param>
        /// <returns></returns>
        public void InsertarSolicitudBeneficioKonectado(Modelo.BeneficioKonectado pBeneficioKonectado, long pCodSolicitud, List<string> pCodigos, int pTipo)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            bool barra = (pTipo == 2) ? true : false;

            DataSet ds = DataSetCodigosXML(pCodigos, barra);

            //Cod_Beneficio
            SqlParameter cod_Solicitud = new SqlParameter("@Cod_Solicitud", SqlDbType.BigInt);
            cod_Solicitud.Value = pCodSolicitud;
            listaParametros.Add(cod_Solicitud);


            //@Cod_Konectado
            //SqlParameter Barra = new SqlParameter("@Barra", SqlDbType.TinyInt);
            //Barra.Value = (barra) ? 1 : 0;
            //listaParametros.Add(Barra);

            //Cod_Estatus
            //SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            //cod_Estatus.Value = pBeneficioKonectado.Estatus.Codigo;
            //listaParametros.Add(cod_Estatus);

            //Cod_TipoEvento
            //SqlParameter cod_TipoEvento = new SqlParameter("@Cod_TipoEvento", SqlDbType.BigInt);
            //cod_TipoEvento.Value = pBeneficioKonectado.Evento.Tipo.Codigo;
            //listaParametros.Add(cod_TipoEvento);

            //Ind_Aplicado
            //SqlParameter ind_Aplicado = new SqlParameter("@Ind_Aplicado", SqlDbType.Bit);
            //ind_Aplicado.Direction = ParameterDirection.Input;
            //ind_Aplicado.Value = pBeneficioKonectado.Aplicado;
            //listaParametros.Add(ind_Aplicado);

            SqlParameter tipo = new SqlParameter("@Cod_Tipo", SqlDbType.Int);
            tipo.Value = pTipo;
            listaParametros.Add(tipo);


            string consulta = "INSERT INTO [Transaccion].[SolicitudCodigoBeneficio] ([Cod_Solicitud],[Cod_Konectado],[CodigoBarra],[Cod_Tipo]) " +
                    "VALUES(@Cod_Solicitud,@CodigoBarra,@Cod_Konectado,@Cod_Tipo)";

            if (pTipo == 2)
            {
                SqlParameter Cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                Cod_Konectado.Direction = ParameterDirection.Input;
                Cod_Konectado.Value = 0;
                listaParametros.Add(Cod_Konectado);
                List<SqlParameter> auxiliar = new List<SqlParameter>();
                foreach (var item in pCodigos)
                {
                    auxiliar.Clear();
                    auxiliar = listaParametros;
                    SqlParameter CodigoBarra = new SqlParameter("@CodigoBarra", SqlDbType.VarChar);
                    CodigoBarra.Direction = ParameterDirection.Input;
                    CodigoBarra.Value = item;
                    auxiliar.Add(CodigoBarra);


                    ejecutarEjecutarConsulta(consulta, auxiliar, Conexiones.CN);


                }

                
            }
            else
            {
                SqlParameter CodigoBarra = new SqlParameter("@CodigoBarra", SqlDbType.VarChar);
                CodigoBarra.Direction = ParameterDirection.Input;
                CodigoBarra.Value = "";
                listaParametros.Add(CodigoBarra);
                List<SqlParameter> auxiliar = new List<SqlParameter>();
                foreach (var item in pCodigos)
                {
                    auxiliar.Clear();
                    auxiliar = listaParametros;
                    SqlParameter Cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
                    Cod_Konectado.Direction = ParameterDirection.Input;
                    Cod_Konectado.Value = Convert.ToInt64(item);
                    auxiliar.Add(Cod_Konectado);


                    ejecutarEjecutarConsulta(consulta, auxiliar, Conexiones.CN);

                }
            }


            

            //SqlParameter codigos = new SqlParameter("@XMLcodigos", SqlDbType.Xml);
            //codigos.Value = ds.GetXml();
            //listaParametros.Add(codigos);



            //Insertar
            //pBeneficioKonectado.Codigo = ejecutarSPScalar("[Transaccion].[spInsSolicitudBeneficioKonectado]", Conexiones.CN, listaParametros);
        }
            /// <summary>
            /// @Autor: Jesus Reyes
            /// @Fecha Creacion: 
            /// @Descripción: Permite insertar un registro en la tabla de Solicitud Beneeficio
            /// </summary>
            /// <param name="pSolicitud"></param>
            /// <returns></returns>
        public long InsertarSolicitudBeneficio(Modelo.SolicitudBeneficio pSolicitud, List<string> codigos, List<Konectado> konectados)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_Empresa
            SqlParameter cod_Empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            cod_Empresa.Value = pSolicitud.Empresa.Codigo;
            listaParametros.Add(cod_Empresa);

            //@Cod_Operador
            SqlParameter cod_Operador = new SqlParameter("@Cod_Operador", SqlDbType.BigInt);
            cod_Operador.Value = pSolicitud.Operador;
            listaParametros.Add(cod_Operador);

            //Tipo Beneficio
            SqlParameter cod_TipoBeneficio = new SqlParameter("@Cod_TipoBeneficio", SqlDbType.TinyInt);
            cod_TipoBeneficio.Value = pSolicitud.TipoBeneficio.Codigo;
            listaParametros.Add(cod_TipoBeneficio);


            //@Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pSolicitud.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //FechaInicio
            SqlParameter fechaInicio = new SqlParameter("@FechaInicio", SqlDbType.DateTime);
            fechaInicio.Direction = ParameterDirection.Input;
            fechaInicio.Value = pSolicitud.FechaInicio;
            listaParametros.Add(fechaInicio);


            //FechaVencimiento
            SqlParameter fechaVencimiento = new SqlParameter("@FechaFin", SqlDbType.DateTime);
            fechaVencimiento.Direction = ParameterDirection.Input;
            fechaVencimiento.Value = pSolicitud.FechaFin;
            listaParametros.Add(fechaVencimiento);

            //FechaEvento
            SqlParameter fechaEvento= new SqlParameter("@FechaEvento", SqlDbType.DateTime);
            fechaVencimiento.Direction = ParameterDirection.Input;
            fechaVencimiento.Value = pSolicitud.FechaEvento;
            listaParametros.Add(fechaVencimiento);

            //Titulo
            SqlParameter tit_Beneficio = new SqlParameter("@Titulo", SqlDbType.VarChar, 150);
            tit_Beneficio.Direction = ParameterDirection.Input;
            tit_Beneficio.Value = pSolicitud.Titulo;
            listaParametros.Add(tit_Beneficio);

            //Descripcion
            SqlParameter des_Beneficio = new SqlParameter("@Descripcion", SqlDbType.VarChar, 500);
            des_Beneficio.Direction = ParameterDirection.Input;
            des_Beneficio.Value = pSolicitud.Descipcion;
            listaParametros.Add(des_Beneficio);

            //Imagen
            SqlParameter imagen = new SqlParameter("@Imagen", SqlDbType.Image);
            imagen.Value = pSolicitud.Imagen;
            listaParametros.Add(imagen);

            //Regla
            SqlParameter regla = new SqlParameter("@Cod_Regla", SqlDbType.Int);
            imagen.Value = pSolicitud.Regla.Codigo;
            listaParametros.Add(imagen);


            //@CantidadKonects
            SqlParameter cantidadKonects = new SqlParameter("@CantidadKonects", SqlDbType.Decimal);
            cantidadKonects.Direction = ParameterDirection.Input;
            cantidadKonects.Value = pSolicitud.Konects;
            listaParametros.Add(cantidadKonects);

            //@CantPersonas
            SqlParameter cantidadPersonas = new SqlParameter("@CantPersonas", SqlDbType.Decimal);
            cantidadPersonas.Direction = ParameterDirection.Input;
            cantidadPersonas.Value = pSolicitud.CantidadInicial;
            listaParametros.Add(cantidadPersonas);

            //@CantPersonas
            SqlParameter categoria = new SqlParameter("@Categoria", SqlDbType.Int);
            categoria.Direction = ParameterDirection.Input;
            categoria.Value = pSolicitud.Categoria;
            listaParametros.Add(categoria);

            //@CantPersonas
            SqlParameter intentos = new SqlParameter("@NumeroIntentosMaximos", SqlDbType.Int);
            intentos.Direction = ParameterDirection.Input;
            intentos.Value = 0;
            listaParametros.Add(intentos);

            //@IdSubdivision
            listaParametros.Add(new SqlParameter("@IdSubdivision",pSolicitud.IdSubdivision));

            //Insertar

            string consulta = "INSERT INTO [Transaccion].[SolicitudesBeneficios] ([Cod_Empresa],[Cod_Operador],[Cod_TipoBeneficio],[Cod_Estatus],[IdSubdivision],[FechaInicio],[FechaFin],[Titulo]," +
                "[Descripcion],[Imagen],[CantidadKonects],[CantidadPersonas],[Categoria],[Cod_Regla],[FechaEvento],[NumeroIntentosMaximos]) VALUES(@Cod_Empresa,@Cod_Operador,@Cod_TipoBeneficio,@Cod_Estatus,@IdSubdivision,@FechaInicio,@FechaFin" +
                ",@Titulo,@Descripcion,@Imagen,@CantidadKonects,@CantPersonas,@Categoria,@Cod_Regla,@FechaEvento,@NumeroIntentosMaximos)";

            ejecutarEjecutarConsulta(consulta, listaParametros, Conexiones.CN);

            //pSolicitud.Codigo = ejecutarSPScalar("[Transaccion].[spInsSolicitudBeneficio]", Conexiones.CN, listaParametros);


            if (konectados != null && konectados.Count > 0)
            {
                Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado
                {
                    Aplicado = false,
                    Solicitud = pSolicitud,
                    Estatus = new Modelo.Estatus()
                    {
                        Codigo = pSolicitud.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                    },
                    Evento = new Modelo.Evento()
                    {
                        Tipo = new Modelo.TipoEvento()
                        {
                            Codigo = Modelo.TipoEvento.PromocionMercadeo
                        }
                    },
                    IntentosRestantes = pSolicitud.CantidadInicial,
                    CodigoBarra = string.Empty
                };
                

                List<string> codigosKonectados = konectados.ConvertAll(ConvertidorKonectaCodigo);

                InsertarSolicitudBeneficioKonectado(beneficioKonectado, pSolicitud.Codigo, codigosKonectados, 1);

            }
            else
            {
                if (codigos != null)
                {
                    Modelo.Konectado konectadotmp = new Modelo.Konectado();
                    konectadotmp.Codigo = 0;
                    konectadotmp.NumeroDocumento = "0";

                    BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado()
                    {
                        Aplicado = false,
                        Solicitud = pSolicitud,
                        Estatus = new Modelo.Estatus()
                        {
                            Codigo = pSolicitud.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido,
                        },
                        Evento = new Modelo.Evento()
                        {
                            Tipo = new Modelo.TipoEvento()
                            {
                                Codigo = Modelo.TipoEvento.PromocionMercadeo
                            }

                        },
                        IntentosRestantes = pSolicitud.CantidadInicial,
                        CodigoBarra = "1"

                    };
                    

                    InsertarSolicitudBeneficioKonectado(beneficioKonectado, pSolicitud.Codigo, codigos, 2);

                }
                else //Verificar si hay konectados a los que aplica el beneficio e insertar
                {
                    if (pSolicitud.Beneficiados != null)
                    {
                        Modelo.BeneficioKonectado beneficioKonectado = new Modelo.BeneficioKonectado
                        {
                            Aplicado = false,
                            Solicitud = pSolicitud,
                            Estatus = new Modelo.Estatus()
                            {
                                Codigo = pSolicitud.TipoBeneficio.Codigo == Modelo.TipoBeneficio.Trivia ? Modelo.BeneficioKonectado.DispararCondicion : Modelo.BeneficioKonectado.Emitido
                            },
                            Evento = new Modelo.Evento()
                            {
                                Tipo = new Modelo.TipoEvento()
                                {
                                    Codigo = Modelo.TipoEvento.PromocionMercadeo
                                }
                            },
                            IntentosRestantes = pSolicitud.CantidadInicial,
                            CodigoBarra = ""
                        };
                        

                        List<string> codigosKonectados = pSolicitud.Beneficiados.ConvertAll(ConvertidorKonectaCodigo);

                        InsertarSolicitudBeneficioKonectado(beneficioKonectado, pSolicitud.Codigo, codigosKonectados, 3);

                    }
                }
            }
            foreach (var item in pSolicitud.ventas)
            {
                InsertarVentaSolicitudBeneficio(item, pSolicitud.Codigo);
            }
            


            InsertarKonectadoSolicitudBeneficio(pSolicitud.lKonectado, pSolicitud.Codigo);




            return pSolicitud.Codigo;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite actualizar un registro en la tabla de Solicitud Beneficio
        /// </summary>
        /// <param name="pSolicitud"></param>
        public void ActualizarSolicitudBeneficio(Modelo.SolicitudBeneficio pSolicitud)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_Empresa
            SqlParameter cod_SolicitudBeneficio = new SqlParameter("@Cod_SolicitudBeneficio", SqlDbType.Int);
            cod_SolicitudBeneficio.Value = pSolicitud.Codigo;
            listaParametros.Add(cod_SolicitudBeneficio);


            //Tipo Beneficio
            SqlParameter cod_TipoBeneficio = new SqlParameter("@Cod_TipoBeneficio", SqlDbType.TinyInt);
            cod_TipoBeneficio.Value = pSolicitud.TipoBeneficio.Codigo;
            listaParametros.Add(cod_TipoBeneficio);


            //@Cod_Estatus
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = pSolicitud.Estatus.Codigo;
            listaParametros.Add(cod_Estatus);

            //FechaInicio
            SqlParameter fechaInicio = new SqlParameter("@FechaInicio", SqlDbType.DateTime);
            fechaInicio.Direction = ParameterDirection.Input;
            fechaInicio.Value = pSolicitud.FechaInicio;
            listaParametros.Add(fechaInicio);


            //FechaVencimiento
            SqlParameter fechaVencimiento = new SqlParameter("@FechaFin", SqlDbType.DateTime);
            fechaVencimiento.Direction = ParameterDirection.Input;
            fechaVencimiento.Value = pSolicitud.FechaFin;
            listaParametros.Add(fechaVencimiento);

            //Titulo
            SqlParameter tit_Beneficio = new SqlParameter("@Titulo", SqlDbType.VarChar, 150);
            tit_Beneficio.Direction = ParameterDirection.Input;
            tit_Beneficio.Value = pSolicitud.Titulo;
            listaParametros.Add(tit_Beneficio);

            //Descripcion
            SqlParameter des_Beneficio = new SqlParameter("@Descripcion", SqlDbType.VarChar, 500);
            des_Beneficio.Direction = ParameterDirection.Input;
            des_Beneficio.Value = pSolicitud.Descipcion;
            listaParametros.Add(des_Beneficio);

            //Imagen
            SqlParameter imagen = new SqlParameter("@Imagen", SqlDbType.Image);
            des_Beneficio.Direction = ParameterDirection.Input;
            imagen.Value = pSolicitud.Imagen;
            listaParametros.Add(imagen);


            //@CantidadKonects
            SqlParameter cantidadKonects = new SqlParameter("@CantidadKonects", SqlDbType.Decimal);
            cantidadKonects.Direction = ParameterDirection.Input;
            cantidadKonects.Value = pSolicitud.Konects;
            listaParametros.Add(cantidadKonects);

            //@CantPersonas
            SqlParameter cantidadPersonas = new SqlParameter("@CantidadPersonas", SqlDbType.Decimal);
            cantidadPersonas.Direction = ParameterDirection.Input;
            cantidadPersonas.Value = pSolicitud.CantidadInicial;
            listaParametros.Add(cantidadPersonas);

            //Actualizar
            ejecutarSPScalar("[Transaccion].[spActSolicitudBeneficio]", Conexiones.CN, listaParametros);

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtienen una lista de konectados asociados a una solicitud de beneficio
        /// </summary>
        /// <param name="pCodigoProducto"></param>
        /// <param name="pCodigoPatron"></param>
        /// <param name="pCodigoPeriodo"></param>
        /// <returns></returns>
        public List<Modelo.Konectado> ObtenerKonectadoSolicitudBeneficio(long pCodigoProducto, long pCodigoPatron, int pCodigoPeriodo)
        {

            string consulta = @"
                                declare @fechaini as varchar(8)
                                declare @fechafin as varchar(21)
                                declare @idproducto as bigint
                                set @fechaini  = '20130101'
                                set @fechafin  = '20131231 23:59:00.000'
                                set @idproducto = " + pCodigoProducto + @"
                                select 
                                pai.idpatron, pai.idcliente
                                    from konecta_old..patronesanioindtest pai
                                inner join konecta_old..patronesidxaniotest pa on pai.idpatron = pa.id
                                inner join konecta_old..patronesaniotest pat on pat.idcliente = pai.idcliente
                                where pai.idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
                                and IdFecha between @fechaini and @fechafin)-- and pa.variables between 6 and 10
                                and idpatron in (select idpatron from
                                (select top 10 idpatron, count(*) as cantidad from Konecta_OLD..patronesanioindtest pai
                                inner join Konecta_OLD..patronesidxaniotest pa on pai.idpatron = pa.id
                                where idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
                                and IdFecha between @fechaini and @fechafin) --and pa.variables between 6 and 10
                                and idpatron = " + pCodigoPatron + @"
                                group by idpatron
                                order by 2 desc) tabla)
                                order by 2 desc";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();     

            //EJECUTAR CONSULTA
            DataSet dsSolicitud = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "KonectadoPatronbyProducto", Conexiones.CN);

            List<Modelo.Konectado> listaKonectado = new List<Modelo.Konectado>();

            foreach (DataRow dr in dsSolicitud.Tables["KonectadoPatronbyProducto"].Rows)
            {
                Modelo.Konectado konectado = new Modelo.Konectado();
                konectado.Codigo = long.Parse(dr["idcliente"].ToString());

                //Agregar a la lista
                listaKonectado.Add(konectado);

            }
            return listaKonectado;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene la población preseleccionada en una solicitud
        /// </summary>
        /// <param name="pCodSolicitudBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.Konectado> ObtenerPoblacionSolicitudBeneficio(long pCodSolicitudBeneficio)
        {
            string consulta = " SELECT "
	                        + " [Cod_SolicitudBeneficio]  "
	                        + " ,[Cod_Konectado]  "
	                        + " ,[NumeroDocumento]  "
	                        + " ,[Nombres]  "
                            + " ,[Apellidos]  "
                            + " FROM [Transaccion].[fnObtKonectadosSolicitudBeneficio] ( @Cod_SolicitudBeneficio)";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Cod_SolicitudBeneficio
            if (pCodSolicitudBeneficio != 0)
            {
                SqlParameter cod_SolicitudBeneficio = new SqlParameter();
                cod_SolicitudBeneficio.ParameterName = "@Cod_SolicitudBeneficio";
                cod_SolicitudBeneficio.Value = pCodSolicitudBeneficio;
                parametros.Add(cod_SolicitudBeneficio);
            }

            //EJECUTAR CONSULTA
            DataSet dsSolicitud = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "KonectadoSolicitudBeneficios", Conexiones.CN);

            List<Modelo.Konectado> listaSolicitudes = new List<Modelo.Konectado>();

            foreach (DataRow dr in dsSolicitud.Tables["KonectadoSolicitudBeneficios"].Rows)
            {
                Modelo.Konectado konectado = new Modelo.Konectado()
                {
                    Codigo = int.Parse(dr["Cod_SolicitudBeneficio"].ToString()),
                    NombreUsuario = dr["Nombres"].ToString(),
                    Apellidos = dr["Apellidos"].ToString(),
                    NumeroDocumento = dr["NumeroDocumento"].ToString()
                };
                //Agregar a la lista
                listaSolicitudes.Add(konectado);

            }
            return listaSolicitudes;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de solicitudes realizadas por las empresas asociadas
        /// </summary>
        /// <param name="pCodSolicitudBeneficio"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pTitulo"></param>
        /// <param name="pCodEstatus"></param>
        /// <param name="pCodTipoBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.SolicitudBeneficio> ObtenerSolicitudBeneficio(long pCodSolicitudBeneficio, long pCodEmpresa, string pTitulo,  long pCodEstatus, long pCodTipoBeneficio)
        {

            string consulta = "SELECT [Cod_SolicitudBeneficio]"
                            + " ,[Cod_Empresa]"
                            + " ,[Cod_Operador]"
                            + " ,[Cod_TipoBeneficio]"
                            + " ,[Cod_Estatus]"
                            + " ,[FechaInicio]"
                            + " ,[FechaFin]"
                            + " ,[Titulo]"
                            + ", [Descripcion]"
                            + " ,[Imagen]"
                            + " ,[CantidadKonects]"
                            + " ,[CantidadPersonas]"
                            + " FROM [Transaccion].[SolicitudesBeneficios]"
                            + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Cod_SolicitudBeneficio
            if (pCodSolicitudBeneficio != 0)
            {
                consulta += " AND Cod_SolicitudBeneficio = @Cod_SolicitudBeneficio";
                SqlParameter cod_SolicitudBeneficio = new SqlParameter();
                cod_SolicitudBeneficio.ParameterName = "@Cod_SolicitudBeneficio";
                cod_SolicitudBeneficio.Value = pCodSolicitudBeneficio;
                parametros.Add(cod_SolicitudBeneficio);
            }


            //Cod_Empresa
            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }


            //Titulo
            if (pTitulo != string.Empty)
            {
                consulta += " AND Titulo = @Titulo";
                SqlParameter titulo = new SqlParameter();
                titulo.ParameterName = "@Titulo";
                titulo.Value = pTitulo;
                parametros.Add(titulo);
            }

            //Cod_Empresa
            if (pCodEstatus != 0)
            {
                consulta += " AND Cod_Estatus = @Cod_Estatus";
                SqlParameter cod_Estatus = new SqlParameter();
                cod_Estatus.ParameterName = "@Cod_Estatus";
                cod_Estatus.Value = pCodEstatus;
                parametros.Add(cod_Estatus);
            }


            //Cod_Empresa
            if (pCodTipoBeneficio != 0)
            {
                consulta += " AND Cod_TipoBeneficio = @Cod_TipoBeneficio";
                SqlParameter cod_TipoBeneficio = new SqlParameter();
                cod_TipoBeneficio.ParameterName = "@Cod_TipoBeneficio";
                cod_TipoBeneficio.Value = pCodTipoBeneficio;
                parametros.Add(cod_TipoBeneficio);
            }


            //EJECUTAR CONSULTA
            DataSet dsSolicitud = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "SolicitudBeneficios", Conexiones.CN);

            List<Modelo.SolicitudBeneficio> listaSolicitudes = new List<Modelo.SolicitudBeneficio>();

            foreach (DataRow dr in dsSolicitud.Tables["SolicitudBeneficios"].Rows)
            {
                Modelo.SolicitudBeneficio solicitud = new Modelo.SolicitudBeneficio
                {
                    Codigo = int.Parse(dr["Cod_SolicitudBeneficio"].ToString()),

                    Empresa = new Modelo.Empresa()
                    {
                        Codigo = int.Parse(dr["Cod_Empresa"].ToString())
                    },
                    Solicitante = new Modelo.Usuario()
                    {
                        Codigo = int.Parse(dr["Cod_Operador"].ToString())
                    },
                    Operador = int.Parse(dr["Cod_Operador"].ToString()),
                    TipoBeneficio = new Modelo.TipoBeneficio()
                    {
                        Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString())
                    },
                    Estatus = new Modelo.Estatus()
                    {
                        Codigo = int.Parse(dr["Cod_Estatus"].ToString())
                    },
                    IdSubdivision = int.Parse(dr["IdSubdivision"].ToString()),
                    
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaFin = DateTime.Parse(dr["FechaFin"].ToString()),
                    Titulo = dr["Titulo"].ToString(),
                    Descipcion = dr["Descripcion"].ToString(),
                    Imagen = (byte[])dr["Imagen"],
                    Konects = decimal.Parse(dr["CantidadKonects"].ToString()),
                    CantidadInicial = int.Parse(dr["CantidadPersonas"].ToString()),
                    Categoria = int.Parse(dr["Categoria"].ToString()),
                    FechaEvento = DateTime.Parse(dr["FechaEvento"].ToString()),
                    Regla = new Regla()
                    {
                        Codigo = int.Parse(dr["Cod_Regla"].ToString())
                    } 


                };
                
                //Agregar a la lista
                listaSolicitudes.Add(solicitud);

            }
            return listaSolicitudes;
        }



        #endregion SolicitudBeneficio


        #region Evento

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de eventos 
        /// </summary>
        /// <param name="pEventoKonectado"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public long InsertarEventoKonectado(Modelo.Evento pEventoKonectado, long pCodKonectado, long pIdSubDivisionKonectado)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter cod_TipoEvento = new SqlParameter("@Cod_TipoEvento", SqlDbType.BigInt);
            cod_TipoEvento.Value = pEventoKonectado.Tipo.Codigo;
            listaParametros.Add(cod_TipoEvento);

            //@Cod_Operador
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_Konectado.Value = pCodKonectado;
            listaParametros.Add(cod_Konectado);

            //Cod_Empresa

            SqlParameter cod_Contenido = new SqlParameter("@Cod_Contenido", SqlDbType.BigInt);

            //if (EventoKonectado.Contenido == null)
            //    cod_Contenido.Value = DBNull.Value;
            //else
            cod_Contenido.Value = pEventoKonectado.Contenido == null ? DBNull.Value : (object)pEventoKonectado.Contenido.Codigo;
            
            listaParametros.Add(cod_Contenido);

            //@Cod_Operador
            SqlParameter codMedioDifusion = new SqlParameter("@Cod_MedioDifusion", SqlDbType.Int);
            codMedioDifusion.Value = pEventoKonectado.MedioDifusion.Codigo;
            listaParametros.Add(codMedioDifusion);            

            ////@Cod_Operador
            SqlParameter codSubDivision = new SqlParameter("@IdSubDivisionTerritorial", SqlDbType.Int);
            codSubDivision.Value = pIdSubDivisionKonectado;
            listaParametros.Add(codSubDivision);

            //Insertar
            pEventoKonectado.Codigo = ejecutarSPScalar("[Transaccion].[spInsEventoKonectado]", Conexiones.CN, listaParametros);

            return pEventoKonectado.Codigo;
        }

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de eventos ejecutados por un konectado
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public List<Modelo.Evento> ObtenerEventosKonectado(long pCodKonectado)
        {

            string consulta = "SELECT TOP 10 [Cod_EventoKonectado] "
                              + " ,[Cod_TipoEvento] "
                              + " ,[Cod_Konectado] "
                              + " ,[Cod_Contenido] "
                              + " ,[Cod_MedioDifusion] "
                              + " ,[Fecha] "
                              + " FROM [Transaccion].[EventosKonectados] "
                              + " WHERE [Cod_Konectado] = " + pCodKonectado.ToString();
                              

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Eventos", Conexiones.CN);

            List<Modelo.Evento> listaEventos = new List<Modelo.Evento>();

            foreach (DataRow dr in dsBeneficio.Tables["Eventos"].Rows)
            {
                Modelo.Evento evento = new Modelo.Evento();

                evento.Codigo = int.Parse(dr["Cod_EventoKonectado"].ToString());

                //Tipo Beneficio 
                evento.Tipo = new Modelo.TipoEvento();
                evento.Tipo.Codigo = int.Parse(dr["Cod_TipoEvento"].ToString());

                //Codigo Contenido
                evento.Contenido = new Modelo.Contenido();
                evento.Contenido.Codigo = int.Parse(dr["Cod_Contenido"].ToString());

                //Medio Difusion
                evento.MedioDifusion = new Modelo.MedioDifusion();
                evento.MedioDifusion.Codigo = int.Parse(dr["Cod_MedioDifusion"].ToString());
                

                //Fecha
                evento.Fecha = DateTime.Parse(dr["Fecha"].ToString());

                listaEventos.Add(evento);

            }

            return listaEventos;
        }

        #endregion Evento



        #region Contenido


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Obtiene un objeto contenido por su código
        /// </summary>
        /// <param name="pCodContenido"></param>
        /// <returns></returns>
        public List<Modelo.Contenido> ObtenerContenido(long pCodContenido)
        {

            string consulta = "SELECT [Cod_Contenido]"
                                + ", [Des_Contenido]"
                                + ", [CantidadKonects]"
                                + ", [URL]"
                                + " FROM [Transaccion].[Contenidos]"
                                + "  WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodContenido != 0)
            {
                consulta += " AND Cod_Contenido = @Cod_Contenido";
                SqlParameter cod_Contenido = new SqlParameter();
                cod_Contenido.ParameterName = "@Cod_Contenido";
                cod_Contenido.Value = pCodContenido;
                parametros.Add(cod_Contenido);
            }


            //EJECUTAR CONSULTA
            DataSet dsBeneficio = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Contenidos", Conexiones.CN);

            List<Modelo.Contenido> listaContenido = new List<Modelo.Contenido>();

            foreach (DataRow dr in dsBeneficio.Tables["Contenidos"].Rows)
            {
                Modelo.Contenido contenido = new Modelo.Contenido();
                contenido.Codigo = int.Parse(dr["Cod_Contenido"].ToString());
                contenido.Descripcion = dr["Des_Contenido"].ToString();
                contenido.CantidadKonects = decimal.Parse(dr["CantidadKonects"].ToString());
                //if (dr["Imagen"] != System.DBNull.Value)
                    //contenido.Imagen = (byte[])dr["Imagen"];

                //Cambio Osmary por actualización del modelo
                //contenido.URL = dr["URL"].ToString();
                long value= 0;
                long.TryParse(dr["URL"].ToString(), out value);
                contenido.imagen = ObtenerImagen(value);
                //contenido.imagen = new Modelo.Imagen() { Codigo = value };
                //contenido.byImagen = contenido.imagen.ValorImagen;
                listaContenido.Add(contenido);

            }
            return listaContenido;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto Contenido obtenido por el código del beneficio y el medio de difusión
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pCodMedioDifusion"></param>
        /// <returns></returns>
        public Modelo.Contenido ObtenerContenidoBeneficio(long pCodBeneficio, long pCodMedioDifusion)
        {

            Modelo.Contenido contRes = null;

            string consulta = @"select tc.* from Transaccion.Contenidos tc inner join Transaccion.MedioDifusionBeneficio mdb on mdb.Cod_Contenido = tc.Cod_Contenido where mdb.Cod_Beneficio = @beneficio and mdb.Cod_MedioDifusion = @medio";
            Modelo.Imagen vImagen = new Modelo.Imagen();

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();
            SqlParameter cod_beneficio = new SqlParameter();
            cod_beneficio.ParameterName = "@beneficio";
            cod_beneficio.Value = pCodBeneficio;
            parametros.Add(cod_beneficio);

            SqlParameter cod_medio = new SqlParameter();
            cod_medio.ParameterName = "@medio";
            cod_medio.Value = pCodMedioDifusion;
            parametros.Add(cod_medio);

            //EJECUTAR CONSULTA
            DataSet dsContent = ejecutarConsultaOFuncion(consulta, parametros, "contenido", Conexiones.CN);

            if (dsContent.Tables["contenido"].Rows.Count > 0)
            {
                DataRow drC = dsContent.Tables["contenido"].Rows[0];

                contRes = new Modelo.Contenido() { 
                    Codigo = long.Parse(drC["Cod_Contenido"].ToString()),
                    Descripcion = drC["des_contenido"].ToString(),
                    URL = drC["URL"].ToString()
                };

            }
            return contRes;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta una lista de konectados asocidos a una solicitud de beneficio
        /// </summary>
        /// <param name="plKonectado"></param>
        /// <param name="pIdSolicitudBeneficio"></param>
        public void InsertarKonectadoSolicitudBeneficio(List<Modelo.Konectado> plKonectado, long pIdSolicitudBeneficio)
        {


            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //lKonectado.Add(new Modelo.Konectado()
            //{
            //    Codigo = 1713433
            //});
            foreach (Modelo.Konectado item in plKonectado)
	        {
                listaParametros = new List<SqlParameter>();
                //Des_Contenido
                SqlParameter cod_SolicitudBeneficio = new SqlParameter("@Cod_SolicitudBeneficio", SqlDbType.BigInt);
                cod_SolicitudBeneficio.Value = pIdSolicitudBeneficio;
                listaParametros.Add(cod_SolicitudBeneficio);

                //@CantidadKonects
                SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.Int);
                cod_Konectado.Value = item.Codigo;
                listaParametros.Add(cod_Konectado);

                ejecutarSPScalar("[Maestro].[spInsKonectadoSolicitudBeneficio]", Conexiones.CN, listaParametros);

	        }            
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de Contenido
        /// </summary>
        /// <param name="pContenido"></param>
        /// <returns></returns>
        public long InsertarContenido(Modelo.Contenido pContenido)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Des_Contenido
            SqlParameter des_Contenido = new SqlParameter("@Des_Contenido", SqlDbType.VarChar);
            des_Contenido.Value = pContenido.Descripcion;
            listaParametros.Add(des_Contenido);

            //@CantidadKonects
            SqlParameter cantidadKonects = new SqlParameter("@CantidadKonects", SqlDbType.Decimal);
            cantidadKonects.Value = pContenido.CantidadKonects;
            listaParametros.Add(cantidadKonects);

            //Imagen
            SqlParameter uRL = new SqlParameter("@URL", SqlDbType.VarChar);
            //Cambio Osmary por actualización del modelo
            //URL.Value = Contenido.URL;
            uRL.Value = pContenido.imagen == null ? 0: pContenido.imagen.Codigo;
            listaParametros.Add(uRL);

            //Insertar
            pContenido.Codigo = ejecutarSPScalar("[Transaccion].[spInsContenido]", Conexiones.CN, listaParametros);

            return pContenido.Codigo;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite actualizar un registro en la tabla de Contenidos
        /// </summary>
        /// <param name="pContenido"></param>
        public void ActualizarContenido(Modelo.Contenido pContenido)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_Contenido
            SqlParameter cod_Contenido = new SqlParameter("@Cod_Contenido", SqlDbType.BigInt);
            cod_Contenido.Value = pContenido.Codigo;
            listaParametros.Add(cod_Contenido);

            //Descripcion
            SqlParameter des_Contenido = new SqlParameter("@Des_Contenido", SqlDbType.VarChar);
            des_Contenido.Value = pContenido.Descripcion;
            listaParametros.Add(des_Contenido);

            //Imagen
            SqlParameter url = new SqlParameter("@URL", SqlDbType.VarChar);
            url.Value = pContenido.URL;
            listaParametros.Add(url);

            ejecutarSPScalar("[Transaccion].[spActContenido]", Conexiones.CN, listaParametros);
        }




        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de Imagenes
        /// </summary>
        /// <param name="pImagen"></param>
        /// <returns></returns>
        public long InsertarImagen(byte[] pImagen)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Imagen
            SqlParameter imagenInsertar = new SqlParameter("@Imagen", SqlDbType.Image);
            imagenInsertar.Value = pImagen;
            listaParametros.Add(imagenInsertar);

            //Insertar
            return ejecutarSPScalar("[Transaccion].[spInsImagen]", Conexiones.CN, listaParametros);
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite actualizar un registro en la tabla de imagenes
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pImagenbyte"></param>
        public void ActualizarImagen(long pCodigo, byte[] pImagenbyte)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Imagen
            SqlParameter cod_imagen = new SqlParameter("@Cod_Imagen", SqlDbType.BigInt);
            cod_imagen.Value = pCodigo;
            listaParametros.Add(cod_imagen);

            //Imagen
            SqlParameter imagen = new SqlParameter("@Imagen", SqlDbType.Image);
            imagen.Value = pImagenbyte;
            listaParametros.Add(imagen);

            //Actualizar
            ejecutarSPScalar("[Transaccion].[spActImagen]", Conexiones.CN, listaParametros);
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto imagen por su código
        /// </summary>
        /// <param name="pCodImagen"></param>
        /// <returns></returns>
        public Modelo.Imagen ObtenerImagen(long pCodImagen) {

            string consulta= @"SELECT [Cod_Imagen],[Imagen] FROM [Transaccion].[Imagenes] Where 0=0";
            Modelo.Imagen vImagen = new Modelo.Imagen();

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (pCodImagen != 0)
            {
                consulta += " AND Cod_Imagen = @Cod_Imagen";
                SqlParameter cod_Contenido = new SqlParameter();
                cod_Contenido.ParameterName = "@Cod_Imagen";
                cod_Contenido.Value = pCodImagen;
                parametros.Add(cod_Contenido);
            }
            //EJECUTAR CONSULTA
            DataSet dsImagen = ejecutarConsultaOFuncion(consulta, parametros, "Imagen", Conexiones.CN);

            if (dsImagen.Tables["Imagen"].Rows.Count > 0)
            {
                vImagen.Codigo = Convert.ToInt64(dsImagen.Tables["Imagen"].Rows[0]["Cod_Imagen"].ToString());
                vImagen.ValorImagen = null;
                vImagen.URL = ImagenURL + vImagen.Codigo; 

            }
            return vImagen;



        
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto imagen con el cambo de byte lleno
        /// </summary>
        /// <param name="pCodImagen"></param>
        /// <returns></returns>
        public Modelo.Imagen ObtenerImagenbyArray(long pCodImagen)
        {

            string consulta = @"SELECT [Cod_Imagen],[Imagen] FROM [Transaccion].[Imagenes] Where 0=0";
            Modelo.Imagen vImagen = new Modelo.Imagen();

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (pCodImagen != 0)
            {
                consulta += " AND Cod_Imagen = @Cod_Imagen";
                SqlParameter cod_Contenido = new SqlParameter();
                cod_Contenido.ParameterName = "@Cod_Imagen";
                cod_Contenido.Value = pCodImagen;
                parametros.Add(cod_Contenido);
            }
            //EJECUTAR CONSULTA
            DataSet dsImagen = ejecutarConsultaOFuncion(consulta, parametros, "Imagen", Conexiones.CN);

            if (dsImagen.Tables["Imagen"].Rows.Count > 0)
            {
                vImagen.Codigo = Convert.ToInt64(dsImagen.Tables["Imagen"].Rows[0]["Cod_Imagen"].ToString());
                byte[] byteArray = (byte[])dsImagen.Tables["Imagen"].Rows[0]["Imagen"];
                vImagen.ValorImagen = byteArray;
            }
            return vImagen;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una imagen en un arreglo de byte
        /// </summary>
        /// <param name="pCodImagen"></param>
        /// <returns></returns>
        public byte[] ObtenerImagenByte(long pCodImagen)
        {

            string consulta = @"SELECT [Cod_Imagen],[Imagen]FROM [Transaccion].[Imagenes] Where 0=0";
            byte[] vImagen = null;
            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (pCodImagen != 0)
            {
                consulta += " AND Cod_Imagen = @Cod_Imagen";
                SqlParameter cod_Contenido = new SqlParameter();
                cod_Contenido.ParameterName = "@Cod_Imagen";
                cod_Contenido.Value = pCodImagen;
                parametros.Add(cod_Contenido);
            }
            //EJECUTAR CONSULTA
            DataSet dsImagen = ejecutarConsultaOFuncion(consulta, parametros, "Imagen", Conexiones.CN);

            if (dsImagen.Tables["Imagen"].Rows.Count > 0)
            {
                //vImagen = Encoding.UTF8.GetBytes(dsImagen.Tables["Imagen"].Rows[0]["Imagen"].ToString());
                vImagen = (byte[])dsImagen.Tables["Imagen"].Rows[0]["Imagen"];
            }
            return vImagen;
        }

        #endregion Contenido



        #region Operadores

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un objeto operador por su código o nombre de usuario
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pNombreUsuario"></param>
        /// <returns></returns>
        public Modelo.Usuario ObtenerOperador(long pCodOperador, string pNombreUsuario, string pCorreo, string pCedula)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();
            string consulta = "SELECT TOP 1 [Cod_Operador]"
                                                     + " ,[Nombres]"
                                                     + " ,[Apellidos]"
                                                     + " ,[Usuario]"
                                                     + " ,[Clave]"
                                                     + " ,[IndActivo] "
                                                     + " FROM Maestro.Operadores"
                                                     + " WHERE 0=0";
            //Parámetro Código del Operador
            if (pCodOperador != 0)
            {
                consulta += " AND Cod_Operador = @Cod_Operador";

                SqlParameter cod_Operador = new SqlParameter();
                cod_Operador.ParameterName = "@Cod_Operador";
                cod_Operador.Value = pCodOperador;
                parametros.Add(cod_Operador);
            }

            //Parámetro Nombre del usuario
            if (pNombreUsuario != "")
            {
                consulta += " AND Usuario = '" + pNombreUsuario + "'";
            }

            //Parámetro Correo del usuario
            if (pCorreo != "")
            {
                consulta += " AND Correo = '" + pCorreo + "'";
            }

            //Parámetro cedula del usuario
            if (pCedula != "")
            {
                consulta += " AND DNI = '" + pCedula + "'";
            }

            //Ejecutar Consulta
            DataSet dsUsuario = ejecutarConsultaOFuncion(consulta,
                                                         parametros, "Usuario", Conexiones.CN);
            Modelo.Usuario usuario = new Modelo.Usuario();

            if (dsUsuario.Tables["Usuario"].Rows.Count > 0)
            {
                //OJO REVISAR
                usuario.Codigo = long.Parse(dsUsuario.Tables["Usuario"].Rows[0]["Cod_Operador"].ToString());
                usuario.Nombre = dsUsuario.Tables["Usuario"].Rows[0]["Nombres"].ToString();
                usuario.Apellido = dsUsuario.Tables["Usuario"].Rows[0]["Apellidos"].ToString();
                usuario.UserName = dsUsuario.Tables["Usuario"].Rows[0]["Usuario"].ToString();
                usuario.Clave = dsUsuario.Tables["Usuario"].Rows[0]["Clave"].ToString();
                usuario.Activo = bool.Parse(dsUsuario.Tables["Usuario"].Rows[0]["IndActivo"].ToString());

                usuario.Rol = new Rol()
                {
                    Codigo = (usuario.UserName == "usrKonecta") ? 1 : 3,
                    Descripcion = (usuario.UserName == "usrKonecta") ? "Mercadeo" : "Aliado",
                    Activo = usuario.Activo
                };
            }
            else
            {
                //si el usuario no se encuentra en la tabla de operadores aqui se ejecutaria la funcion para comprobar en la tabla de Socios

            }

            return usuario;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de Operadores
        /// </summary>
        /// <param name="pOperador"></param>
        /// <returns></returns>
        public long InsertarOperador(Modelo.Usuario pOperador)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar);
            nombres.Value = pOperador.Nombre;
            listaParametros.Add(nombres);

            //@Cod_Operador
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar);
            apellidos.Value = pOperador.Apellido;
            listaParametros.Add(apellidos);

            //Cod_Empresa
            SqlParameter usuario = new SqlParameter("@Usuario", SqlDbType.VarChar);
            usuario.Value = pOperador.UserName;
            listaParametros.Add(usuario);

            //Cod_Empresa
            SqlParameter clave = new SqlParameter("@Clave", SqlDbType.VarChar);
            clave.Value = pOperador.Clave;
            listaParametros.Add(clave);

            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar);
            correo.Value = pOperador.Correo;
            listaParametros.Add(correo);

            SqlParameter dni = new SqlParameter("@DNI", SqlDbType.VarChar);
            dni.Value = pOperador.Cedula;
            listaParametros.Add(dni);

            SqlParameter telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            telefono.Value = pOperador.Telefono;
            listaParametros.Add(telefono);

            //Cod_Empresa
            SqlParameter indActivo = new SqlParameter("@IndActivo", SqlDbType.Bit);
            indActivo.Value = 1;
            listaParametros.Add(indActivo);

            //Insertar
            pOperador.Codigo = ejecutarSPScalar("[Maestro].[spInsOperador]", Conexiones.CN, listaParametros);

            return pOperador.Codigo;
        }

        #endregion Operadores

        #region Socios
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Permite insertar un registro en la tabla de Operadores
        /// </summary>
        /// <param name="pSocio"></param>
        /// <returns></returns>
        public long InsertarSocio(Modelo.Usuario pSocio, int pTerritorio)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar);
            nombres.Value = pSocio.Nombre;
            listaParametros.Add(nombres);

            //@Cod_Operador
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar);
            apellidos.Value = pSocio.Apellido;
            listaParametros.Add(apellidos);

            //Cod_Empresa
            SqlParameter usuario = new SqlParameter("@Usuario", SqlDbType.VarChar);
            usuario.Value = pSocio.UserName;
            listaParametros.Add(usuario);

            //Cod_Empresa
            SqlParameter clave = new SqlParameter("@Clave", SqlDbType.VarChar);
            clave.Value = pSocio.Clave;
            listaParametros.Add(clave);

            SqlParameter cedula = new SqlParameter("@DNI", SqlDbType.VarChar);
            cedula.Value = pSocio.Cedula;
            listaParametros.Add(cedula);

            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar);
            correo.Value = pSocio.Correo;
            listaParametros.Add(correo);

            SqlParameter telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            telefono.Value = pSocio.Telefono;
            listaParametros.Add(telefono);

            SqlParameter territorio = new SqlParameter("@CodTerritorio", SqlDbType.VarChar);
            territorio.Value = pTerritorio;
            listaParametros.Add(territorio);


            //Insertar
            pSocio.Codigo = ejecutarSPScalar("[Maestro].[spInsSocios]", Conexiones.CN, listaParametros);

            return pSocio.Codigo;
        }


        public Modelo.Usuario ObtenerSocio(long pCodigoSocio, string pCorreo, string pUsuario, string pCedula)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();


            SqlParameter codigo = new SqlParameter("@Cod_Socio", SqlDbType.VarChar);
            codigo.Value = pCodigoSocio;
            listaParametros.Add(codigo);

            SqlParameter correo = new SqlParameter("@correo", SqlDbType.VarChar);
            correo.Value = pCorreo;
            listaParametros.Add(correo);

            SqlParameter usuario = new SqlParameter("@usuario", SqlDbType.VarChar);
            usuario.Value = pUsuario;
            listaParametros.Add(usuario);

            SqlParameter cedula = new SqlParameter("@DNI", SqlDbType.VarChar);
            cedula.Value = pCedula;
            listaParametros.Add(cedula);


            //Obtener



            DataSet dsSocios = ejecutarConsultaOFuncion("SELECT [Cod_Socio],[Nombres],[Apellidos],[Usuario],[Clave],[DNI],[Correo],[Telefono],[Territorio],[Cod_Territorio],[IndActivo],[Id_Rol] int FROM [Maestro].[fnObtSocio] (@Cod_Socio, @correo, @usuario, @DNI)",
                                                           listaParametros, "Socios", Conexiones.CN);
            Modelo.Usuario socio = new Modelo.Usuario();

            if (dsSocios.Tables["Socios"].Rows.Count > 0)
            {

                socio.Codigo = long.Parse(dsSocios.Tables["Socios"].Rows[0]["Cod_Operador"].ToString());
                socio.Nombre = dsSocios.Tables["Socios"].Rows[0]["Nombres"].ToString();
                socio.Apellido = dsSocios.Tables["Socios"].Rows[0]["Apellidos"].ToString();
                socio.UserName = dsSocios.Tables["Socios"].Rows[0]["Usuario"].ToString();
                socio.Clave = dsSocios.Tables["Socios"].Rows[0]["Clave"].ToString();
                socio.Cedula = dsSocios.Tables["Socios"].Rows[0]["DNI"].ToString();
                socio.Activo = bool.Parse(dsSocios.Tables["Socios"].Rows[0]["IndActivo"].ToString());

                socio.Rol = new Rol()
                {
                    Codigo = 2,
                    Descripcion = "Socio",
                    Activo = socio.Activo,
                    Territorio = new Modelo.Territorio()
                    {
                        Codigo = int.Parse(dsSocios.Tables["Socios"].Rows[0]["Cod_Territorio"].ToString()),
                        Descripcion = dsSocios.Tables["Socios"].Rows[0]["Territorio"].ToString()
                    }
                };
            }

            return socio;
        }
        #endregion


        #region Maestros



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de productos del maestro de konecta por su código, referencia, categoría o marca
        /// </summary>
        /// <param name="pCodProducto"></param>
        /// <param name="pDesProducto"></param>
        /// <param name="pReferencia"></param>
        /// <param name="pCodCategoria"></param>
        /// <param name="pCodMarca"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Producto> ObtenerProducto(int pCodProducto, string pDesProducto, string pReferencia, int pCodCategoria, long pCodMarca)
        {


            string consulta = "SELECT [Cod_Producto]"
                            + " ,[Cod_Marca]"
                            + " ,[Cod_Categoria]"
                            + " ,[Des_Producto]"
                            + " ,[Referencia]"
                            + " FROM [Maestro].[Productos]"
                            + " WHERE 0=0 ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodProducto != 0)
            {
                consulta += " AND Cod_Producto = @Cod_Producto";
                SqlParameter cod_Producto = new SqlParameter();
                cod_Producto.ParameterName = "@Cod_Producto";
                cod_Producto.Value = pCodProducto;
                parametros.Add(cod_Producto);
            }

            if (pDesProducto != string.Empty)
            {
                consulta += " AND Des_Producto LIKE '" + pDesProducto + "%'";
                SqlParameter des_Producto = new SqlParameter();
                des_Producto.ParameterName = "Des_Producto";
                des_Producto.Value = pDesProducto;
                parametros.Add(des_Producto);
            }

            if (pReferencia != string.Empty)
            {
                consulta += " AND Referencia = @Referencia";
                SqlParameter referencia = new SqlParameter();
                referencia.ParameterName = "@Referencia";
                referencia.Value = pReferencia;
                parametros.Add(referencia);
            }

            if (pCodCategoria != 0)
            {
                consulta += " AND Cod_Categoria = @Cod_Categoria";
                SqlParameter cod_Categoria = new SqlParameter();
                cod_Categoria.ParameterName = "@Cod_Categoria";
                cod_Categoria.Value = pCodCategoria;
                parametros.Add(cod_Categoria);
            }


            if (pCodMarca != 0)
            {
                consulta += " AND Cod_Marca = @Cod_Marca";
                SqlParameter cod_Marca = new SqlParameter();
                cod_Marca.ParameterName = "@Cod_Marca";
                cod_Marca.Value = pCodMarca;
                parametros.Add(cod_Marca);
            }
            consulta += " ORDER BY Des_Producto";
            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Productos", Conexiones.CN);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE PRODUCTOS
            List<Konecta.Modelo.Producto> listaProductos = new List<Modelo.Producto>();

            foreach (DataRow dr in dsDiccionario.Tables["Productos"].Rows)
            {
                Konecta.Modelo.Producto producto = new Modelo.Producto();
                producto.Codigo = long.Parse(dr["Cod_Producto"].ToString());
                producto.Descripcion = dr["Des_Producto"].ToString();
                producto.Referencia = dr["Referencia"].ToString();
                producto.Marca = new Modelo.CodigoDescripcion();
                producto.Marca.Codigo = int.Parse(dr["Cod_Marca"].ToString());
                producto.Categoria = new Modelo.Categoria();
                if (dr["Cod_Categoria"].ToString() != string.Empty)
                    producto.Categoria.Codigo = long.Parse(dr["Cod_Categoria"].ToString());
                else
                    producto.Categoria.Codigo = 0;
                listaProductos.Add(producto);
            }

            return listaProductos;

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de Categorias del maestro de konecta por su código, Descripcion o padre
        /// </summary>
        /// <param name="pCodCategoria"></param>
        /// <param name="pDesCategoria"></param>
        /// <param name="pCodCategoriaPadre"></param>
        /// <param name="pHoja"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Categoria> ObtenerCategoria(int pCodCategoria, string pDesCategoria, int pCodCategoriaPadre, bool? pHoja)
        {
            
            string consulta = " SELECT [Cod_Categoria]"
                            + " ,[Des_Categoria]"
                            + " ,[Cod_CategoriaPadre]"
                            + " ,[Ind_UltimaCategoria]"
                            + " FROM [Maestro].[Categorias] WHERE 0=0";
            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodCategoria != 0)
            {
                consulta += " AND Cod_Categoria = @Cod_Categoria";
                SqlParameter cod_Categoria = new SqlParameter();
                cod_Categoria.ParameterName = "@Cod_Categoria";
                cod_Categoria.Value = pCodCategoria;
                parametros.Add(cod_Categoria);
            }

            if (pDesCategoria != string.Empty)
            {
                consulta += " AND Des_Categoria LIKE '" + pDesCategoria + "%'";
                //SqlParameter des_Categoria = new SqlParameter();
                //des_Categoria.ParameterName = "Des_Categoria";
                //des_Categoria.Value = Des_Categoria;
                //parametros.Add(des_Categoria);
            }

            if (pCodCategoriaPadre != 0)
            {
                consulta += " AND Cod_CategoriaPadre = @Cod_CategoriaPadre";
                SqlParameter cod_CategoriaPadre = new SqlParameter();
                cod_CategoriaPadre.ParameterName = "@Cod_CategoriaPadre";
                cod_CategoriaPadre.Value = pCodCategoriaPadre;
                parametros.Add(cod_CategoriaPadre);
            }

            if (pHoja != null)
            {
                consulta += " AND Ind_UltimaCategoria = @Ind_UltimaCategoria";
                SqlParameter ind_UltimaCategoria = new SqlParameter();
                ind_UltimaCategoria.ParameterName = "@Ind_UltimaCategoria";
                ind_UltimaCategoria.Value = pHoja;
                parametros.Add(ind_UltimaCategoria);
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Categorias", Conexiones.CN);


            //LLENAR INFORMACIÓN DEL DICCIONARIO DE CATEGORIAS
            List<Konecta.Modelo.Categoria> listaCategorias = new List<Modelo.Categoria>();

            foreach (DataRow dr in dsDiccionario.Tables["Categorias"].Rows)
            {
                Konecta.Modelo.Categoria categoria = new Modelo.Categoria();
                categoria.Codigo = long.Parse(dr["Cod_Categoria"].ToString());
                categoria.Descripcion = dr["Des_Categoria"].ToString();
                categoria.Padre = new Modelo.Categoria();
                categoria.Padre.Codigo = int.Parse(dr["Cod_CategoriaPadre"] == System.DBNull.Value ? "0" : dr["Cod_CategoriaPadre"].ToString());
                categoria.Hoja = bool.Parse(dr["Ind_UltimaCategoria"].ToString());
                listaCategorias.Add(categoria);
            }

            return listaCategorias;

        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de empresas del maestro de konecta por su código
        /// </summary>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pIndActiva"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Empresa> ObtenerEmpresa(int pCodEmpresa, bool? pIndActiva, long pTerritorio, bool pDetalles)
        {
            List<Empresa> Lista = new List<Empresa>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            string consulta = @"SELECT E.[Cod_Empresa]
                                  ,E.[Cod_Ramo]
	                              ,R.Des_Ramo
                                  ,[Cod_OperadorContacto]
                                  ,[Des_Empresa]
                                  ,[Rif]
                                  ,[Ind_Activa]
                                  ,E.[Direccion]
                                  ,[Telefono]
								  ,PE.[MostrarPublicidad]
                                  ,S.IdSubdivisionTerritorial
                              FROM [Maestro].[Empresas] E
                              left join Maestro.SubdivisionTerritorialxEmpresa S on S.Cod_Empresa = E.Cod_Empresa
							  left join Maestro.PerfilEmpresa PE on PE.Cod_Empresa =E.Cod_Empresa
                              inner join Maestro.Ramos R on R.Cod_Ramo = E.Cod_Ramo where (@CodEmpresa = 0 or E.Cod_Empresa = @CodEmpresa) and Ind_Activa = @Activo and  (S.IdSubdivisionTerritorial in(SELECT [IdSubdivision] FROM [Maestro].[SubdivisionTerritorialxTerritorio] where (IdTerritorio = @Territorio or @Territorio = 0) AND IndEstatus = 1))";
            //,isnull(PE.Cod_Perfil,0)
            SqlCommand[] command = new SqlCommand[2];
            command[0] = new SqlCommand(consulta, conexion);
            command[1] = new SqlCommand(@"SELECT [Cod_Perfil]
                                          ,[Cod_Empresa]
                                          ,[IdSubDivisionTerritorial]
                                          ,[Descripcion]
                                          ,[Direccion]
                                          ,[Correo]
                                          ,[URL]
                                          ,[cod_sucursal]
                                          ,[DirFacebook]
                                          ,[DirInstagram]
                                          ,[DirTwitter]
                                          ,[DirWeb]
                                          ,[MostrarPublicidad]
                                      FROM [Maestro].[PerfilEmpresa]", conexion);

            command[0].CommandType = CommandType.Text;
            command[1].CommandType = CommandType.Text;

            command[0].Parameters.Add(new SqlParameter { ParameterName = "@CodEmpresa", Value = pCodEmpresa });
            command[0].Parameters.Add(new SqlParameter { ParameterName = "@Activo", Value = pIndActiva == null ? true : pIndActiva });
            command[0].Parameters.Add(new SqlParameter { ParameterName = "@Territorio", Value = pTerritorio });

            try
            {
                SqlDataReader readerResult = command[0].ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
            {
                        var empresa = new Empresa();
                        empresa.Codigo = readerResult.IsDBNull(0) ? 0 : readerResult.GetInt32(0);
                        empresa.Ramo = new CodigoDescripcion() { Codigo = readerResult.IsDBNull(1) == true ? 0 : readerResult.GetInt32(1), Descripcion = readerResult.IsDBNull(2) == true ? "" : readerResult.GetString(2) };
                        empresa.OperadorContacto = new Usuario() { Codigo = readerResult.IsDBNull(3) == true ? 0 : readerResult.GetInt64(3) };
                        empresa.Descripcion = readerResult.IsDBNull(4)  ? "" : readerResult.GetString(4);
                        empresa.Rif = readerResult.IsDBNull(5)  ? "" : readerResult.GetString(5);
                        empresa.EsActiva = readerResult.IsDBNull(6)  ? false : readerResult.GetBoolean(6);
                        empresa.Direccion = readerResult.IsDBNull(7)  ? "" : readerResult.GetString(7);
                        empresa.Telefono = readerResult.IsDBNull(8) ? "" : readerResult.GetString(8);
                        empresa.guiaurbana = readerResult.IsDBNull(9) ? false : readerResult.GetInt32(9) == 0 ? false:true;
                        empresa.IdSubdivision = readerResult.IsDBNull(10) ? 0 : readerResult.GetInt32(10);
                        empresa.MiPerfilAliado = new PerfilAliado();
                        if (!Lista.Exists(x => x.Codigo == empresa.Codigo))
                        {
                            Lista.Add(empresa);
                        }
                    }
                }
            }
            catch (Exception ex)
                {
                throw new Exception("Error Obteniendo las empresas", ex);
                }
            finally
            {
                conexion.Close();

            }
            return Lista;

        }

        public List<Konecta.Modelo.Empresa> ObtenerEmpresaLight(int pCodEmpresa, bool? pIndActiva)
        {

            string consulta = " SELECT [Cod_Empresa] "
                            + " ,[Cod_Ramo]"
                            + " ,[Cod_OperadorContacto]"
                            + " ,[Des_Empresa]"
                            + " ,[Rif]"
                            + " ,[Ind_Activa]"
                            + " ,[Direccion]"
                            + " ,[Telefono]"
                            + " FROM [Maestro].[Empresas] WHERE 0=0 ";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (pCodEmpresa != 0)
            {
                consulta += " AND Cod_Empresa = @Cod_Empresa";
                SqlParameter cod_Empresa = new SqlParameter();
                cod_Empresa.ParameterName = "@Cod_Empresa";
                cod_Empresa.Value = pCodEmpresa;
                parametros.Add(cod_Empresa);
            }

            if (pIndActiva != null)
            {
                consulta += " AND [Ind_Activa] = @Ind_Activa";
                SqlParameter ind_Activa = new SqlParameter();
                ind_Activa.ParameterName = "@Ind_Activa";
                ind_Activa.Value = pIndActiva;
                parametros.Add(ind_Activa);
            }
            consulta += " ORDER BY Des_Empresa";

            //EJECUTAR CONSULTA
            DataSet dsEmpresa = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Empresa", Conexiones.CN);

            List<Modelo.Empresa> listaEmpresas = new List<Modelo.Empresa>();

            foreach (DataRow dr in dsEmpresa.Tables["Empresa"].Rows)
            {
                Konecta.Modelo.Empresa empresa = new Modelo.Empresa();


                empresa.Codigo = int.Parse(dr["Cod_Empresa"].ToString());

                //Ramo
                empresa.Ramo = new Modelo.CodigoDescripcion();
                empresa.Ramo.Codigo = int.Parse(dr["Cod_Ramo"].ToString());

                //Operador de Contacto
                empresa.OperadorContacto = new Modelo.Usuario();
                empresa.OperadorContacto.Codigo = int.Parse(dr["Cod_OperadorContacto"].ToString());
                empresa.EsActiva = bool.Parse(dr["Ind_Activa"].ToString());
                empresa.Descripcion = dr["Des_Empresa"].ToString().ToUpper();
                empresa.Rif = dr["Rif"].ToString();
                empresa.Telefono = dr["Telefono"].ToString();
                empresa.Direccion = dr["Direccion"].ToString();

                listaEmpresas.Add(empresa);
            }
            return listaEmpresas;

        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 08/04/2016
        /// @Descripción: Obtener Items en Carrito de Compras
        /// </summary>
        /// <param name="pVenta"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public List<Modelo.BeneficioCompra> ObtenerItemsCarritoCompraKonectado(long pCodKonectado, int pTipoBeneficio = 0)
        {
            string consulta = "SELECT 	[CodBeneficio], [Cod_TipoBeneficio], [Des_Beneficio], [Cod_Empresa], [Des_Empresa], [Des_Contenido], [URL], [CantidadKonects], [CantDisponible], "
                + "[FechaInicio], [FechaVencimiento], [FechaEvento], [Cod_Estatus], [CantidadBeneficiados],	[Cod_Categoria], [CantidadEntradas], [TipoEntrada], [NombreEntrada], [PrecioEntrada], [ComisionEntrada] FROM [Transaccion].[fnObtBeneficiosCarritoCompraKonectado](@CodigoKonectado, @TipoBeneficio)";
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoKonectado = new SqlParameter("@CodigoKonectado", SqlDbType.BigInt);
            CodigoKonectado.Value = pCodKonectado;
            parametros.Add(CodigoKonectado);

            SqlParameter TipoBeneficio = new SqlParameter("@TipoBeneficio", SqlDbType.BigInt);
            TipoBeneficio.Value = pTipoBeneficio;
            parametros.Add(TipoBeneficio);

            List<Modelo.BeneficioCompra> mCarritoCompra = new List<Modelo.BeneficioCompra>();
            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "ItemsCarritoCompra", Conexiones.CN);
            foreach (DataRow dr in ds.Tables["ItemsCarritoCompra"].Rows)
            {
                Modelo.BeneficioMobile itemBeneficio = new Modelo.BeneficioMobile()
                {
                    Titulo = dr["Des_Beneficio"].ToString(),
                    TipoBeneficio = new Modelo.BeneficioMobile.TipoBeneficioMobile() { Codigo = int.Parse(dr["Cod_TipoBeneficio"].ToString()) },
                    CantidadDisponible = int.Parse(dr["CantDisponible"].ToString()),
                    Codigo = long.Parse(dr["CodBeneficio"].ToString()),
                    Descripcion = dr["Des_Contenido"].ToString(),
                    Empresa = new Modelo.BeneficioMobile.EmpresaMobile() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()) },
                    MediosDifusion = new Modelo.BeneficioMobile.MedioDifusionMobile() { 
                            Codigo=5,
                            Contenido = convertContenidoMobile(ObtenerContenidoBeneficio(long.Parse(dr["CodBeneficio"].ToString()), 5))
                    },
                    Categoria = (dr["Cod_Categoria"].ToString() != string.Empty) ? int.Parse(dr["Cod_Categoria"].ToString()) : 0,
                    FechaInicioUniversal = long.Parse(new TimeSpan((DateTime.Parse(dr["FechaInicio"].ToString()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                    FechaVencimientoUniversal = long.Parse(new TimeSpan((DateTime.Parse(dr["FechaVencimiento"].ToString()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                    FechaEventoUniversal = long.Parse(new TimeSpan((((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                    CompraDisponible = true
                };
                Modelo.BeneficioCompra itemBeneficioCompra = new Modelo.BeneficioCompra()
                {
                    beneficio = itemBeneficio,
                    InfoVenta = new List<Modelo.InformacionVenta>()
                };
                Modelo.InformacionVenta mVenta = new Modelo.InformacionVenta()
                {
                    Cantidad = int.Parse(dr["CantidadEntradas"].ToString()),
                    CodigoEntrada = int.Parse(dr["TipoEntrada"].ToString()),
                    CodBeneficio = itemBeneficio.Codigo,
                    Precio = long.Parse(dr["PrecioEntrada"].ToString()),
                    Comision = long.Parse(dr["ComisionEntrada"].ToString()),
                    DescripcionEntrada = dr["NombreEntrada"].ToString()
                };
                itemBeneficioCompra.InfoVenta.Add(mVenta);
                mCarritoCompra.Add(itemBeneficioCompra);
            }
            return mCarritoCompra;
        }




        /// <summary>
        /// @Autor: Gladysmar Marcano
        /// @Fecha Creacion: 06/12/2018
        /// @Descripción: Obtener Vaucher de la compra 
        /// </summary>
        /// <param name="pTokenKonectado"></param>
       
        /// <returns>Vaucher</returns>
        public string ObtenerVaucherInstaPago(string pTokenKonectado)
        {
            
            string consulta = "SELECT [Vourcher] "+ " FROM [Transaccion].[DetalleTransaccion] WHERE [NumeroOrden]=" +"'"+pTokenKonectado+"'";

            DataSet dsVaucher = ejecutarConsultaOFuncion(consulta, new List<SqlParameter>(), "Vaucher", Conexiones.CN);

            string VaucherCompra = dsVaucher.Tables["Vaucher"].Rows[0]["Vourcher"].ToString();

            return VaucherCompra;
        }
        /// <summary>
        /// @Autor: Gladysmar Marcano
        /// @Fecha Creacion: 06/12/2018
        /// @Descripción: Guardar Datos transaccion InstaPago
        /// </summary>
        /// <param name="pTransaccion"></param>

        /// <returns></returns>
        public long GuardarTransaccionInstaPago(long pCodKonectado,InstaPagoRS pTransaccion)
        {
            long codigo;

            int succes = (pTransaccion.success) ? 1 : 0;
            int deferred = (pTransaccion.deferred) ? 1 : 0;

            string vaucher = (pTransaccion.success) ? HttpUtility.HtmlDecode(pTransaccion.voucher).Replace("'", "\"") : string.Empty;


            try
            {
                string consulta = "INSERT INTO [Transaccion].[DetalleTransaccion] ([IndExitoso],[Mensaje],[Cod_Pago],[Codigo],[Referencia],[Vourcher],[NumeroOrden],[Secuencia],[Aprobacion],[Lote],[Cod_Respuesta],[Diferida],[Fecha],[Monto]) VALUES ("
            + succes + ",'"
            + pTransaccion.message + "','"
            + pTransaccion.id + "','" + pTransaccion.code + "','" + pTransaccion.reference + "','" + vaucher +
            "','" + pTransaccion.ordernumber + "','" + pTransaccion.sequence + "','" + pTransaccion.approval + "','" + pTransaccion.lote +
            "','" + pTransaccion.responsecode + "'," + deferred + ",'" + pTransaccion.datetime + "'," + pTransaccion.amount + ")";

              codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);
            }
            catch (Exception ex)
            {

                throw;
            }
        
            return codigo;

        }

        public Modelo.BeneficioMobile.ContenidoMobile convertContenidoMobile(Modelo.Contenido pContenido)
        {
            Modelo.BeneficioMobile.ContenidoMobile contenido = new Modelo.BeneficioMobile.ContenidoMobile()
            {
                Codigo = pContenido.Codigo,
                Descripcion = pContenido.Descripcion,
                URL = ImagenURL + pContenido.URL
            };
            return contenido;
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 08/04/2016
        /// @Descripción: Insertar Item en Carrito de Compras
        /// </summary>
        /// <param name="pVenta"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public long InsertarItemCarritoCompra(Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            CodKonectado.Value = pCodKonectado;
            parametros.Add(CodKonectado);

            SqlParameter CodBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            CodBeneficio.Value = pVenta.CodBeneficio;
            parametros.Add(CodBeneficio);

            SqlParameter CantidadEntradas = new SqlParameter("@CantidadEntradas", SqlDbType.Int);
            CantidadEntradas.Value = pVenta.Cantidad;
            parametros.Add(CantidadEntradas);

            SqlParameter TipoEntrada = new SqlParameter("@TipoEntrada", SqlDbType.BigInt);
            TipoEntrada.Value = pVenta.CodigoEntrada;
            parametros.Add(TipoEntrada);

            long CodItem = ejecutarSPScalar("[Resumen].[spInsItemCarritoCompraActivos]", Conexiones.CN, parametros);
            return CodItem;
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 08/04/2016
        /// @Descripción: Actualizar Item en Carrito de Compras
        /// </summary>
        /// <param name="pVenta"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public void ActualizarItemCarritoCompra(Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            CodKonectado.Value = pCodKonectado;
            parametros.Add(CodKonectado);

            SqlParameter CodBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            CodBeneficio.Value = pVenta.CodBeneficio;
            parametros.Add(CodBeneficio);

            SqlParameter CantidadEntradas = new SqlParameter("@CantidadEntradas", SqlDbType.Int);
            CantidadEntradas.Value = pVenta.Cantidad;
            parametros.Add(CantidadEntradas);

            SqlParameter TipoEntrada = new SqlParameter("@TipoEntrada", SqlDbType.BigInt);
            TipoEntrada.Value = pVenta.CodigoEntrada;
            parametros.Add(TipoEntrada);

            ejecutarSPScalar("[Resumen].[spActItemCarritoComprasActivos]", Conexiones.CN, parametros);
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 08/04/2016
        /// @Descripción: Eliminar Item en Carrito de Compras
        /// </summary>
        /// <param name="pVenta"></param>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public void EliminarItemCarritoCompra(Modelo.InformacionVenta pVenta, long pCodKonectado)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodKonectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            CodKonectado.Value = pCodKonectado;
            parametros.Add(CodKonectado);

            SqlParameter CodBeneficio = new SqlParameter("@Cod_Beneficio", SqlDbType.BigInt);
            CodBeneficio.Value = pVenta.CodBeneficio;
            parametros.Add(CodBeneficio);

            ejecutarSPScalar("[Resumen].[spEliItemCarritoComprasActivos]", Conexiones.CN, parametros);
        }
        public List<Modelo.BeneficioCompra> ObtenerComprasKonectado(long pCodKonectado, long pCodDetalleCompra, int pEstatusTickets)
        {
            List<Modelo.BeneficioCompra> mList = new List<Modelo.BeneficioCompra>();
            string consulta = "SELECT [Cod_Beneficio], [Titulo_Beneficio], [Descripcion_Beneficio], [Cod_TipoBeneficio], [Fecha_Inicio], [Fecha_Fin], [Fecha_Evento], [Descrip_Entrada], [Cod_TipoEntrada], [Cod_TicketBeneficio] FROM [Transaccion].[fnObtTicketsBeneficioCompradoKonectado](@CodigoKonectado, @CodDetalleCompra, @EstatusTickets)";
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodKonectado = new SqlParameter("@CodigoKonectado", SqlDbType.BigInt);
            CodKonectado.Value = pCodKonectado;
            parametros.Add(CodKonectado);

            SqlParameter CodDetalleCompra = new SqlParameter("@CodDetalleCompra", SqlDbType.BigInt);
            CodDetalleCompra.Value = pCodDetalleCompra;
            parametros.Add(CodDetalleCompra);

            SqlParameter StatusTicket = new SqlParameter("@EstatusTickets", SqlDbType.Int);
            StatusTicket.Value = pEstatusTickets;
            parametros.Add(StatusTicket);

            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "TicketsBeneficiosComprados", Conexiones.CN);
            foreach (DataRow dr in ds.Tables["TicketsBeneficiosComprados"].Rows)
            {
                Modelo.BeneficioCompra beneficioCompra = new Modelo.BeneficioCompra()
                {
                    beneficio = new Modelo.BeneficioMobile(){
                        Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                        Titulo = dr["Titulo_Beneficio"].ToString(),
                        Descripcion = dr["Descripcion_Beneficio"].ToString(),
                        FechaInicioUniversal = long.Parse(new TimeSpan((DateTime.Parse(dr["Fecha_Inicio"].ToString()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                        FechaVencimientoUniversal =long.Parse(new TimeSpan((DateTime.Parse(dr["Fecha_Fin"].ToString()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                        FechaEventoUniversal = long.Parse(new TimeSpan((((dr["Fecha_Evento"].ToString() != string.Empty) ? DateTime.Parse(dr["Fecha_Evento"].ToString()) : new DateTime()) - new DateTime(1970, 1, 1)).Ticks).TotalMilliseconds.ToString()),
                        TipoBeneficio = new Modelo.BeneficioMobile.TipoBeneficioMobile(){
                            Codigo = long.Parse(dr["Cod_TipoBeneficio"].ToString()),
                            Descripcion = String.Empty
                        },
                        MediosDifusion = new Modelo.BeneficioMobile.MedioDifusionMobile()
                        {
                            Codigo = 5,
                            Contenido = convertContenidoMobile(ObtenerContenidoBeneficio(long.Parse(dr["Cod_Beneficio"].ToString()), 5))
                        }
                    },
                    InfoVenta = new List<Modelo.InformacionVenta>(),
                };
                beneficioCompra.InfoVenta.Add(new Modelo.InformacionVenta()
                {
                    CodBeneficio = long.Parse(dr["Cod_Beneficio"].ToString()),
                    Cantidad = 0,
                    CodigoEntrada = long.Parse(dr["Cod_TipoEntrada"].ToString()),
                    Comision = 0,
                    DescripcionEntrada = dr["Descrip_Entrada"].ToString(),
                    Precio = 0,
                    ListaTickets = new List<string>()
                });
                beneficioCompra.InfoVenta.First().ListaTickets.Add(dr["Cod_TicketBeneficio"].ToString());

                if (mList.Exists(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo))
                {
                    if (mList.Exists(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo &&
                        x.InfoVenta.First().CodigoEntrada == beneficioCompra.InfoVenta.First().CodigoEntrada))
                        //.InfoVenta
                        //.Exists(y => y.CodigoEntrada == beneficioCompra.InfoVenta.First().CodigoEntrada))
                    {
                        mList.Find(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo &&
                        x.InfoVenta.First().CodigoEntrada == beneficioCompra.InfoVenta.First().CodigoEntrada).InfoVenta.First()
                        .ListaTickets.Add(dr["Cod_TicketBeneficio"].ToString());
                        //mList.Find(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo).InfoVenta.Find(y => y.CodigoEntrada == beneficioCompra.InfoVenta.First().CodigoEntrada)
                        //    .ListaTickets.Add(dr["Cod_TicketBeneficio"].ToString());
                    }
                    else if (mList.Exists(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo))
                    {
                        //mList.Find(x => x.beneficio.Codigo == beneficioCompra.beneficio.Codigo).InfoVenta.Add(beneficioCompra.InfoVenta.First());
                        mList.Add(beneficioCompra);
                    }
                }
                else
                {
                    mList.Add(beneficioCompra);
                }
            }

            return mList;
        }
        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 21/05/2016
        /// @Descripción: Obtener la lista de vouchers en la compra de un konectado
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pCodBeneficio"></param>
        /// <param name="pTipoEntrada"></param>
        /// <returns></returns>
        public List<string> ObtenerVouchersCompraKonectadoxBeneficio(long pCodKonectado, long pCodBeneficio, long pTipoEntrada)
        {
            List<string> vouchers = new List<string>();
            string consulta = "SELECT TOP 1 [voucher] FROM [Transaccion].[fnObtVouchersCompraxBeneficio] (@CodKonectado, @CodBeneficio, @CodTipoEntrada)";
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter codKonectado = new SqlParameter("@CodKonectado", SqlDbType.BigInt);
            codKonectado.Value = pCodKonectado;
            parametros.Add(codKonectado);

            SqlParameter codBeneficio = new SqlParameter("@CodBeneficio", SqlDbType.BigInt);
            codBeneficio.Value = pCodBeneficio;
            parametros.Add(codBeneficio);

            SqlParameter codTipoEntrada = new SqlParameter("@CodTipoEntrada", SqlDbType.BigInt);
            codTipoEntrada.Value = pTipoEntrada;
            parametros.Add(codTipoEntrada);

            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "voucherscompra", Conexiones.CN);
            foreach (DataRow dr in ds.Tables["voucherscompra"].Rows)
            {
                vouchers.Add(dr["voucher"].ToString());
            }
            return vouchers;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 28/01/2016
        /// @Descripción: Obtener la lista de perfiles de empresas
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.PerfilAliado> ObtenerPerfilAliado(long codigoAliado = 0)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter AliadosID = new SqlParameter("@AliadoID", SqlDbType.Int);
            AliadosID.Value = codigoAliado;
            parametros.Add(AliadosID);

            string consulta = "Select [Cod_Perfil], [Cod_Empresa], [Nombre], [Descripcion], [Direccion], [Correo] ,[URL] ,[CoordY] ,[CoordX] ,[DirFacebook] ,[DirInstagram] ,[DirTwitter] ,[DirWeb]"
                    + " FROM [Transaccion].[fnObtPerfilAliado](@AliadoID)";
            
            DataSet dsPerfiles = ejecutarConsultaOFuncion(consulta, parametros, "PerfilesAliados", Conexiones.CN);

            List<Modelo.PerfilAliado> PerfilesAliados = new List<Modelo.PerfilAliado>();
            Modelo.PerfilAliado perfil;
            foreach (DataRow dr in dsPerfiles.Tables["PerfilesAliados"].Rows)
            {
                decimal tmpLon = 0;
                decimal tmpLat = 0;
                decimal.TryParse(dr["CoordX"].ToString(), out tmpLon);
                decimal.TryParse(dr["CoordY"].ToString(), out tmpLat);
                perfil = new Modelo.PerfilAliado()
                {
                    Codigo = long.Parse(dr["Cod_Perfil"].ToString()),
                    CodigoEmpresa = long.Parse(dr["Cod_Empresa"].ToString()),
                    Nombre = dr["Nombre"].ToString(),
                    Descripcion = dr["Descripcion"].ToString(),
                    Direccion = dr["Direccion"].ToString(),
                    //Categoria = (dr["Categoria"].ToString() != string.Empty) ? long.Parse(dr["Categoria"].ToString()) : 0,
                    //Categoria = long.Parse(dr["Categoria"].ToString()),
                    InformacionContacto = new Modelo.ContactoAliado {
                        Correo = dr["Correo"].ToString(),
                        Facebook = dr["DirFacebook"].ToString(),
                        Instagram = dr["DirInstagram"].ToString(),
                        Twitter = dr["DirTwitter"].ToString(),
                        SitioWeb = dr["DirWeb"].ToString()
                    },
                    URL = (dr["URL"].ToString()),
                    //URL = (dr["URL"].ToString() != string.Empty) ? ObtenerImagen(long.Parse(dr["URL"].ToString())).URL : (ImagenURL + "/-1"),//dr["URL"].ToString())).URL,
                    Principal = new Modelo.Sucursal 
                    {
                        Ciudad = new Modelo.Ciudad(),
                        CodFormato = 0,
                        Codigo = 0,
                        Descripcion = string.Empty,
                        EsActiva = true,
                        EsPrincipal = false,
                        Longitud = tmpLon,
                        Latitud = tmpLat
                    }
                    
                };
                perfil.InformacionContacto.Telefonos = ObtenerTelefonosPerfilAliado(perfil.Codigo);
                PerfilesAliados.Add(perfil);
            }
            return PerfilesAliados;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 28/01/2016
        /// @Descripción: Obtener la lista de los Servicios (NOTA: NO RELLENA TODOS LOS CAMPOS DE LA CLASE PERFILALIADO)
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public List<Modelo.PerfilAliado> ObtenerServicios(long TipoID, long pTerritorio) 
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            //cambiar por obtenerserviciosxtipo
            SqlParameter IDTipo = new SqlParameter();
            IDTipo.ParameterName = "@Cod_TipoServicio";
            IDTipo.SqlDbType = SqlDbType.BigInt;
            IDTipo.Value = TipoID;
            parametros.Add(IDTipo);
            parametros.Add(new SqlParameter("@Territorio",pTerritorio));
            string consulta = "SELECT [Cod_Servicio], [Nombre], [Telefono], [Direccion], [Tipo], [CoordX], [CoordY], [Categoria],[Descripcion] FROM [Maestro].[fnObtServicios] (@Cod_TipoServicio) where  Cod_SubDivisionTerritorial in (SELECT [IdSubdivision] FROM [Maestro].[SubdivisionTerritorialxTerritorio] where (IdTerritorio = @Territorio or @Territorio = 0) and IndEstatus = 1) order by Nombre";
            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "Servicios", Conexiones.CN);
            List<Modelo.PerfilAliado> perfilesServicios = new List<Modelo.PerfilAliado>();
            Modelo.PerfilAliado perfil;
            foreach (DataRow dr in ds.Tables["Servicios"].Rows)
            {
                decimal tmpLon = 0;
                decimal tmpLat = 0;
                decimal.TryParse(dr["CoordX"].ToString(), out tmpLon);
                decimal.TryParse(dr["CoordY"].ToString(), out tmpLat);
                perfil = new Modelo.PerfilAliado()
                {
                    Codigo = (dr["Cod_Servicio"].ToString() != string.Empty) ? long.Parse(dr["Cod_Servicio"].ToString()) : 0,
                    Nombre = dr["Nombre"].ToString(),
                    Categoria = int.Parse(dr["Categoria"].ToString()),
                    Descripcion = dr["Descripcion"].ToString(),
                    Direccion = dr["Direccion"].ToString(),
                    InformacionContacto = new Modelo.ContactoAliado() 
                    { 
                        Correo = string.Empty,
                        Facebook = string.Empty,
                        Instagram = string.Empty,
                        SitioWeb = string.Empty,
                        Twitter = string.Empty,
                        Telefonos = new List<string>()
                    },
                    Principal = new Modelo.Sucursal(),

                    URL = string.Empty
                };
                perfil.Principal.Latitud = tmpLon;
                perfil.Principal.Longitud = tmpLat;
                perfil.InformacionContacto.Telefonos.Add(dr["Telefono"].ToString());
                perfil.Nombre = perfil.Nombre.ToUpper();
                perfilesServicios.Add(perfil);
            }


            return perfilesServicios;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 28/01/2016
        /// @Descripción: Insertar datos de un servicio
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public long InsertarServicio(Modelo.PerfilAliado pServicio)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            //@Cod_Empresa
            SqlParameter nombre = new SqlParameter("@Nombre", SqlDbType.VarChar);
            nombre.Value = pServicio.Nombre;
            parametros.Add(nombre);

            //@Descripcion
            SqlParameter telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            telefono.Value = pServicio.InformacionContacto.Telefonos.First();
            parametros.Add(telefono);

            //@Direccion
            SqlParameter direccion = new SqlParameter("@Direccion", SqlDbType.VarChar);
            direccion.Value = pServicio.Direccion;
            parametros.Add(direccion);

            //@Correo
            SqlParameter tipo = new SqlParameter("@Tipo", SqlDbType.VarChar);
            tipo.Value = pServicio.Categoria;
            parametros.Add(tipo);

            //@URL
            SqlParameter longitud = new SqlParameter("@CoordX", SqlDbType.Decimal);
            longitud.Value = pServicio.Principal.Longitud;
            parametros.Add(longitud);

            //@cod_sucursal
            SqlParameter latitud = new SqlParameter("@CoordY", SqlDbType.Decimal);
            latitud.Value = pServicio.Principal.Latitud;
            parametros.Add(latitud);

            //@descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            descripcion.Value = pServicio.Descripcion;
            parametros.Add(descripcion);

            //@IdSubdivisionTerritorial
            parametros.Add(new SqlParameter("@IdSubdivisionTerritorial", pServicio.IdSubdivision));

            pServicio.Codigo = ejecutarSPScalar("[Maestro].[spInsServicio]", Conexiones.CN, parametros);

            return pServicio.Codigo;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 28/01/2016
        /// @Descripción: Actualiza los datos de un servicio
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public long AcutalizarServicio(Modelo.PerfilAliado pServicio)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            //@Cod_Servicio
            SqlParameter codigo = new SqlParameter("@CodServicio", SqlDbType.VarChar);
            codigo.Value = pServicio.Codigo;
            parametros.Add(codigo);

            //@Cod_Empresa
            SqlParameter nombre = new SqlParameter("@Nombre", SqlDbType.VarChar);
            nombre.Value = pServicio.Nombre;
            parametros.Add(nombre);

            //@Descripcion
            SqlParameter telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            telefono.Value = pServicio.InformacionContacto.Telefonos.First();
            parametros.Add(telefono);

            //@Direccion
            SqlParameter direccion = new SqlParameter("@Direccion", SqlDbType.VarChar);
            direccion.Value = pServicio.Direccion;
            parametros.Add(direccion);

            //@Correo
            SqlParameter tipo = new SqlParameter("@Tipo", SqlDbType.VarChar);
            tipo.Value = pServicio.Categoria;
            parametros.Add(tipo);

            //@URL
            SqlParameter longitud = new SqlParameter("@CoordX", SqlDbType.Decimal);
            longitud.Value = pServicio.Principal.Longitud;
            parametros.Add(longitud);

            //@cod_sucursal
            SqlParameter latitud = new SqlParameter("@CoordY", SqlDbType.Decimal);
            latitud.Value = pServicio.Principal.Latitud;
            parametros.Add(latitud);

            //@descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            descripcion.Value = pServicio.Descripcion;
            parametros.Add(descripcion);

            //@subdivision
            SqlParameter subdivision = new SqlParameter("@IdSubdivisionTerritorial", SqlDbType.VarChar);
            subdivision.Value = pServicio.IdSubdivision;
            parametros.Add(subdivision);


            pServicio.Codigo = ejecutarSPScalar("[Maestro].[spActServicio]", Conexiones.CN, parametros);

            return pServicio.Codigo;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve un data set con el resultado de la consulta de un maestro
        /// </summary>
        /// <param name="pNombreCodigo"></param>
        /// <param name="pNombreDescripcion"></param>
        /// <param name="pNombreTabla"></param>
        /// <param name="pCondicion"></param>
        /// <returns></returns>
        public DataSet ObtenerMaestro(string pNombreCodigo, string pNombreDescripcion, string pNombreTabla, string pCondicion)
        { 

            string consulta = "SELECT " + pNombreCodigo + ", " + pNombreDescripcion + " FROM " + pNombreTabla; 
             
            if (pCondicion != null)
                consulta += " WHERE 0=0 " + pCondicion;

            //Ejecutar Consulta
            DataSet dsMaestro = ejecutarConsultaOFuncion(consulta,
                                                           new List<SqlParameter>(), pNombreTabla, Conexiones.CN);

            return dsMaestro;
        }

        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 04/11/2015
        /// @Descripción: Devuelve un data set con el resultado de la consulta de un maestro
        /// </summary>
        /// <param name="pNombreCodigo"></param>
        /// <param name="pNombreDescripcion"></param>
        /// <param name="pNombreTabla"></param>
        /// <param name="pCondicion"></param>
        /// <returns></returns>
        public DataSet ObtenerDataMaestro(string pNombreTabla)
        {

            //string consulta = "SELECT * FROM Information_Schema.Tables Where TABLE_NAME = '" + pNombreTabla + "'";

            //string consulta = "SELECT TOP 50000 * FROM  [Maestro]." + pNombreTabla;
            string consulta = "SELECT TOP 50000 * FROM [Maestro]." + pNombreTabla;

            //Ejecutar Consulta
            DataSet dsMaestro = ejecutarConsultaOFuncion(consulta,
                                                           new List<SqlParameter>(), pNombreTabla, Conexiones.CN);

            return dsMaestro;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Construye y devuelve una lista genérica de maestros
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="pCodEstatus"></param>
        /// <param name="pDesEstatus"></param>
        /// <returns></returns>
        //public List<T> ObtenerMaestro<T>(long pCodEstatus, string pDesEstatus) where T : class, new()
        //{
        //    Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
        //    List<T> lista = md.GetFullMasterTable<T>(1, string.Empty);
        //    return lista;
        //}


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de estatus
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Estatus> ObtenerEstatus(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Estatus> lista = md.GetFullMasterTable<Modelo.Estatus>(pCodigo, pDescripcion);
            return lista;
        }


        /// <summary>
        /// Devuelve una lista de tipos de beneficios
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.TipoBeneficio> ObtenerTipoBeneficio(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.TipoBeneficio> lista = md.GetFullMasterTable<Modelo.TipoBeneficio>(pCodigo, pDescripcion);
            return lista.Where(x=>x.Codigo == 2 || x.Codigo == 4 || x.Codigo == 5 || x.Codigo == 3 || x.Codigo == 9).OrderBy(x=>x.Descripcion).ToList();
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de acciones
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Acciones> ObtenerAccion(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Acciones> lista = md.GetFullMasterTable<Modelo.Acciones>(pCodigo, pDescripcion);
            return lista;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de roles
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Rol> ObtenerRol(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Rol> lista = md.GetFullMasterTable<Modelo.Rol>(pCodigo, pDescripcion);
            return lista;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de bancos
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Banco> ObtenerBanco(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Banco> lista = md.GetFullMasterTable<Modelo.Banco>(pCodigo, pDescripcion);
            return lista;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de Marcas
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Marca> ObtenerMarca(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            //List<Modelo.Marca> lista = md.GetFullMasterTable<Modelo.Marca>(Codigo, Descripcion);
            List<Modelo.Marca> lista =
                          (from m in md.GetFullMasterTable<Modelo.Marca>(pCodigo, pDescripcion).AsEnumerable()
                           orderby m.Descripcion ascending
                           select m).ToList();
            
            return lista;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de Ciudades
        /// </summary>
        /// <param name="pCod_Ciudad"></param>
        /// <param name="pCod_Estado"></param>
        /// <param name="pDes_Ciudad"></param>
        /// <returns></returns>
        public List<Modelo.Ciudad> ObtenerCiudad(long pCod_Ciudad, long pCod_Estado, string pDes_Ciudad)
        {
            string consulta = " SELECT [Cod_Ciudad] "
                           + " ,[Cod_Estado]"
                           + " ,[Des_Ciudad]"
                           + " FROM [Maestro].[Ciudades] WHERE 0=0";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (pCod_Ciudad != 0)
            {
                consulta += " AND Cod_Ciudad = @Cod_Ciudad";
                SqlParameter cod_Ciudad = new SqlParameter();
                cod_Ciudad.ParameterName = "@Cod_Ciudad";
                cod_Ciudad.Value = pCod_Ciudad;
                parametros.Add(cod_Ciudad);
            }

            if (pCod_Estado != 0)
            {
                consulta += " AND  Cod_Estado= @Cod_Estado";
                SqlParameter cod_Estado = new SqlParameter();
                cod_Estado.ParameterName = "@Cod_Estado";
                cod_Estado.Value = pCod_Estado;
                parametros.Add(cod_Estado);
            }

            if (pDes_Ciudad != string.Empty)
            {
                consulta += " AND  Des_Ciudad= @Des_Ciudad";
                SqlParameter des_Ciudad = new SqlParameter();
                des_Ciudad.ParameterName = "@Des_Ciudad";
                des_Ciudad.Value = pDes_Ciudad;
                parametros.Add(des_Ciudad);
            }

            //EJECUTAR CONSULTA
            DataSet dsCiudad = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Ciudad", Conexiones.CN);

            List<Modelo.Ciudad> listaCiudades = new List<Modelo.Ciudad>();

            foreach (DataRow dr in dsCiudad.Tables["Ciudad"].Rows)
            {
                Konecta.Modelo.Ciudad ciudad = new Modelo.Ciudad();
                ciudad.Codigo = int.Parse(dr["Cod_Ciudad"].ToString());
                ciudad.Descripcion = dr["Des_Ciudad"].ToString();
                listaCiudades.Add(ciudad);
            }
            return listaCiudades;
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 09/03/2017
        /// @Descripción: Obtiene las divisiones territoriales y las filtradas por país
        /// </summary>
        /// <param name="pCodigoPais"></param>
        /// <returns></returns>
        public List<DivisionTerritorial> ObtenerDivisionesTerritoriales(long pCodigoPais)
        {
            List<DivisionTerritorial> Lista = new List<DivisionTerritorial>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand("Maestro.spSelDivisionTerritorial", conexion);
            command.CommandType = CommandType.StoredProcedure;
            if(pCodigoPais > 0)
            command.Parameters.Add(new SqlParameter { ParameterName = "@Cod_Pais", Value = pCodigoPais });
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var DivisionTerritorial = new DivisionTerritorial();
                        DivisionTerritorial.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        DivisionTerritorial.Descripcion = readerResult.IsDBNull(1) == true ? "" : readerResult.GetString(1);
                        DivisionTerritorial.IdPais = readerResult.IsDBNull(2) == true ? 0 : readerResult.GetInt32(2);

                        Lista.Add(DivisionTerritorial);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo las Divisiones Territoriales", ex);
            }
            finally
            {
                conexion.Close();

            }
            return Lista;
        }

        public List<DivisionTerritorial> ObtDivTerritorialesConSubdiv(long pCodigoPais)
        {
            List<DivisionTerritorial> Lista = new List<DivisionTerritorial>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand(@" SELECT distinct DT.[IdDivisionTerritorial]
                                                  ,[Des_DivisionTerritorial]
                                                  ,[Cod_Pais]
                                              FROM[Maestro].[DivisionTerritorial] DT
                                             inner join Maestro.SubDivisionTerritorial SDT on SDT.IdDivisionterritorial = DT.IdDivisionTerritorial 
                                             inner join maestro.subdivisionxCiudadKonecta SBXCK on SBXCK.IdSubDivision = SDT.IdSubDivision where @Cod_Pais = Cod_Pais or @Cod_Pais = 0", conexion);
            command.CommandType = CommandType.Text;
            if (pCodigoPais > 0)
                command.Parameters.Add(new SqlParameter { ParameterName = "@Cod_Pais", Value = pCodigoPais });
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var DivisionTerritorial = new DivisionTerritorial();
                        DivisionTerritorial.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        DivisionTerritorial.Descripcion = readerResult.IsDBNull(1) == true ? "" : readerResult.GetString(1);
                        DivisionTerritorial.IdPais = readerResult.IsDBNull(2) == true ? 0 : readerResult.GetInt32(2);

                        Lista.Add(DivisionTerritorial);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo las Divisiones Territoriales", ex);
            }
            finally
            {
                conexion.Close();

            }
            return Lista;
        }

        public List<Rol> ObtenerRoles(long pUsuario)
        {
            List<Rol> Lista = new List<Rol>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand(@"SELECT [Cod_Rol], Cod_empresa
                                              FROM[Maestro].[OperadoresEmpresaRol] where @usuario = 0 or Cod_Operador = @usuario", conexion);
            command.CommandType = CommandType.Text;
            command.Parameters.Add(new SqlParameter("@usuario", pUsuario));
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var rol = new Rol();
                        rol.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        rol.Compania = new Empresa() { Codigo = readerResult.IsDBNull(1) == true ? 0 : readerResult.GetInt32(1)
                    };

                        Lista.Add(rol);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo roles del usuario", ex);
            }
            finally
            {
                conexion.Close();

            }
            return Lista;
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 09/03/2017
        /// @Descripción: Obtiene las subddivisiones territoriales ypuede ser filtrado por Codigo de SubDivisión y Codigo de División
        /// </summary>
        /// <param name="pCodigoSubDivision"></param>
        /// <param name="pCodigoDivision"></param>
        /// <returns></returns>
        public List<SubDivisionTerritorial> ObtenerSubDivisionesTerritoriales(long pCodigoSubDivision, long pCodigoDivision)
        {
            List<SubDivisionTerritorial> Lista = new List<SubDivisionTerritorial>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand(@"SELECT SubD.[IdSubDivision],[Des_SubDivisionTerritorial]
                            ,SubD.IdDivisionterritorial,D.Des_DivisionTerritorial
	                        ,P.Cod_Pais,P.Des_Pais, isnull(SDC.[IdSubdivisionXCiudadKonecta],0),SDC.IdActivo, SubD.CoordY, SubD.CoordX
                         FROM [Maestro].[SubDivisionTerritorial] SubD
                         inner join Maestro.DivisionTerritorial D on D.IdDivisionTerritorial = SubD.IdDivisionTerritorial
                         inner join Maestro.Paises P on P.Cod_Pais = D.Cod_Pais 
		                 left join Maestro.SubdivisionxCiudadKonecta SDC on SDC.IdSubDivision = SubD.IdSubDivision where (@CodSubDivision = 0 or SubD.IdSubDivision = @CodSubDivision) and (@CodDivision = 0 or D.IdDivisionTerritorial = @CodDivision)", conexion);

            command.CommandType = CommandType.Text;
            command.Parameters.Add(new SqlParameter { ParameterName = "@CodSubDivision", Value = pCodigoSubDivision });
            command.Parameters.Add(new SqlParameter { ParameterName = "@CodDivision", Value = pCodigoDivision });
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var SubDivisionTerritorial = new SubDivisionTerritorial();
                        SubDivisionTerritorial.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        SubDivisionTerritorial.Descripcion = readerResult.IsDBNull(1) == true ? "" : readerResult.GetString(1);
                        SubDivisionTerritorial.Pais = new Pais() { Codigo = readerResult.IsDBNull(4) == true ? 0 : readerResult.GetInt32(4), Descripcion = readerResult.IsDBNull(5) ? "":readerResult.GetString(5)};
                        SubDivisionTerritorial.Division = new DivisionTerritorial() { Codigo = readerResult.IsDBNull(2) ? 0 : readerResult.GetInt32(2), Descripcion = readerResult.IsDBNull(3) ? "":readerResult.GetString(3) };
                        SubDivisionTerritorial.CodKonectada = readerResult.IsDBNull(6) ? 0 : readerResult.GetInt32(6);
                        SubDivisionTerritorial.Konectada = readerResult.IsDBNull(7) ? false : Convert.ToBoolean(readerResult.GetInt32(7));
                        SubDivisionTerritorial.Latitud = readerResult.IsDBNull(8) ? 0 : readerResult.GetDecimal(8);
                        SubDivisionTerritorial.Longitud = readerResult.IsDBNull(9) ? 0 : readerResult.GetDecimal(9);
                        Lista.Add(SubDivisionTerritorial);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo las SubDivisiones", ex);
            }
            finally
            {
                conexion.Close();

            }
            return Lista;
        }

        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 09/03/2017
        /// @Descripción: Obtiene las subddivisiones territoriales ypuede ser filtrado por Codigo de SubDivisión y Codigo de División
        /// </summary>
        /// <param name="pCodigoSubDivision"></param>
        /// <param name="pCodigoDivision"></param>
        /// <returns></returns>
        public List<SubDivisionTerritorial> ObtenerSubDivisionesTxTerritorio(int pId, int pTerritorio)
        {
            List<SubDivisionTerritorial> Lista = new List<SubDivisionTerritorial>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand("[Maestro].[spSelSubdivisionTerritorialxTerritorio]", conexion);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivisonxTerritorial", Value = pId });
            command.Parameters.Add(new SqlParameter { ParameterName = "idTerritorio", Value = pTerritorio });
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var SubDivisionTerritorial = new SubDivisionTerritorial();
                        SubDivisionTerritorial.Id_xTerritorio = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        SubDivisionTerritorial.Id_Territorio = readerResult.IsDBNull(1) == true ? 0 : readerResult.GetInt32(1);
                        SubDivisionTerritorial.Descripcion = readerResult.IsDBNull(4) ? "" : readerResult.GetString(4);
                        SubDivisionTerritorial.Konectada = readerResult.IsDBNull(2) ? false : readerResult.GetBoolean(2);
                        SubDivisionTerritorial.Codigo = readerResult.IsDBNull(5) ? 0 : readerResult.GetInt32(5);

                        Lista.Add(SubDivisionTerritorial);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Obteniendo las SubDivisiones", ex);
            }
            finally
            {
                conexion.Close();

            }
            return Lista;
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 09/03/2017
        /// @Descripción: Obtiene las subddivisiones territoriales que estan asociadas a konecta y puede ser filtrado por empresay por su codigo de subdivision
        /// </summary>
        /// <param name="pEmpresa"></param>
        /// <returns></returns>
        public List<SubDivisionTerritorial> ObtnenerSubdivicionesKonectadasxEmpresa(long pEmpresa, long pIdDiv)
        {
            List<SubDivisionTerritorial> Lista = new List<SubDivisionTerritorial>();
            SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
            SqlCommand command = new SqlCommand(@"SELECT DISTINCT SBD.[IdSubDivision]
                                                  ,[Des_SubDivisionTerritorial]
                                                  ,SBD.[IdDivisionterritorial]
                                                  ,[CoordY]
                                                  ,[CoordX]
	                                              ,P.Cod_Pais
	                                              ,P.Des_Pais
                                              FROM [Maestro].[SubDivisionTerritorial] SBD
                                              Inner join Maestro.SubdivisionxCiudadKonecta CK on CK.IdSubDivision = SBD.IdSubDivision
                                              left Join Maestro.SubdivisionTerritorialxEmpresa SBE on SBE.IdSubdivisionTerritorial = SBD.IdSubDivision
                                              left join Maestro.Empresas E on E.Cod_Empresa = SBE.Cod_Empresa
                                              left join Maestro.DivisionTerritorial D on D.IdDivisionTerritorial = SBD.IdDivisionterritorial
                                              left join Maestro.Paises P on P.Cod_Pais = D.Cod_Pais where (@CodEmpresa = 0 or E.Cod_Empresa = @CodEmpresa) and (@IdDivisionterritorial = 0 or SBD.IdDivisionterritorial = @IdDivisionterritorial) ", conexion);

            command.CommandType = CommandType.Text;
            command.Parameters.Add(new SqlParameter { ParameterName = "@CodEmpresa", Value = pEmpresa }); 
            command.Parameters.Add(new SqlParameter { ParameterName = "@IdDivisionterritorial", Value = pIdDiv });
            try
            {
                SqlDataReader readerResult = command.ExecuteReader();

                if (readerResult.HasRows)
                {
                    while (readerResult.Read())
                    {
                        var SubDivisionTerritorial = new SubDivisionTerritorial();
                        SubDivisionTerritorial.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                        SubDivisionTerritorial.Descripcion = readerResult.IsDBNull(1) == true ? "" : readerResult.GetString(1);
                        SubDivisionTerritorial.Pais = new Pais() { Codigo = readerResult.IsDBNull(5) == true ? 0 : readerResult.GetInt32(5), Descripcion = readerResult.IsDBNull(6) ? "" : readerResult.GetString(6) };
                        SubDivisionTerritorial.Division = new DivisionTerritorial() { Codigo = readerResult.IsDBNull(2) ? 0 : readerResult.GetInt32(2) };
                        Lista.Add(SubDivisionTerritorial);
                    }
            }
            return Lista;
        }
            catch (Exception e)
            {

                throw new Exception("Error al en ObtnenerSubdivicionesKonectadasxEmpresa()",e);
            }
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 10/03/2017
        /// @Descripción: inserta la subdivisión y en el caso de que se elija que sea una división con Konecta Inserta en la tabla correspondiente.
        /// </summary>
        /// <param name="pSubDivision"></param>
        /// <returns></returns>
        public long InsertarSubDivision(SubDivisionTerritorial pSubDivision)
        {
            try
            {
                long Codigo = 0;
                SqlConnection cn = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand[] command = new SqlCommand[2];
                
                command[0] = new SqlCommand("[Maestro].[spInsSubDivisionTerritorial]", cn);
                command[0].CommandType = CommandType.StoredProcedure;
                command[1] = new SqlCommand("Maestro.spInsSubdivisionxCiudadKonecta", cn);
                command[1].CommandType = CommandType.StoredProcedure;

                command[0].Parameters.Add(new SqlParameter { ParameterName = "@Des_SubDivisionTerritorial", Value = pSubDivision.Descripcion });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@IdDivisionterritorial", Value = pSubDivision.Division.Codigo });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@CoordY", Value = pSubDivision.Latitud });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@CoordX", Value = pSubDivision.Longitud });

                var resultCodigo = command[0].ExecuteScalar();
                Codigo = Convert.ToInt64(resultCodigo);

                if(Codigo > 0 && pSubDivision.Konectada)
                {
                    command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdActivo", Value = 1 });
                    command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = Codigo });
                    command[1].ExecuteScalar();
                }
                pSubDivision.Codigo = Codigo;
                return Codigo;
            }
            catch (Exception e)
            {

                throw new Exception("Error en InsertarSubDivision()",e);
            }
        }

        public long GuardarSubDivisionXKonecta(SubDivisionTerritorial pSubDivision)
        {
            long codigo = pSubDivision.CodKonectada;
            try
            {
                SqlConnection cn = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand[] command = new SqlCommand[2];

                command[0] = new SqlCommand("[Maestro].[spInsSubdivisionxCiudadKonecta]", cn);
                command[0].CommandType = CommandType.StoredProcedure;
                command[1] = new SqlCommand("[Maestro].[spActSubdivisionxCiudadKonecta]", cn);
                command[1].CommandType = CommandType.StoredProcedure;

                if (pSubDivision.CodKonectada > 0)
                {
                    command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubdivisionXCiudadKonecta", Value = pSubDivision.CodKonectada });
                    command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdActivo", Value = pSubDivision.Konectada ? 1 : 0 });
                    command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = pSubDivision.Codigo });

                    command[1].ExecuteNonQuery();
                }
                else
                {
                    if (pSubDivision.CodKonectada == 0 && pSubDivision.Konectada)
                    {
                        command[0].Parameters.Add(new SqlParameter { ParameterName = "@IdActivo", Value = pSubDivision.Konectada ? 1 : 0 });
                        command[0].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = pSubDivision.Codigo });

                        var resultCodigo = command[0].ExecuteScalar();
                        //codigo = Convert.ToInt64(resultCodigo);
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("Error en InsertarSubDivision()", e);
            }
            return codigo;
        }

        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha: 10/03/2017
        /// @Descripción: actualizar la subdivisión y en el caso de que se elija que sea una división con Konecta Inserta en la tabla correspondiente.
        /// </summary>
        /// <param name="pSubDivision"></param>
        public void ActualizarSubDivision(SubDivisionTerritorial pSubDivision)
        {
            try
            {
                SqlConnection cn = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand[] command = new SqlCommand[3];

                command[0] = new SqlCommand("[Maestro].[spActSubDivisionTerritorial]", cn);
                command[0].CommandType = CommandType.StoredProcedure;
                command[1] = new SqlCommand("[Maestro].[spInsSubdivisionxCiudadKonecta]", cn);
                command[1].CommandType = CommandType.StoredProcedure;
                command[2] = new SqlCommand("[Maestro].[spActSubdivisionxCiudadKonecta]", cn);
                command[2].CommandType = CommandType.StoredProcedure;

                command[0].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = pSubDivision.Codigo });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@Des_SubDivisionTerritorial", Value = pSubDivision.Descripcion });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@IdDivisionterritorial", Value = pSubDivision.Division.Codigo });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@CoordY", Value = pSubDivision.Latitud });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@CoordX", Value = pSubDivision.Longitud });

                command[0].ExecuteNonQuery();

                if(pSubDivision.CodKonectada > 0)
                {
                    command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdSubdivisionXCiudadKonecta", Value = pSubDivision.CodKonectada });
                    command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdActivo", Value = pSubDivision.Konectada ? 1:0 });
                    command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = pSubDivision.Codigo });

                    command[2].ExecuteNonQuery();
                }
                else
                {
                    if (pSubDivision.CodKonectada == 0 && pSubDivision.Konectada){
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdActivo", Value = pSubDivision.Konectada ? 1 : 0 });
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivision", Value = pSubDivision.Codigo });

                        command[1].ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("Error en ActualizarSubDivision()", e);
            }
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de paises
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Pais> ObtenerPais(long pCodigo, string pDescripcion)
        {
            string consulta = @"SELECT [Cod_Pais]
                              ,[Des_Pais]
                              , P.[IdPlantillaTerritorial] 
	                          ,PT.Des_PlantillaDivision
                               FROM [Maestro].[Paises] P
                               Inner join Maestro.PlantillaTerritorial PT on P.IdPlantillaTerritorial = PT.IdPlantillaTerritorial WHERE 0=0";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (pCodigo != 0)
            {
                consulta += " AND Cod_Pais = @Cod_Pais";
                SqlParameter cod_Pais = new SqlParameter();
                cod_Pais.ParameterName = "@Cod_Pais";
                cod_Pais.Value = pCodigo;
                parametros.Add(cod_Pais);
            }

            if ((pDescripcion != string.Empty) && (pDescripcion!=null))
            {
                consulta += " AND  Des_Pais= @Des_Pais";
                SqlParameter des_Pais = new SqlParameter();
                des_Pais.ParameterName = "@Des_Pais";
                des_Pais.Value = pDescripcion;
                parametros.Add(des_Pais);
            }

            //EJECUTAR CONSULTA
            DataSet dsPais = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Pais", Conexiones.CN);

            List<Modelo.Pais> listaPaises = new List<Modelo.Pais>();

            foreach (DataRow dr in dsPais.Tables["Pais"].Rows)
            {
                Konecta.Modelo.Pais pais = new Modelo.Pais();
                pais.Codigo = int.Parse(dr["Cod_Pais"].ToString());
                pais.Descripcion = dr["Des_Pais"].ToString();
                pais.CodigoPlantilla = int.Parse(dr["IdPlantillaTerritorial"].ToString());
                pais.Des_PlantillaDivision = dr["Des_PlantillaDivision"].ToString().Split(',').ToList<string>(); 
                listaPaises.Add(pais);
            }
            return listaPaises;
        }
        /// <summary>
        /// @Autor: Joseph Hernández
        /// @Fecha Creacion: 05/05/2017
        /// @Descripción: Devuelve una lista de paises que almenos tengan una división y a que su vez al menos tenga una subdivisión
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Pais> ObtenerPaises(long pCodigo, string pDescripcion)
        {
            string consulta = @"SELECT distinct P.[Cod_Pais]
                              ,[Des_Pais]
                              , P.[IdPlantillaTerritorial] 
	                          ,PT.Des_PlantillaDivision
                               FROM [Maestro].[Paises] P
                               Inner join Maestro.PlantillaTerritorial PT on P.IdPlantillaTerritorial = PT.IdPlantillaTerritorial 
							   inner join Maestro.DivisionTerritorial DT on P.Cod_Pais = DT.Cod_Pais
							   inner join Maestro.SubDivisionTerritorial SDT on SDT.IdDivisionterritorial = DT.IdDivisionTerritorial
							   WHERE 0=0";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (pCodigo != 0)
            {
                consulta += " AND P.Cod_Pais = @Cod_Pais";
                SqlParameter cod_Pais = new SqlParameter();
                cod_Pais.ParameterName = "@Cod_Pais";
                cod_Pais.Value = pCodigo;
                parametros.Add(cod_Pais);
            }

            if ((pDescripcion != string.Empty) && (pDescripcion != null))
            {
                consulta += " AND  Des_Pais= @Des_Pais";
                SqlParameter des_Pais = new SqlParameter();
                des_Pais.ParameterName = "@Des_Pais";
                des_Pais.Value = pDescripcion;
                parametros.Add(des_Pais);
            }

            //EJECUTAR CONSULTA
            DataSet dsPais = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Pais", Conexiones.CN);

            List<Modelo.Pais> listaPaises = new List<Modelo.Pais>();

            foreach (DataRow dr in dsPais.Tables["Pais"].Rows)
            {
                Konecta.Modelo.Pais pais = new Modelo.Pais();
                pais.Codigo = int.Parse(dr["Cod_Pais"].ToString());
                pais.Descripcion = dr["Des_Pais"].ToString();
                pais.CodigoPlantilla = int.Parse(dr["IdPlantillaTerritorial"].ToString());
                pais.Des_PlantillaDivision = dr["Des_PlantillaDivision"].ToString().Split(',').ToList<string>();
                listaPaises.Add(pais);
            }
            return listaPaises;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de profesiones
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Profesion> ObtenerProfesion(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Profesion> lista = md.GetFullMasterTable<Modelo.Profesion>(pCodigo, pDescripcion);
            return lista;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de tipos de eventos
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.TipoEvento> ObtenerTipoEvento(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.TipoEvento> lista = md.GetFullMasterTable<Modelo.TipoEvento>(pCodigo, pDescripcion);
            return lista;
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de medios de difusión
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.MedioDifusion> ObtenerListaMediosDifusion(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.MedioDifusion> lista = md.GetFullMasterTable<Modelo.MedioDifusion>(pCodigo, pDescripcion);
            return lista;
        }
         

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de medios de difusión por beneficio
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.MedioDifusion> ObtenerMediosDifusionxBeneficio(long pCodBeneficio)
        {
            string consulta = " SELECT MD.[Cod_Beneficio]"
                            + " , MD.[Cod_MedioDifusion]"
                            + " , M.[Des_MedioDifusion]"
                            + " , MD.[Cod_Contenido]"
                            + " , C.[Des_Contenido]"
                            + " , C.[URL]"
                            + " FROM [Transaccion].[MedioDifusionBeneficio] MD"
                            + " INNER JOIN [Maestro].[MediosDifusion] M ON M.Cod_MedioDifusion=MD.Cod_MedioDifusion"
                            + " INNER JOIN [Transaccion].[Contenidos] C on MD.Cod_Contenido=C.Cod_Contenido WHERE 0=0";
            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodBeneficio != 0)
            {
                consulta += " AND Cod_Beneficio = @Cod_Beneficio";
                SqlParameter cod_Beneficio = new SqlParameter();
                cod_Beneficio.ParameterName = "@Cod_Beneficio";
                cod_Beneficio.Value = pCodBeneficio;
                parametros.Add(cod_Beneficio);
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "MediosDifusion", Conexiones.CN);


            //LLENAR INFORMACIÓN DE LOS MEDIOS DE DIFUSIÓN
            List<Konecta.Modelo.MedioDifusion> listaMedios = new List<Modelo.MedioDifusion>();

            foreach (DataRow dr in dsDiccionario.Tables["MediosDifusion"].Rows)
            {
                Konecta.Modelo.MedioDifusion medio = new Modelo.MedioDifusion();
                medio.Codigo = long.Parse(dr["Cod_MedioDifusion"].ToString());
                medio.Descripcion = dr["Des_MedioDifusion"].ToString();
                medio.Contenido = new Modelo.Contenido();
                medio.Contenido.Codigo = long.Parse(dr["Cod_Contenido"].ToString());
                medio.Contenido.Descripcion = dr["Des_Contenido"].ToString();

               

                long tmp = 0;
                long.TryParse(dr["URL"].ToString(), out tmp);

                medio.Contenido.imagen = ObtenerImagen(tmp);

                listaMedios.Add(medio);
            }

            return listaMedios;
        }

      
        //public Modelo.MedioDifusion ObtenerMediosDifusionxBeneficioFirstOrDefault(long pCodBeneficio)
        //{
        //    string consulta = " SELECT MD.[Cod_Beneficio]"
        //                    + " , MD.[Cod_MedioDifusion]"
        //                    + " , M.[Des_MedioDifusion]"
        //                    + " , MD.[Cod_Contenido]"
        //                    + " , C.[Des_Contenido]"
        //                    + " , C.[URL]"
        //                    + " FROM [Transaccion].[MedioDifusionBeneficio] MD"
        //                    + " INNER JOIN [Maestro].[MediosDifusion] M ON M.Cod_MedioDifusion=MD.Cod_MedioDifusion"
        //                    + " INNER JOIN [Transaccion].[Contenidos] C on MD.Cod_Contenido=C.Cod_Contenido WHERE 0=0";
        //    //LISTA DE PARÁMETROS
        //    List<SqlParameter> parametros = new List<SqlParameter>();


        //    if (pCodBeneficio != 0)
        //    {
        //        consulta += " AND Cod_Beneficio = @Cod_Beneficio";
        //        SqlParameter cod_Beneficio = new SqlParameter();
        //        cod_Beneficio.ParameterName = "@Cod_Beneficio";
        //        cod_Beneficio.Value = pCodBeneficio;
        //        parametros.Add(cod_Beneficio);
        //    }


        //    //EJECUTAR CONSULTA
        //    DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
        //                                                   parametros, "MediosDifusion", Conexiones.CN);


        //    //LLENAR INFORMACIÓN DE LOS MEDIOS DE DIFUSIÓN
        //    List<Konecta.Modelo.MedioDifusion> listaMedios = new List<Modelo.MedioDifusion>();

        //    foreach (DataRow dr in dsDiccionario.Tables["MediosDifusion"].Rows)
        //    {
        //        Konecta.Modelo.MedioDifusion medio = new Modelo.MedioDifusion();
        //        medio.Codigo = long.Parse(dr["Cod_MedioDifusion"].ToString());
        //        medio.Descripcion = dr["Des_MedioDifusion"].ToString();
        //        medio.Contenido = new Modelo.Contenido();
        //        medio.Contenido.Codigo = long.Parse(dr["Cod_Contenido"].ToString());
        //        medio.Contenido.Descripcion = dr["Des_Contenido"].ToString();



        //        long tmp = 0;
        //        long.TryParse(dr["URL"].ToString(), out tmp);

        //        medio.Contenido.imagen = ObtenerImagen(tmp);

        //        listaMedios.Add(medio);
        //    }

        //    return listaMedios.FirstOrDefault();
        //}


      







        /// <sumary>
        /// @Autor: Ervin La Rosa
        /// @Fecha de Creacion
        /// @Descripción: Devuelve una lista de categoria de beneficios
        /// </sumary>
        public List<Modelo.CategoriaBeneficio> ObtenerCategoriasBeneficio()
        {
            string consulta = "SELECT [Cod_Categoria], [Nombre_Categoria] FROM [Maestro].[fnObtCategoriasBeneficio]()";
            List<SqlParameter> parametros = new List<SqlParameter>();
            DataSet categorias = ejecutarConsultaOFuncion(consulta, parametros, "categoriasBeneficio", Conexiones.CN);
            List<Modelo.CategoriaBeneficio> listCategorias = new List<Modelo.CategoriaBeneficio>();
            foreach (DataRow categoria in categorias.Tables["categoriasBeneficio"].Rows)
            {
                listCategorias.Add(new Modelo.CategoriaBeneficio()
                {
                    Codigo = long.Parse(categoria["Cod_Categoria"].ToString()),
                    Descripcion = categoria["Nombre_Categoria"].ToString()
                });
            }
            return listCategorias;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de los medios de difusión para Virtual Print
        /// </summary>
        /// <param name="pCodBeneficio"></param>
        /// <returns></returns>
        public List<Modelo.MedioDifusion> ObtenerMediosDifusionxBeneficioVP(long pCodBeneficio)
        {
            string consulta = " SELECT MD.[Cod_Beneficio]"
                            + " , MD.[Cod_MedioDifusion]"
                            + " , M.[Des_MedioDifusion]"
                            + " , MD.[Cod_Contenido]"
                            + " , C.[Des_Contenido]"
                            + " , C.[URL]"
                            + " FROM [Transaccion].[MedioDifusionBeneficio] MD"
                            + " INNER JOIN [Maestro].[MediosDifusion] M ON M.Cod_MedioDifusion=MD.Cod_MedioDifusion"
                            + " INNER JOIN [Transaccion].[Contenidos] C on MD.Cod_Contenido=C.Cod_Contenido WHERE 0=0";
            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (pCodBeneficio != 0)
            {
                consulta += " AND Cod_Beneficio = @Cod_Beneficio";
                SqlParameter cod_Beneficio = new SqlParameter();
                cod_Beneficio.ParameterName = "@Cod_Beneficio";
                cod_Beneficio.Value = pCodBeneficio;
                parametros.Add(cod_Beneficio);
            }


            //EJECUTAR CONSULTA
            DataSet dsDiccionario = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "MediosDifusion", Conexiones.CN);


            //LLENAR INFORMACIÓN DE LOS MEDIOS DE DIFUSIÓN
            List<Konecta.Modelo.MedioDifusion> listaMedios = new List<Modelo.MedioDifusion>();

            foreach (DataRow dr in dsDiccionario.Tables["MediosDifusion"].Rows)
            {
                Konecta.Modelo.MedioDifusion medio = new Modelo.MedioDifusion();
                medio.Codigo = long.Parse(dr["Cod_MedioDifusion"].ToString());
                medio.Descripcion = dr["Des_MedioDifusion"].ToString();
                medio.Contenido = new Modelo.Contenido();
                medio.Contenido.Codigo = long.Parse(dr["Cod_Contenido"].ToString());
                medio.Contenido.Descripcion = dr["Des_Contenido"].ToString();

                //Cambio Osmary por actualización del modelo 

                medio.Contenido.URL = dr["URL"].ToString();


                //if (medio.Contenido.URL != string.Empty && medio.Contenido.URL != null)
                //{
                //    //medio.Contenido.imagen = ObtenerImagen(long.Parse(medio.Contenido.URL.ToString()));
                //    //Obtener la imagen de tipo byte para pasar a la aplicación

                //    //28/11/2014 Cambio Osmary
                //    //medio.Contenido.byImagen = ObtenerImagenByte(long.Parse(medio.Contenido.URL.ToString()));
                //    medio.Contenido.imagen = ObtenerImagen(long.Parse(medio.Contenido.URL));
                //}
                //medio.Contenido.URL = dr["URL"].ToString();

                long tmp = 0;
                long.TryParse(dr["URL"].ToString(), out tmp);

                //Cambio Osmary 04-12-2014 Solución para virtual print
                medio.Contenido.imagen = ObtenerImagenbyArray(long.Parse(medio.Contenido.URL.ToString())); //; ObtenerImagen(tmp);

                listaMedios.Add(medio);
            }

            return listaMedios;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de ramos
        /// </summary>
        /// <param name="pCodigo"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        public List<Modelo.Ramo> ObtenerListaRamo(long pCodigo, string pDescripcion)
        {
            Konecta.AccesoDatosSrv.MapaDatos md = new Konecta.AccesoDatosSrv.MapaDatos();
            List<Modelo.Ramo> lista = md.GetFullMasterTable<Modelo.Ramo>(pCodigo, pDescripcion);
            return lista.OrderBy(x=>x.Descripcion).ToList();
        }



        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve una lista de Acciones rol
        /// </summary>
        /// <param name="pCodRol"></param>
        /// <returns></returns>
        public List<Modelo.Acciones> ObtenerAccionesRol(long pCodRol)
        {
            string consulta = "SELECT [Cod_Accion], [Des_Accion]  FROM [Transaccion].[fnObtAccionesRol] (@Cod_Rol) ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter cod_Rol = new SqlParameter();
            cod_Rol.ParameterName = "@Cod_Rol";
            cod_Rol.Value = pCodRol;
            parametros.Add(cod_Rol);

            //EJECUTAR CONSULTA
            DataSet dsRoles = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "AccionesRoles", Conexiones.CN);
            List<Modelo.Acciones> listaAcciones = new List<Modelo.Acciones>();

            foreach (DataRow dr in dsRoles.Tables["AccionesRoles"].Rows)
            {
                Modelo.Acciones accion = new Modelo.Acciones();
                accion.Codigo = int.Parse(dr["Cod_Accion"].ToString());
                accion.Descripcion = dr["Des_Accion"].ToString();
                listaAcciones.Add(accion);
            }
            return listaAcciones;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de tipo beneficio
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <returns></returns>
        public long InsertarTipoBeneficio(Modelo.TipoBeneficio pBeneficio)
        {
            long codigo = InsertarMaestro<Modelo.TipoBeneficio>(pBeneficio, pBeneficio.Descripcion);
            pBeneficio.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de tipo categoria
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <returns></returns>
        public long InsertarTipoCategoria(Modelo.TipoCategoria pCategoria)
        {
            long codigo = InsertarMaestro<Modelo.TipoCategoria>(pCategoria, pCategoria.Descripcion);
            pCategoria.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 07-03-2016
        /// @Descripción: Inserta un registro en la tabla de tipo servicio
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <returns></returns>
        public long InsertarTipoServicio(Modelo.TipoServicio pServicio)
        {
            long codigo = InsertarMaestro<Modelo.TipoServicio>(pServicio, pServicio.Nombre);
            pServicio.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 07-03-2016
        /// @Descripción: Inserta un registro en la tabla de tipo Entrada
        /// </summary>
        /// <param name="pBeneficio"></param>
        /// <returns></returns>
        public long InsertarTipoEntrada(Modelo.TipoEntrada pTipoEntrada)
        {
            long codigo = InsertarMaestro<Modelo.TipoEntrada>(pTipoEntrada, pTipoEntrada.Descripcion);
            pTipoEntrada.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de  Acciones
        /// </summary>
        /// <param name="pAccion"></param>
        /// <returns></returns>
        public long InsertarAccion(Modelo.Acciones pAccion)
        {
            long codigo = InsertarMaestro<Modelo.Acciones>(pAccion, pAccion.Descripcion);
            pAccion.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de bancos 
        /// </summary>
        /// <param name="pBanco"></param>
        /// <returns></returns>
 
        public long InsertarBanco(Modelo.Banco pBanco)
        {
            long codigo = InsertarMaestro<Modelo.Banco>(pBanco, pBanco.Descripcion);
            pBanco.Codigo = codigo;
            return codigo;
        }

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de estatus
        /// </summary>
        /// <param name="pEstatus"></param>
        /// <returns></returns>
        public long InsertarEstatus(Modelo.Estatus pEstatus)
        {
            long codigo = InsertarMaestro<Modelo.Estatus>(pEstatus, pEstatus.Descripcion);
            pEstatus.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Luis Miguel GUevara
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de Ciudad
        /// </summary>
        /// <param name="pEstatus"></param>
        /// <returns></returns>
        public long InsertarCiudad(Modelo.Ciudad pCiudad, int cEstado)
        {
            String _nombreTabla = "[Maestro].[Ciudades]";
            long codigo = InsertarMaestroConCodigoAsociado<Modelo.Ciudad>(pCiudad,_nombreTabla,  cEstado, pCiudad.Descripcion);
            pCiudad.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de Marca
        /// </summary>
        /// <param name="pEstatus"></param>
        /// <returns></returns>
        public long InsertarMarca(Modelo.Marca pMarca, int idDistribuido)
        {
            String _nombreTabla = "[Maestro].[Marcas]";
            long codigo = InsertarMaestroConCodigoAsociado<Modelo.Marca>(pMarca, _nombreTabla, idDistribuido, pMarca.Descripcion);
            pMarca.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de Tipo Ramo
        /// </summary>
        /// <param name="pEstatus"></param>
        /// <returns></returns>
        public long InsertarTipoRamo(int cRamo, String pDescripcion)
        {
            String consulta = "INSERT INTO [Maestro].[TipoRamo]  ([Cod_Ramo],[Des_FormatoTienda]) VALUES ( " + cRamo + " , '" + pDescripcion + "')";

            long codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);
             
            return codigo;
       } 



         
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de Marcas
        /// </summary>
        /// <param name="pMarca"></param>
        /// <returns></returns>
        public long InsertarMarca(Modelo.Marca pMarca)
        {
            long codigo = InsertarMaestro<Modelo.Marca>(pMarca, pMarca.Descripcion);
            pMarca.Codigo = codigo;
            return codigo;
        }

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de paises
        /// </summary>
        /// <param name="pPais"></param>
        /// <returns></returns>
        public long InsertarPais(Modelo.Pais pPais)
        {
            long codigo = InsertarMaestro<Modelo.Pais>(pPais, pPais.Descripcion);
            pPais.Codigo = codigo;
            return codigo;
        }

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de profesiones
        /// </summary>
        /// <param name="pProfesion"></param>
        /// <returns></returns>
        public long InsertarProfesion(Modelo.Profesion pProfesion)
        {
            long codigo = InsertarMaestro<Modelo.Profesion>(pProfesion, pProfesion.Descripcion);
            pProfesion.Codigo = codigo;
            return codigo;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de tipo eventos
        /// </summary>
        /// <param name="pTipoEvento"></param>
        /// <returns></returns>
        public long InsertarTipoEvento(Modelo.TipoEvento pTipoEvento)
        {
            long codigo = InsertarMaestro<Modelo.TipoEvento>(pTipoEvento, pTipoEvento.Descripcion);
            pTipoEvento.Codigo = codigo;
            return codigo;
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de ramos
        /// </summary>
        /// <param name="pRamo"></param>
        /// <returns></returns>
        public long InsertarRamo(Modelo.Ramo pRamo)
        {
            long codigo = InsertarMaestro<Modelo.Ramo>(pRamo, pRamo.Descripcion);
            pRamo.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de tipo rol
        /// </summary>
        /// <param name="pTipoRol"></param>
        /// <returns></returns>
        public long InsertarTipoRol(Modelo.TipoRol pTipoRol)
        {
            long codigo = InsertarMaestro<Modelo.TipoRol>(pTipoRol, pTipoRol.Descripcion);
            pTipoRol.Codigo = codigo;
            return codigo;
        }

        
        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de medios de difusión
        /// </summary>
        /// <param name="pMedio"></param>
        /// <returns></returns>
        public long InsertarMeDifusion(Modelo.MedioDifusion pMedio)
        {
            long codigo = InsertarMaestro<Modelo.MedioDifusion>(pMedio, pMedio.Descripcion);
            pMedio.Codigo = codigo;
            return codigo;
        }

        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de algún maestro
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="pMaestro"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        private long InsertarMaestro<T>(T pMaestro, string pDescripcion) where T : class, new()
        {

            T obj = Activator.CreateInstance<T>(); //hence the new() contsraint

            //Abre el dicionario para obtener los campos
            Type objType = typeof(T);

            System.Xml.XmlNodeList atributos = MapaDatos.GetAttributesByDictionary(objType);

            //se obtienen los valores de los origenes de Tabla, Codigo y Descripcion
            System.Xml.XmlElement nodo = atributos[0] as System.Xml.XmlElement;
            string _nombreTabla = nodo.GetAttribute("Tabla");
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            descripcion.Value = pDescripcion;
            listaParametros.Add(descripcion);

            //Tabla
            SqlParameter nombreTabla = new SqlParameter("@Tabla", SqlDbType.VarChar);
            nombreTabla.Value = _nombreTabla;
            listaParametros.Add(nombreTabla);

            return ejecutarSPScalar("[Maestro].[spInsCodigoDescripcion]", Conexiones.CN, listaParametros);

        }


        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de algún maestro con Codigo Asociado
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="pMaestro"></param>
        /// <param name="pDescripcion"></param>
        /// <returns></returns>
        private long InsertarMaestroConCodigoAsociado<T>(T pMaestro, String _nombreTabla, int pCodigoAsociado, string pDescripcion) where T : class, new()
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            descripcion.Value = pDescripcion;
            listaParametros.Add(descripcion);

            //Cod
            SqlParameter codigo_asociado = new SqlParameter("@CodigoAsociado", SqlDbType.Int);
            codigo_asociado.Value = pCodigoAsociado;
            listaParametros.Add(codigo_asociado);

            //Tabla
            SqlParameter nombreTabla = new SqlParameter("@Tabla", SqlDbType.VarChar);
            nombreTabla.Value = _nombreTabla;
            listaParametros.Add(nombreTabla);

            //String consulta = "INSERT INTO '" + nombreTabla + "'  values( @descripcion , @codigoAsociado) SELECT SCOPE_IDENTITY ()";

            return ejecutarSPScalar("[Maestro].[spInsCodigoDescripcionAsociado]", Conexiones.CN, listaParametros);

        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de empresas
        /// </summary>
        /// <param name="pEmpresa"></param>
        /// <returns></returns>
        public long InsertarEmpresa(Modelo.Empresa pEmpresa)
        {
            //using (Tra)
            //{
                
            //}
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter cod_Ramo = new SqlParameter("@Cod_Ramo", SqlDbType.Int);
            cod_Ramo.Value = pEmpresa.Ramo.Codigo;
            listaParametros.Add(cod_Ramo);

            //@Cod_Operador
            SqlParameter cod_OperadorContacto = new SqlParameter("@Cod_OperadorContacto", SqlDbType.BigInt);
            cod_OperadorContacto.Value = pEmpresa.OperadorContacto.Codigo;
            listaParametros.Add(cod_OperadorContacto);

            //Des_Empresa
            SqlParameter des_Empresa = new SqlParameter("@Des_Empresa", SqlDbType.VarChar);
            des_Empresa.Value = pEmpresa.Descripcion;
            listaParametros.Add(des_Empresa);

            //Cod_Contenido
            SqlParameter rif = new SqlParameter("@Rif", SqlDbType.VarChar);
            rif.Value = pEmpresa.Rif;
            listaParametros.Add(rif);

            //direccion
            SqlParameter address = new SqlParameter("@Direccion", SqlDbType.VarChar);
            address.Value = pEmpresa.Direccion;
            listaParametros.Add(address);

            //telefono
            SqlParameter phonenbr = new SqlParameter("@Telefono", SqlDbType.VarChar);
            phonenbr.Value = pEmpresa.Telefono;
            listaParametros.Add(phonenbr);
            listaParametros.Add(new SqlParameter("@IdSubDivisionTerritorial", pEmpresa.IdSubdivision));

            //Insertar
            pEmpresa.Codigo = ejecutarSPScalar("[Maestro].[spInsEmpresa]", Conexiones.CN, listaParametros);

            int codSuc = 0;

            if (pEmpresa.Sucursales != null)
            {
                foreach (Modelo.Sucursal sucursal in pEmpresa.Sucursales)
                {
                    codSuc = InsertarSucursal(sucursal, pEmpresa.Codigo);
                    if (sucursal.EsPrincipal)
                    {
                        pEmpresa.MiPerfilAliado.Principal = new Sucursal() { Codigo = codSuc };
                    }
                }
            }

            //GuiaUrbana 
            if (pEmpresa.guiaurbana)
                if (pEmpresa.Codigo != 0)
                {
                    pEmpresa.MiPerfilAliado.CodigoEmpresa = pEmpresa.Codigo;
                    InsertarPerfilAliado(pEmpresa.MiPerfilAliado);
                }

            return pEmpresa.Codigo;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 07-03-2016
        /// @Descripción: Inserta los Telefonos del Perfil de un aliado
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        public void InsertarTelefonoPerfilAliado(long pCodPerfil, string pTelefono)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoPerfil = new SqlParameter("@Cod_PerfilAliado", SqlDbType.Int);
            CodigoPerfil.Value = pCodPerfil;
            parametros.Add(CodigoPerfil);

            SqlParameter Telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            Telefono.Value = pTelefono;
            parametros.Add(Telefono);

            ejecutarSPScalar("[Maestro].[spInsTelefonoAliado]", Conexiones.CN, parametros);
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 07-03-2016
        /// @Descripción: Inserta los Telefonos del Perfil de un aliado
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        public List<string> ObtenerTelefonosPerfilAliado(long pCodPerfil)
        {
            string consulta = "SELECT [Telefono] FROM [Maestro].[fnObtTelefonosPerfilAliado](@AliadoID)";

            List<string> Telefonos = new List<string>();
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter CodigoPerfil = new SqlParameter("@AliadoID", SqlDbType.Int);
            CodigoPerfil.Value = pCodPerfil;
            parametros.Add(CodigoPerfil);

            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "telefonosPerfil", Conexiones.CN);
            foreach (DataRow dr in ds.Tables["telefonosPerfil"].Rows)
            {
                Telefonos.Add(dr["Telefono"].ToString());
            }
            return Telefonos;
        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 07-03-2016
        /// @Descripción: Insertar Datos de Perfil de una Empresa
        /// </summary>
        /// <param></param>
        /// <returns></returns>
        public long InsertarPerfilAliado(Modelo.PerfilAliado pPerfil)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            //@Cod_Empresa
            SqlParameter cod_empresa = new SqlParameter("@Cod_Empresa", SqlDbType.BigInt);
            cod_empresa.Value = pPerfil.CodigoEmpresa;
            parametros.Add(cod_empresa);

            //@Descripcion
            SqlParameter descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            descripcion.Value = pPerfil.Descripcion;
            parametros.Add(descripcion);

            //@Direccion
            SqlParameter direccion = new SqlParameter("@Direccion", SqlDbType.VarChar);
            direccion.Value = pPerfil.Direccion;
            parametros.Add(direccion);

            //@Correo
            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar);
            correo.Value = pPerfil.InformacionContacto.Correo;
            parametros.Add(correo);

            //@URL
            SqlParameter urlImgen = new SqlParameter("@URL", SqlDbType.VarChar);
            urlImgen.Value = pPerfil.URL;
            parametros.Add(urlImgen);

            //@cod_sucursal
            SqlParameter cod_sucursal = new SqlParameter("@cod_sucursal", SqlDbType.BigInt);
            cod_sucursal.Value = pPerfil.Codigo;
            parametros.Add(cod_sucursal);

            //@facebook
            SqlParameter facebook = new SqlParameter("@facebook", SqlDbType.VarChar);
            facebook.Value = pPerfil.InformacionContacto.Facebook;
            parametros.Add(facebook);

            //@instagram
            SqlParameter instagram = new SqlParameter("@instagram", SqlDbType.VarChar);
            instagram.Value = pPerfil.InformacionContacto.Instagram;
            parametros.Add(instagram);

            //@twitter
            SqlParameter twitter = new SqlParameter("@twitter", SqlDbType.VarChar);
            twitter.Value = pPerfil.InformacionContacto.Twitter;
            parametros.Add(twitter);

            //@web
            SqlParameter sitioweb = new SqlParameter("@web", SqlDbType.VarChar);
            sitioweb.Value = pPerfil.InformacionContacto.SitioWeb;
            parametros.Add(sitioweb);

           ////Publicidad
           // SqlParameter publicidad = new SqlParameter("@Publicidad", SqlDbType.Bit);
           // publicidad.Value = pPerfil.InformacionContacto
           // parametros.Add(sitioweb);

            pPerfil.Codigo = ejecutarSPScalar("[Maestro].[spInsPerfilAliado]", Conexiones.CN, parametros);

            if (pPerfil.Codigo != null && pPerfil.Codigo != 0 && pPerfil.InformacionContacto.Telefonos != null && pPerfil.InformacionContacto.Telefonos.Count > 0)
            {
                foreach (string telef in pPerfil.InformacionContacto.Telefonos)
                {
                    InsertarTelefonoPerfilAliado(pPerfil.Codigo, telef);
                }
            }
            if (pPerfil.Publicidad && pPerfil.Codigo > 0)
            {
                string consulta = "UPDATE [Maestro].[PerfilEmpresa] set [MostrarPublicidad] = 1 WHERE [Cod_Perfil] = @Cod_Perfil";
                List<SqlParameter> parametros2 = new List<SqlParameter>();
                parametros2.Add(new SqlParameter("@Cod_Perfil", pPerfil.Codigo));
                ejecutarEjecutarConsulta(consulta, parametros2, Conexiones.CN);
               /* SqlConnection conexion = new SqlConnection(Conexiones.CN);
                SqlCommand command = new SqlCommand(consulta, conexion);
                command.CommandType = CommandType.Text;
                command.Parameters.Add(new SqlParameter("@Cod_Perfil", pPerfil.Codigo));
                conexion.Open();
                command.ExecuteNonQuery();
                conexion.Close();*/
            }
            return pPerfil.Codigo;
        }

        /// <summary>
        /// @Autor: Luis Gomez
        /// @Fecha Creacion: 29/09/2015
        /// @Descripción: Actualizar registro en la tabla de empresa
        /// </summary>
        /// <param name="pSucursal"></param>
        /// <returns></returns>
        public long ActualizarEmpresa(Modelo.Empresa pEmpresa)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            var codEmpresa = pEmpresa.Codigo;
            //Codigo Empresa
            SqlParameter cod_empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            cod_empresa.Value = pEmpresa.Codigo;
            listaParametros.Add(cod_empresa);

            SqlParameter cod_ramo = new SqlParameter("@Cod_Ramo", SqlDbType.Int);
            cod_ramo.Value = pEmpresa.Ramo.Codigo;
            listaParametros.Add(cod_ramo);

            //Rif
            SqlParameter rif = new SqlParameter("@Rif", SqlDbType.VarChar);
            rif.Value = pEmpresa.Rif;
            listaParametros.Add(rif);

            //Descripcion
            SqlParameter des_empresa = new SqlParameter("@Des_Empresa", SqlDbType.VarChar);
            des_empresa.Value = pEmpresa.Descripcion;
            listaParametros.Add(des_empresa);

            //Direccion
            SqlParameter direccion = new SqlParameter("@Direccion", SqlDbType.VarChar);
            direccion.Value = pEmpresa.Direccion;
            listaParametros.Add(direccion);

            //Telefono
            SqlParameter telefono = new SqlParameter("@Telefono", SqlDbType.VarChar);
            telefono.Value = pEmpresa.Telefono;
            listaParametros.Add(telefono);

            //Es activa
            SqlParameter es_activa = new SqlParameter("@Ind_Activa", SqlDbType.Int);
            es_activa.Value = pEmpresa.EsActiva == true ? "1" : "0";
            listaParametros.Add(es_activa);

            listaParametros.Add(new SqlParameter("@IdSubDivisionTerritorial",pEmpresa.IdSubdivision));
            //Actualizar
            pEmpresa.Codigo = ejecutarSPScalar("[Maestro].[spActEmpresa]", Conexiones.CN, listaParametros);

            if (pEmpresa.Sucursales.Count > 0)
            {
                foreach (var item in pEmpresa.Sucursales)
                {
                    ActualizarSucursal(item);
                }
            }
            pEmpresa.Codigo = Convert.ToInt32(codEmpresa);
            
            //ActualizarPerfilAliado(pEmpresa);
            return pEmpresa.Codigo;
        }

        public long ActualizarTipoEntrada(Modelo.TipoEntrada pTipoEntrada)
        {
            long codigo;
            string sql = @" UPDATE[Maestro].[TipoEntrada]
                            SET[nombre] = '" + pTipoEntrada.Descripcion + "' WHERE[codigo] = "+pTipoEntrada.Codigo+" ";

            codigo = ejecutarEjecutarConsulta(sql, new List<SqlParameter>(), Conexiones.CN);

            return codigo;
        }



        //Modificar PerfilAliado
        // El parametro es la clase empresa por que, a travez de ella, obtengo el codigo de sucursal que esta en perfil aliado.
        public long ActualizarPerfilAliado(Modelo.Empresa pEmpresa)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            #region comentado

            ////Codigo Empresa
            //SqlParameter cod_empresa = new SqlParameter("@CodEmpresa", SqlDbType.Int);
            //cod_empresa.Value = pEmpresa.Codigo;
            //listaParametros.Add(cod_empresa);

            ////Descripcion Aliado
            //SqlParameter Descripcion = new SqlParameter("@Descripcion", SqlDbType.VarChar);
            //Descripcion.Value = pEmpresa.MiPerfilAliado.Descripcion;
            //listaParametros.Add(Descripcion);

            ////Direccion Aliado
            //SqlParameter Direccion = new SqlParameter("@Direccion", SqlDbType.VarChar);
            //Direccion.Value = pEmpresa.MiPerfilAliado.Direccion;
            //listaParametros.Add(Direccion);

            ////Sucursal Aliado
            //SqlParameter CodSuc = new SqlParameter("@CodSucursal", SqlDbType.Int);
            ////foreach (var item in pEmpresa.MiPerfilAliado)
            ////{
            ////    if (item.EnPerfilAliado)
            ////    {
            //        CodSuc.Value = pEmpresa.MiPerfilAliado.Principal.Codigo;
            //        //break;
            ////    }
            ////}
            //listaParametros.Add(CodSuc);

            ////Facebook
            //SqlParameter Facebook = new SqlParameter("@Facebook", SqlDbType.VarChar);
            //Facebook.Value = pEmpresa.MiPerfilAliado.InformacionContacto.Facebook;
            //listaParametros.Add(Facebook);

            ////Instagram
            //SqlParameter Instagram = new SqlParameter("@Instagram", SqlDbType.VarChar);
            //Instagram.Value = pEmpresa.MiPerfilAliado.InformacionContacto.Instagram;
            //listaParametros.Add(Instagram);

            ////Twitter
            //SqlParameter Twitter = new SqlParameter("@Twitter", SqlDbType.VarChar);
            //Twitter.Value = pEmpresa.MiPerfilAliado.InformacionContacto.Twitter;
            //listaParametros.Add(Twitter);

            ////URL
            //SqlParameter URL = new SqlParameter("@URL", SqlDbType.VarChar);

            //URL.Value = pEmpresa.MiPerfilAliado.URL;
            //listaParametros.Add(URL);

            ////WEB
            //SqlParameter Web = new SqlParameter("@Web", SqlDbType.VarChar);
            //Web.Value = pEmpresa.MiPerfilAliado.InformacionContacto.SitioWeb;
            //listaParametros.Add(Web);

            ////Publicidad
            //SqlParameter Publicidad = new SqlParameter("@Publicidad", SqlDbType.Int);
            //Publicidad.Value = pEmpresa.MiPerfilAliado.Publicidad == true ? "1" : "0";
            //listaParametros.Add(Publicidad);
            #endregion

            long res = 1;
          int Publi = pEmpresa.MiPerfilAliado.Publicidad == true ? 1 : 0;


            //verificar si la empresa esta en perfil aliado

          string CadenaSQL1 = "select * FROM Maestro.PerfilEmpresa  p WHERE p.Cod_Empresa =" + pEmpresa.Codigo;

          //Actualizar
          string CadenaSQL = "UPDATE Maestro.PerfilEmpresa SET " +
              //"Cod_Empresa = " + pEmpresa.Codigo + " , " +
                              "Descripcion = '" + pEmpresa.MiPerfilAliado.Descripcion + "' , " +
                              "Direccion = '" + pEmpresa.MiPerfilAliado.Direccion + "' , " +
                              "cod_sucursal = " + pEmpresa.MiPerfilAliado.Principal.Codigo + " , " +
                              "DirFacebook = '" + pEmpresa.MiPerfilAliado.InformacionContacto.Facebook + "' , " +
                              "DirInstagram = '" + pEmpresa.MiPerfilAliado.InformacionContacto.Instagram + "' , " +
                              "DirTwitter = '" + pEmpresa.MiPerfilAliado.InformacionContacto.Twitter + "' , " +
                              "URL = '" + pEmpresa.MiPerfilAliado.URL + "' , " +
                              "DirWeb = '" + pEmpresa.MiPerfilAliado.InformacionContacto.SitioWeb + "' , " +
                              "MostrarPublicidad = " + Publi + " , " +
                              "Correo = '" + pEmpresa.MiPerfilAliado.InformacionContacto.Correo + " ' " +
                              "WHERE " +
                              "Cod_Empresa = " + pEmpresa.Codigo;//+ " And cod_sucursal = " + pEmpresa.MiPerfilAliado.Principal.Codigo;

          DataSet ds = ejecutarConsultaOFuncion(CadenaSQL1, listaParametros,"PerfilEmpresa", Conexiones.CN);

          if (ds.Tables["PerfilEmpresa"].Rows.Count > 0)
          {
              res = ejecutarEjecutarConsulta(CadenaSQL, listaParametros,Conexiones.CN);
          }
          else
          {
              pEmpresa.MiPerfilAliado.CodigoEmpresa = pEmpresa.Codigo;
              //pEmpresa.MiPerfilAliado.Codigo = pEmpresa.MiPerfilAliado.Principal.Codigo;
              InsertarPerfilAliado(pEmpresa.MiPerfilAliado);
          }
            
            return pEmpresa.Codigo;
        }



        /// <summary>
        /// @Autor: Luis Gomez
        /// @Fecha Creacion: 29/09/2015
        /// @Descripción: Inserta un registro en la tabla de sucursal
        /// </summary>
        /// <param name="pSucursal"></param>
        /// <returns></returns>
        public int InsertarSucursal(Modelo.Sucursal pSucursal, long pCodempresa)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Codigo Empresa
            SqlParameter cod_empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            cod_empresa.Value = pCodempresa;
            listaParametros.Add(cod_empresa);

            //Tipo formato tienda
            SqlParameter cod_formato_tienda = new SqlParameter("@Cod_FormatoTienda", SqlDbType.Int);
            cod_formato_tienda.Value = pSucursal.CodFormato;
            listaParametros.Add(cod_formato_tienda);

            //Codigo ciudad
            SqlParameter cod_ciudad = new SqlParameter("@Cod_Ciudad", SqlDbType.Int);
            cod_ciudad.Value = 0;
            listaParametros.Add(cod_ciudad);

            //Descripcion sucursal
            SqlParameter des_sucursal = new SqlParameter("@Des_Sucursal", SqlDbType.VarChar);
            des_sucursal.Value = pSucursal.Descripcion;
            listaParametros.Add(des_sucursal);

            //Coordenada x
            SqlParameter coord_x = new SqlParameter("@CoordX", SqlDbType.Decimal);
            coord_x.Value = pSucursal.Latitud;
            listaParametros.Add(coord_x);

            //Coordenada y
            SqlParameter coord_y = new SqlParameter("@CoordY", SqlDbType.Decimal);
            coord_y.Value = pSucursal.Longitud;
            listaParametros.Add(coord_y);
            listaParametros.Add(new SqlParameter("@IdSubDivisionTerritorial", pSucursal.Ciudad.Codigo));

            SqlParameter indPrincipal = new SqlParameter("@Ind_Principal", SqlDbType.Bit);
            indPrincipal.Value = pSucursal.EsPrincipal;
            listaParametros.Add(indPrincipal);
            //Insertar
            pSucursal.Codigo = ejecutarSPScalar("[Maestro].[spInsSucursal]", Conexiones.CN, listaParametros);

            return pSucursal.Codigo;
        }

        /// <summary>
        /// @Autor: Luis Gomez
        /// @Fecha Creacion: 29/09/2015
        /// @Descripción: Actualizar registro en la tabla de sucursal
        /// </summary>
        /// <param name="pSucursal"></param>
        /// <returns></returns>
        public int ActualizarSucursal(Modelo.Sucursal pSucursal)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Codigo Sucursal
            SqlParameter cod_sucursal = new SqlParameter("@Cod_Sucursal", SqlDbType.Int);
            cod_sucursal.Value = pSucursal.Codigo;
            listaParametros.Add(cod_sucursal);

            //Tipo formato tienda
            SqlParameter cod_formato_tienda = new SqlParameter("@Cod_FormatoTienda", SqlDbType.Int);
            cod_formato_tienda.Value = pSucursal.CodFormato;
            listaParametros.Add(cod_formato_tienda);

            //Codigo ciudad
            SqlParameter cod_ciudad = new SqlParameter("@Cod_Ciudad", SqlDbType.Int);
            cod_ciudad.Value = 1;
            listaParametros.Add(cod_ciudad);

            //Descripcion sucursal
            SqlParameter des_sucursal = new SqlParameter("@Des_Sucursal", SqlDbType.VarChar);
            des_sucursal.Value = pSucursal.Descripcion;
            listaParametros.Add(des_sucursal);

            //Es activa
            SqlParameter es_activa = new SqlParameter("@Ind_Activa", SqlDbType.Int);
            es_activa.Value = pSucursal.EsActiva == true ? "1":"0";
            listaParametros.Add(es_activa);

            //Principal
            SqlParameter esPrincipal = new SqlParameter("@ind_principal", SqlDbType.Bit);
            esPrincipal.Value = pSucursal.EsPrincipal;
            listaParametros.Add(esPrincipal);

            //Coordenada x
            SqlParameter coord_x = new SqlParameter("@CoordX", SqlDbType.Decimal);
            coord_x.Value = pSucursal.Longitud;
            listaParametros.Add(coord_x);

            //Coordenada y
            SqlParameter coord_y = new SqlParameter("@CoordY", SqlDbType.Decimal);
            coord_y.Value = pSucursal.Latitud;
            listaParametros.Add(coord_y);

            //Actualizar
            pSucursal.Codigo = ejecutarSPScalar("[Maestro].[spActSucursal]", Conexiones.CN, listaParametros);

            return pSucursal.Codigo;
        }


        public long EliminarSucursal(int pCodSuc)
        {
            try
            {
                List<SqlParameter> parametros = new List<SqlParameter>();
                string CadenaSQL = "DELETE FROM Maestro.Sucursales WHERE Cod_Sucursal =" + pCodSuc;

                return ejecutarEjecutarConsulta(CadenaSQL, parametros, Conexiones.CN);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// @Autor: Luis Gómez
        /// @Modified: Ervin La Rosa
        /// @Fecha Creacion: 
        /// @Descripción: Devuelve los datos de una sucursal del maestro de konecta por su código - Agregar indSucursalPrincipal
        /// </summary>
        /// <param name="pCodSucursal"></param>
        /// <returns></returns>
        public List<Konecta.Modelo.Sucursal> ObtenerSucursal(int pCodSucursal)
        {

            int pCodEmpresa = 0;
            string consulta = @" SELECT [Cod_Sucursal]
                            ,[Cod_FormatoTienda]
                            ,[Cod_Ciudad]
                            ,[Des_Sucursal]
                            ,[Ind_Activa]
                            ,[CoordX]
                            ,[CoordY]
                            ,[Cod_Empresa]
                            ,[Ind_Principal]
                            FROM [Maestro].[Sucursales] WHERE 0=0";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (pCodSucursal != 0)
            {
                consulta += " AND Cod_Sucursal = @Cod_Sucursal";
                SqlParameter cod_Sucursal = new SqlParameter();
                cod_Sucursal.ParameterName = "@Cod_Sucursal";
                cod_Sucursal.Value = pCodSucursal;
                parametros.Add(cod_Sucursal);
            }

            //EJECUTAR CONSULTA
            DataSet dsSucursal = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Sucursal", Conexiones.CN);

            List<Modelo.Sucursal> listsucursal = new List<Modelo.Sucursal>();

            foreach (DataRow dr in dsSucursal.Tables["Sucursal"].Rows)
            {
                decimal tmpLon = 0;
                decimal tmpLat = 0;

                decimal.TryParse(dr["CoordX"].ToString(), out tmpLon);
                decimal.TryParse(dr["CoordY"].ToString(), out tmpLat);

                Konecta.Modelo.Sucursal sucursal = new Modelo.Sucursal();
                sucursal.Codigo = int.Parse(dr["Cod_Sucursal"].ToString());
                //sucursal.CodFormato = int.Parse(dr["Cod_FormatoTienda"].ToString());
                sucursal.Descripcion = dr["Des_Sucursal"].ToString();
                sucursal.Latitud = tmpLat;
                sucursal.Longitud = tmpLon;
                sucursal.EsActiva = bool.Parse(dr["Ind_Activa"].ToString());
                sucursal.EsPrincipal = bool.Parse(dr["Ind_Principal"].ToString());
                sucursal.Ciudad = new Modelo.Ciudad();
                sucursal.Ciudad.Codigo = int.Parse(dr["Cod_Ciudad"].ToString());
                pCodEmpresa = int.Parse(dr["Cod_Empresa"].ToString());
                listsucursal.Add(sucursal);
            }
            //listsucursal = VerificarSucPerfilAliado(pCodEmpresa, listsucursal);

            return listsucursal;

        }

        //Verifico cual es la sucursal con los datos de perfil aliado
        public List<Modelo.Sucursal> VerificarSucPerfilAliado(int pCodEmpresa, List<Modelo.Sucursal> ListSucursal)
        {
            string CadenaSQL = "SELECT * FROM Maestro.PerfilEmpresa p WHERE p.Cod_Empresa= " + pCodEmpresa;

            List<SqlParameter> parametros = new List<SqlParameter>();
            DataSet dsPerfilAliado = ejecutarConsultaOFuncion(CadenaSQL,
                                                         parametros, "Sucursal", Conexiones.CN);

            if (dsPerfilAliado.Tables["Sucursal"].Rows.Count > 0)
                foreach (var item in ListSucursal)
                {
                    foreach (DataRow dr in dsPerfilAliado.Tables["Sucursal"].Rows)
                    {
                        if (item.Codigo == int.Parse(dr["cod_sucursal"].ToString()))
                        {
                            item.EsPrincipal = true;
                            break;
                        }
                    }

                }
            return ListSucursal;
        }

        public long EliminarPerfilEmpresa(int pCodEmpresa)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            long CodPerfil = 0;
            try
            {
                
                string CadenaSQL1 = "SELECT TOP 1 [Cod_Perfil] FROM [Maestro].[PerfilEmpresa] WHERE Cod_Empresa =" + pCodEmpresa;
                DataSet DatosPerfil = ejecutarConsultaOFuncion(CadenaSQL1,parametros,"PerfilEmpresa",Conexiones.CN);

                foreach (DataRow drFilaActual in DatosPerfil.Tables["PerfilEmpresa"].Rows)
                {
                    CodPerfil = int.Parse(drFilaActual["Cod_Perfil"].ToString());
                }

                if (CodPerfil == null || CodPerfil == 0)
                {
                   
                }
                else
                {
                    string CadenaSQL2 = "DELETE FROM [Maestro].[TelefonosAliado] WHERE [Cod_PerfilAliado] =" + CodPerfil;
                    long EliminarTelefonos = ejecutarEjecutarConsulta(CadenaSQL2, parametros, Conexiones.CN);
                }

                string CadenaSQL = "DELETE FROM Maestro.PerfilEmpresa ";
                CadenaSQL += "WHERE Cod_Empresa = " + pCodEmpresa;
                return ejecutarEjecutarConsulta(CadenaSQL, parametros, Conexiones.CN);
            }
            catch (Exception ex)
            {

                throw ex; 
            }
           
        }


        /// <summary>
        /// @Autor: Osmary Figuera
        /// @Fecha Creacion: 
        /// @Descripción: Inserta un registro en la tabla de roles
        /// </summary>
        /// <param name="pRol"></param>
        /// <returns></returns>
        public long InsertarRol(Modelo.Rol pRol)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Tipo Beneficio
            SqlParameter cod_TipoRol = new SqlParameter("@Cod_TipoRol", SqlDbType.BigInt);
            cod_TipoRol.Value = pRol.Tipo.Codigo;
            listaParametros.Add(cod_TipoRol);

            //@Cod_Operador
            SqlParameter des_Rol = new SqlParameter("@Des_Rol", SqlDbType.VarChar);
            des_Rol.Value = pRol.Descripcion;
            listaParametros.Add(des_Rol);

            //@Ind_Activo
            SqlParameter ind_Activo = new SqlParameter("@Ind_Activo", SqlDbType.Bit);
            ind_Activo.Value = Convert.ToInt32(pRol.Activo);
            listaParametros.Add(ind_Activo);

            //Insertar
            pRol.Codigo = ejecutarSPScalar("[Maestro].[spInsRol]", Conexiones.CN, listaParametros);

            return pRol.Codigo;
        }

        /// <summary>
        /// @Autor: Elvis Gonzalez
        /// @Fecha Creacion: 09/04/2015
        /// @Descripción: Inserta un registro en la tabla de ReporteOlap        
        /// </summary>
        /// <param name="pReporteNuevo"></param>
        /// <returns></returns>
        public long InsertarReporteOLAP(Modelo.ReporteOLAP pReporteNuevo)
        {

            string _sql = "insert into Maestro.ReportesOLAP (CodUsuario, NombreReporte, XMLDatos) values (@codusr, @nomRep, @xmldata)";

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Codigo del usuario
            SqlParameter codUsuario = new SqlParameter("@codusr", SqlDbType.Int);
            codUsuario.Value = pReporteNuevo.Codusuario;
            listaParametros.Add(codUsuario);

            //Nombre del reporte
            SqlParameter nomReporte = new SqlParameter("@nomRep", SqlDbType.VarChar);
            nomReporte.Value = pReporteNuevo.NombreReporte;
            listaParametros.Add(nomReporte);

            //Definicion en XML
            SqlParameter xmlData = new SqlParameter("@xmldata", SqlDbType.Text);
            codUsuario.Value = pReporteNuevo.DatosReporte;
            listaParametros.Add(xmlData);

            pReporteNuevo.CodReporte = ejecutarSPScalar(_sql, Conexiones.CN, listaParametros);

            return (long)pReporteNuevo.CodReporte;

        }

        /// <summary>
        /// @Autor: Elvis Gonzalez
        /// @Fecha Creacion: 09/04/2015
        /// @Descripción: Actualiza un registro en la tabla de ReporteOlap        
        /// </summary>
        /// <param name="pReporteActualizar"></param>
        /// <returns></returns>
        public long EditarReporteOLAP(Modelo.ReporteOLAP pReporteActualizar)
        {
            string _sql = "update Maestro.ReportesOLAP set NombreReporte = '@nomRep', xmldatos = '@xmldata' where codReporte = @codrepo)";

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Codigo del usuario
            SqlParameter codReporte = new SqlParameter("@codrepo", SqlDbType.Int);
            codReporte.Value = pReporteActualizar.CodReporte;
            listaParametros.Add(codReporte);

            //Nombre del reporte
            SqlParameter nomReporte = new SqlParameter("@nomRep", SqlDbType.VarChar);
            nomReporte.Value = pReporteActualizar.NombreReporte;
            listaParametros.Add(nomReporte);

            //Definicion en XML
            SqlParameter xmlData = new SqlParameter("@xmldata", SqlDbType.Text);
            xmlData.Value = pReporteActualizar.DatosReporte;
            listaParametros.Add(xmlData);

            ejecutarSPScalar(_sql, Conexiones.CN, listaParametros);

            return pReporteActualizar.CodReporte;
        }

        /// <summary>
        /// @Autor: Luis Miguel Guevara
        /// @Fecha Creacion: 10/11/2015
        /// @Descripción: Elimina un registro de la tabla de algun Maestro       
        /// </summary> 
        /// <returns></returns>
        public long EliminarFilaMaestro(string pNombreTabla, string nColumna, int Codigo )
        {
            long a = new long();

            string consulta = "DELETE FROM  [Maestro]." + pNombreTabla + " WHERE " + nColumna + " = " + Codigo;

            a = ejecutarEliminarFilaMaestros(consulta, new List<SqlParameter>(), pNombreTabla, Conexiones.CN); 

            return a;

        }        
        /// <summary>
        /// @Autor: Elvis Gonzalez
        /// @Fecha Creacion: 09/04/2015
        /// @Descripción: Elimina un registro de la tabla de ReporteOlap        
        /// </summary>
        /// <param name="pReporteEliminar"></param>
        /// <returns></returns>
        public long EliminarReporteOLAP(Modelo.ReporteOLAP pReporteEliminar)
        {
            string _sql = "Delete * from Maestro.ReportesOLAP where codReporte = @codrepo)";

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Codigo del usuario
            SqlParameter codReporte = new SqlParameter("@codrepo", SqlDbType.Int);
            codReporte.Value = pReporteEliminar.CodReporte;
            listaParametros.Add(codReporte);

            ejecutarSPScalar(_sql, Conexiones.CN, listaParametros);

            return pReporteEliminar.CodReporte;

        }

        /// <summary>
        /// @Autor: Elvis Gonzalez
        /// @Fecha Creacion: 09/04/2015
        /// @Descripción: Lista registros en la tabla de ReporteOlap para un usuario
        /// </summary>
        /// <param name="CodUsuario">Código del usuario que ejecuta la consulta</param>
        /// <returns>Retorna lista de objetos ReporteOLAP</returns>
        public List<Modelo.ReporteOLAP> ObtenerListaReporteOLAP(int CodUsuario)
        {
            string consulta = "SELECT [CodReporte] ,[CodUsuario] ,[NombreReporte] ,[XMLDatos] FROM [Maestro].[ReportesOLAP] WHERE CodUsuario = @CodUsuario ";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter codUsuario = new SqlParameter();
            codUsuario.ParameterName = "@CodUsuario";
            codUsuario.Value = CodUsuario;
            parametros.Add(codUsuario);

            //EJECUTAR CONSULTA
            DataSet dsReportes = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "ReportesOLAP", Conexiones.CN);
            List<Modelo.ReporteOLAP> listaReportes = new List<Modelo.ReporteOLAP>();

            foreach (DataRow drFilaActual in dsReportes.Tables["ReportesOLAP"].Rows)
            {
                Modelo.ReporteOLAP repoObtenido = new Modelo.ReporteOLAP();
                repoObtenido.Codusuario = int.Parse(drFilaActual["CodUsuario"].ToString());
                repoObtenido.CodReporte = int.Parse(drFilaActual["CodReporte"].ToString());
                repoObtenido.NombreReporte = drFilaActual["NombreReporte"].ToString();
                repoObtenido.DatosReporte = drFilaActual["XMLDatos"].ToString();
                listaReportes.Add(repoObtenido);
            }
            return listaReportes;
        }


        #endregion Maestros



        #region Generales
        /// <summary>
        /// EJECUTAR FUNCIONES O CONSULTAS QUE DEVUELVAN UN DATASET
        /// </summary>
        /// <param name="pConsulta"></param>
        /// <param name="Conexion"></param>
        /// <param name="pParametros"></param>
        /// <param name="pNombreTablaDS"></param>
        /// <returns></returns>
        DataSet ejecutarConsultaOFuncion(string pConsulta, List<SqlParameter> pParametros, string pNombreTablaDS, string pCadenaConexion)
        {
            SqlConnection conexion = new SqlConnection(pCadenaConexion);
            SqlCommand consultarCMD = new SqlCommand(pConsulta, conexion);
            List<String> Tablenames = new List<String>();
            

            if (pParametros != null)
            {
                foreach (SqlParameter parametro in pParametros)
                {
                    consultarCMD.Parameters.Add(parametro);
                }
            }
            SqlDataAdapter consultarADP = new SqlDataAdapter(consultarCMD);
            DataSet ds = new DataSet();
            consultarADP.Fill(ds, pNombreTablaDS);

            consultarCMD.Dispose();
            consultarADP.Dispose();
            return ds;
        }

        /// <summary>
        /// CONSULTAR NOMBRES MAESTROS
        /// </summary>
        /// <param name="pConsulta"></param>
        /// <param name="Conexion"></param>
        /// <param name="pParametros"></param>
        /// <param name="pNombreTablaDS"></param>
        /// <returns></returns>
        public List<String> ejecutarConsultaMaestros(string pConsulta, string pNombreTablaDS, string pCadenaConexion)
        {
            SqlConnection conexion = new SqlConnection(pCadenaConexion);
            SqlCommand consultarCMD = new SqlCommand(pConsulta, conexion);
            List<String> Tablenames = new List<String>();

            conexion.Open();

            using (SqlDataReader reader = consultarCMD.ExecuteReader())
            {
                while (reader.Read())
                {
                    Tablenames.Add(reader.GetString(0));
                }
            }

            conexion.Close();
            return Tablenames;
        }


        /// <summary>
        /// Eliminar Fila MAESTROS
        /// </summary>
        /// <param name="pConsulta"></param>
        /// <param name="pCadenaConexion"></param>
        /// <param name="pParametros"></param>
        /// <param name="pNombreTablaDS"></param>
        /// <returns></returns>
        public long ejecutarEliminarFilaMaestros(string pConsulta,  List<SqlParameter> pParametros, string pNombreTablaDS, string pCadenaConexion)
        {
            SqlConnection conexion = new SqlConnection(pCadenaConexion);
            SqlCommand consultarCMD = new SqlCommand(pConsulta, conexion);

            long resultado = new long();

            conexion.Open();

            SqlDataReader reader = consultarCMD.ExecuteReader();

            conexion.Close();

            return resultado;
        }

        /// <summary>
        /// Actualizar MAESTROS
        /// </summary>
        /// <param name="pConsulta"></param>
        /// <param name="pCadenaConexion"></param>
        /// <param name="pParametros"></param>
        /// <param name="pNombreTablaDS"></param>
        /// <returns></returns>
        public long ejecutarEjecutarConsulta(string pConsulta, List<SqlParameter> pParametros, string pCadenaConexion)
        {
            SqlConnection conexion = new SqlConnection(pCadenaConexion);
            SqlCommand consultarCMD = new SqlCommand(pConsulta, conexion);
            foreach (SqlParameter parameter in pParametros) {
                consultarCMD.Parameters.Add(parameter);
            }

            long resultado = new long();

            conexion.Open();

            SqlDataReader reader = consultarCMD.ExecuteReader();

            conexion.Close();

            return resultado;
        } 

        /// <summary>
        /// EJECUTAR SP CON EXECUTENONQUERY
        /// </summary>
        /// <param name="pNombreSP"></param>
        /// <param name="pConexion"></param>
        /// <param name="pParametros"></param>
        /// <returns></returns>
        private int ejecutarSPScalar(string pNombreSP, string pConexion, List<SqlParameter> pParametros)
        {


            SqlConnection conexion = new SqlConnection(pConexion);
            SqlCommand command = new SqlCommand(pNombreSP, conexion);
            command.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter parametro in pParametros)
            {
                command.Parameters.Add(parametro);
            }



            int codigo = 0;
            try
            {
                conexion.Open();
                object resultado = command.ExecuteScalar();
                codigo = int.Parse(resultado == null ? "0" : resultado.ToString());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                conexion.Close();
            }
            return codigo;

        }

        #endregion Generales


        #region Seguridad

        /// <summary>
        /// @Autor: Jesus Reyes
        /// @Fecha Creacion: 27/11/2018
        /// @Descripción: Obtener el usuario que se esta logeando
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <param name="pClave"></param>
        /// <returns>Usuario</returns>
        public Modelo.Usuario LoginUsuario(string pUsuario, string pClave)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Operador
            SqlParameter Usuario = new SqlParameter();
            Usuario.ParameterName = "@Usuario";
            Usuario.Value = pUsuario;
            parametros.Add(Usuario);

            //Empresa
            SqlParameter Clave = new SqlParameter();
            Clave.ParameterName = "@Clave";
            Clave.Value = pClave;
            parametros.Add(Clave);


            DataSet ds = ejecutarConsultaOFuncion("exec [Maestro].[spMercadeoLogin] @Usuario,@Clave", parametros, "Sesion", Conexiones.CN);
            Modelo.Usuario user = new Modelo.Usuario();

            if (ds.Tables["Sesion"].Rows.Count > 0)
            {
                if (ds.Tables["Sesion"].Columns.Contains("Id_Rol"))
                {
                    user.Codigo = (ds.Tables["Sesion"].Columns.Contains("Cod_Socio")) ? long.Parse(ds.Tables["Sesion"].Rows[0]["Cod_Socio"].ToString()) : long.Parse(ds.Tables["Sesion"].Rows[0]["Cod_Operador"].ToString());
                    user.Nombre = ds.Tables["Sesion"].Rows[0]["Nombres"].ToString();
                    user.Apellido = ds.Tables["Sesion"].Rows[0]["Apellidos"].ToString();
                    user.UserName = ds.Tables["Sesion"].Rows[0]["Usuario"].ToString();
                    user.Clave = ds.Tables["Sesion"].Rows[0]["Clave"].ToString();
                    user.Activo = bool.Parse(ds.Tables["Sesion"].Rows[0]["IndActivo"].ToString());

                    user.Rol = new Rol()
                    {
                        Codigo = (ds.Tables["Sesion"].Columns.Contains("Cod_Socio")) ? 2 : (user.UserName == "usrKonecta") ? 1 : 3,
                        Descripcion = (ds.Tables["Sesion"].Columns.Contains("Cod_Socio")) ? "Socio" : (user.UserName == "usrKonecta") ? "Mercadeo" : "Aliado",
                        Activo = user.Activo,
                        Territorio = (user.UserName == "usrKonecta") ? new Modelo.Territorio() :  new Modelo.Territorio()
                        {
                            Codigo = int.Parse(ds.Tables["Sesion"].Rows[0]["Cod_Territorio"].ToString()),
                            Descripcion = ds.Tables["Sesion"].Rows[0]["Territorio"].ToString()
                        }
                    };

                    if(user.Rol.Codigo == 3)
                    {
                        user.Rol.Compania = new Modelo.Empresa()
                        {
                            Codigo = int.Parse(ds.Tables["Sesion"].Rows[0]["Cod_Empresa"].ToString()),
                            Descripcion = ds.Tables["Sesion"].Rows[0]["Empresa"].ToString()
                        };
                    }

                    return user;
                }
                else
                {
                    return null;
                }

            }
            return null;
        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtener el rol de un operador en una empresa
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <returns></returns>
        public Modelo.Rol ObtenerRolOperadorEmpresa(long pCodOperador, long pCodEmpresa)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Operador
            SqlParameter cod_Operador = new SqlParameter();
            cod_Operador.ParameterName = "@Cod_Operador";
            cod_Operador.Value = pCodOperador;
            parametros.Add(cod_Operador);

            //Empresa
            SqlParameter cod_Empresa = new SqlParameter();
            cod_Empresa.ParameterName = "@Cod_Empresa";
            cod_Empresa.Value = pCodEmpresa;
            parametros.Add(cod_Empresa);

            DataSet dsRoles = ejecutarConsultaOFuncion("SELECT [Cod_Rol], [Des_Rol], [Cod_TipoRol], [Ind_Activo], [Cod_Empresa] FROM [Maestro].[fnObtRolOperadorxEmpresa] (@Cod_Empresa, @Cod_Operador)",
                                                           parametros, "Roles", Conexiones.CN);
            Modelo.Rol rol = new Modelo.Rol();

            if (dsRoles.Tables["Roles"].Rows.Count > 0)
            {

                //Codigo
                rol.Codigo = int.Parse(dsRoles.Tables["Roles"].Rows[0]["Cod_Rol"].ToString());
                //Descripcion
                rol.Descripcion = dsRoles.Tables["Roles"].Rows[0]["Des_Rol"].ToString();
                //Tipo
                rol.Tipo = new Modelo.TipoRol();
                rol.Tipo.Codigo = int.Parse(dsRoles.Tables["Roles"].Rows[0]["Cod_TipoRol"].ToString());
                //Activo
                rol.Activo = bool.Parse(dsRoles.Tables["Roles"].Rows[0]["Ind_Activo"].ToString());
                //rol.Compania = new Modelo.Empresa() { Codigo =  };

                List<Modelo.Empresa> empresa = ObtenerEmpresa(int.Parse(dsRoles.Tables["Roles"].Rows[0]["Cod_Empresa"].ToString()), null,0,false);
                if (empresa.Count > 0)
                    rol.Compania = empresa[0];

            }

            return rol;
        }

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Insertar un registro en la tabla roles por operador
        /// </summary>
        /// <param name="pCodOperador"></param>
        /// <param name="pCodEmpresa"></param>
        /// <param name="pRoles"></param>
        public void InsertarRolesOperador(long pCodOperador, long pCodEmpresa, List<Modelo.Rol> pRoles)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //Cod_Operador
            SqlParameter cod_Operador = new SqlParameter("@Cod_Operador", SqlDbType.BigInt);
            cod_Operador.Value = pCodOperador;
            listaParametros.Add(cod_Operador);

            //@Cod_Empresa
            SqlParameter cod_Empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            cod_Empresa.Value = pCodEmpresa;
            listaParametros.Add(cod_Empresa);

            //Cod_Rol
            SqlParameter cod_Rol = new SqlParameter("@Cod_Rol", SqlDbType.Int);
            listaParametros.Add(cod_Rol);

            foreach (Modelo.Rol rol in pRoles)
            {
                cod_Rol.Value = rol.Codigo;
                //Insertar
                ejecutarSPScalar("[Maestro].[spInsOperadoresEmpresaRol]", Conexiones.CN, listaParametros);
            }

        }



        public long InsertarAccionRol(long pCodAccion, long pCodRol)
        {
            return 0;
        }

        public void EliminarRolUsuarioCompania(long pCodOperador, long pCodEmpresa, Modelo.Rol pRol)
        {
        }

        public List<Modelo.Usuario> ObtenerUsuariosRol()
        {
            return new List<Modelo.Usuario>();
        }

        public void ActualizarRol(Modelo.Rol pRol)
        {
            long codigo = new long();

            int Ind_Activo = Convert.ToInt32(pRol.Activo);

            string consulta = "update  [Maestro].[Roles] set Des_Rol = '" + pRol.Descripcion + "', Cod_TipoRol = " + pRol.Tipo.Codigo + ", Ind_Activo = " + Ind_Activo + " WHERE Cod_Rol = " + pRol.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

        }

        public long ActualizarEstatus(Modelo.Estatus pEstatus)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[Estatus] set Des_Estatus = '" + pEstatus.Descripcion + "' WHERE Cod_Estatus = " + pEstatus.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarProfesion(Modelo.Profesion pProfesion)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[Profesiones] set Des_Profesion = '" + pProfesion.Descripcion + "' WHERE Cod_Profesion = " + pProfesion.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarTipoBeneficio(Modelo.TipoBeneficio pBeneficio)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[TiposBeneficios] set Des_TipoBeneficio = '" + pBeneficio.Descripcion + "' WHERE Cod_TipoBeneficio = " + pBeneficio.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarTipoCategoria(Modelo.TipoCategoria pCategoria)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[TiposCategorias] set Des_TipoCategoria = '" + pCategoria.Descripcion + "' WHERE Cod_TipoCategoria = " + pCategoria.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarTipoEvento(Modelo.TipoEvento pEvento)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[TiposEventos] set Des_TipoEvento = '" + pEvento.Descripcion + "' WHERE Cod_TipoEvento = " + pEvento.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarRamo(Modelo.Ramo pRamo)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[Ramos] set Des_Ramo = '" + pRamo.Descripcion + "' WHERE Cod_Ramo = " + pRamo.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarTipoRamo(int cRamo, String pDescripcion, int codIndex)
        {
            String consulta = "update  [Maestro].[TipoRamo] set  Cod_Ramo = " + cRamo + ", Des_FormatoTienda =  '" + pDescripcion + "' WHERE Cod_TipoRamo = " + codIndex;

            long codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;
        }
        public long ActualizarTipoRol(Modelo.TipoRol pTipoRol)
        {
            string consulta = "update  [Maestro].[TiposRoles] set Des_TipoRol = '" + pTipoRol.Descripcion + "' WHERE Cod_TipoRol = " + pTipoRol.Codigo;

            long codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;
        } 
        public long ActualizarCiudad(Modelo.Ciudad pCiudad, int codEstado)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[Ciudades] set Des_Ciudad = '" + pCiudad.Descripcion + "', Cod_Estado = " + codEstado + " WHERE Cod_Ciudad = " + pCiudad.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

        public long ActualizarMarca(Modelo.Marca pMarca, int IdDistribuidorxMarca)
        {
            long codigo = new long();

            string consulta = "update  [Maestro].[Marcas] set Des_Marca = '" + pMarca.Descripcion + "', IdDistribuidorxMarca = " + IdDistribuidorxMarca + " WHERE Cod_Marca = " + pMarca.Codigo;

            codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

            return codigo;

        }

         

        //public long ActualizarTipoRamo(Modelo.tipo pRamo, int codRamo)
        //{
        //    long codigo = new long();

        //    string consulta = "update  [Maestro].[TipoRamo] set Des_FormatoTienda = '" + pMarca.Descripcion + "', Cod_Estado = " + IdDistribuidorxMarca + " WHERE Cod_Marca = " + pMarca.Codigo;

        //    codigo = ejecutarEjecutarConsulta(consulta, new List<SqlParameter>(), Conexiones.CN);

        //    return codigo;

        //}


        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: 
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <param name="pSeguridad"></param>
        public void InsertarCodigoVerificacion(long pCodKonectado, Modelo.SeguridadKonectado pSeguridad)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_Konectado int,
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.Int);
            cod_Konectado.Value = pCodKonectado;
            listaParametros.Add(cod_Konectado);

            //@CodigoVerificacion varchar,
            SqlParameter codigoVerificacion = new SqlParameter("@CodigoVerificacion", SqlDbType.Int);
            codigoVerificacion.Value = pSeguridad.CodigoVerificacion;
            listaParametros.Add(codigoVerificacion);


            //Insertar
            ejecutarSPScalar("[Transaccion].[spInsCodigoVerificacion]", Conexiones.CN, listaParametros);
            //Enviar Correo 

        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="pCodKonectado"></param>
        /// <returns></returns>
        public string ObtenerCodigoVerificacion(long pCodKonectado)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = pCodKonectado;
            parametros.Add(cod_Konectado);

            DataSet dsdDatosSeguridad = ejecutarConsultaOFuncion("SELECT [CodigoVerificacion], [FechaInsercion], [FechaVencimiento] FROM [Transaccion].[CodigosVerificaciones] WHERE [Cod_Konectado] = @Cod_Konectado",
                                                           parametros, "CodigoVerificacion", Conexiones.CN);
            Konecta.Modelo.SeguridadKonectado datosSeguridad = new Modelo.SeguridadKonectado();

            string codigoSeguridad = string.Empty;

            if (dsdDatosSeguridad.Tables["CodigoVerificacion"].Rows.Count > 0)
            {
                codigoSeguridad = dsdDatosSeguridad.Tables["CodigoVerificacion"].Rows[0]["Contrasenia"].ToString();
            }
            return codigoSeguridad;

        }

        /// <summary>
        /// @Autor: Ervin La Rosa
        /// @Fecha Creacion: 18-09-2015
        /// @Descripción: Verificar si numero de version coincide
        /// </summary>
        /// <param name="NumeroVersion"></param>
        /// <returns></returns>
        public int VerificarNumeroVersion(long NumeroVersion)
        {

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter VersionNumber = new SqlParameter("@versionInstalada", SqlDbType.Int);
            VersionNumber.Value = NumeroVersion;
            parametros.Add(VersionNumber);

            return ejecutarSPScalar("[Configuracion].[spValidarVersionCiudadKonecta]", Conexiones.CN, parametros);
        }


        #endregion Seguridad

        #region Patrones de Consumo

        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtener los patrones de consumos por un producto
        /// </summary>
        /// <param name="pFechaInicio"></param>
        /// <param name="pFechaFin"></param>
        /// <param name="pCodProducto"></param>
        /// <param name="pPeriodo"></param>
        /// <returns></returns>
        public DataSet ObtenerPatronesConsumoxProducto(DateTime pFechaInicio, DateTime pFechaFin, long pCodProducto, int pPeriodo)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            DataSet dsRoles = new DataSet();
            switch (pPeriodo)
            {
                case 1: break;
                case 2: break;
                case 3: break;
                case 4:
//                    dsRoles = ejecutarConsultaOFuncion(@"declare @fechaini as varchar(8)
//                            declare @fechafin as varchar(21)
//                            declare @idproducto as bigint
//                            set @fechaini  = '" + FechaInicio.ToString("yyyyMMdd") + @"'
//                            set @fechafin  = '" + FechaFin.ToString("yyyyMMdd") + @" 23:59:00.000'
//                            set @idproducto = " + Cod_Producto.ToString() + @"
//                            select pai.idpatron, Sum(case when pat.[1]is null then 0 else pat.[1] end )[1]
//                            , Sum(case when pat.[6]is null then 0 else pat.[6] end )[6]
//                            , Sum(case when pat.[11]is null then 0 else pat.[11] end )[11]
//                            , Sum(case when pat.[17]is null then 0 else pat.[17] end )[17]
//                            , Sum(case when pat.[25]is null then 0 else pat.[25] end )[25]
//                            , Sum(case when pat.[33]is null then 0 else pat.[33] end )[33]
//                            , Sum(case when pat.[40]is null then 0 else pat.[40] end )[40]
//                            , Sum(case when pat.[45]is null then 0 else pat.[45] end )[45]
//                            , Sum(case when pat.[49]is null then 0 else pat.[49] end )[49]
//                            , Sum(case when pat.[57]is null then 0 else pat.[57] end )[57]
//                            , Sum(case when pat.[61]is null then 0 else pat.[61] end )[61]
//                            , Sum(case when pat.[73]is null then 0 else pat.[73] end )[73]
//                            , Sum(case when pat.[86]is null then 0 else pat.[86] end )[86]
//                            , Sum(case when pat.[90]is null then 0 else pat.[90] end )[90]
//                            , Sum(case when pat.[98]is null then 0 else pat.[98] end )[98]
//                            , Sum(case when pat.[109]is null then 0 else pat.[109] end )[109]
//                            , Sum(case when pat.[113]is null then 0 else pat.[113] end )[113]
//                            , Sum(case when pat.[118]is null then 0 else pat.[118] end )[118]
//                            , Sum(case when pat.[123]is null then 0 else pat.[123] end )[123]
//                            , Sum(case when pat.[128]is null then 0 else pat.[128] end )[128]
//                            , Sum(case when pat.[134]is null then 0 else pat.[134] end )[134]
//                            , Sum(case when pat.[139]is null then 0 else pat.[139] end )[139]
//                            , Sum(case when pat.[147]is null then 0 else pat.[147] end )[147]
//                            , Sum(case when pat.[151]is null then 0 else pat.[151] end )[151]
//                            , Sum(case when pat.[160]is null then 0 else pat.[160] end )[160]
//                            , Sum(case when pat.[168]is null then 0 else pat.[168] end )[168]
//                            , Sum(case when pat.[190]is null then 0 else pat.[190] end )[190]
//                            , Sum(case when pat.[192]is null then 0 else pat.[192] end )[192]
//                            , Sum(case when pat.[194]is null then 0 else pat.[194] end )[194]
//                            , Sum(case when pat.[199]is null then 0 else pat.[199] end )[199]
//                            , Sum(case when pat.[206]is null then 0 else pat.[206] end )[206]
//                            , Sum(case when pat.[210]is null then 0 else pat.[210] end )[210]
//                            , Sum(case when pat.[212]is null then 0 else pat.[212] end )[212]
//                            , Sum(case when pat.[212]is null then 0 else pat.[212] end )[212],
//                            +Sum(case when pat.[1]is null then 0 else pat.[1] end )
//                            +Sum(case when pat.[6]is null then 0 else pat.[6] end )
//                            +Sum(case when pat.[11]is null then 0 else pat.[11] end )
//                            +Sum(case when pat.[17]is null then 0 else pat.[17] end )
//                            +Sum(case when pat.[25]is null then 0 else pat.[25] end )
//                            +Sum(case when pat.[33]is null then 0 else pat.[33] end )
//                            +Sum(case when pat.[40]is null then 0 else pat.[40] end )
//                            +Sum(case when pat.[45]is null then 0 else pat.[45] end )
//                            +Sum(case when pat.[49]is null then 0 else pat.[49] end )
//                            +Sum(case when pat.[57]is null then 0 else pat.[57] end )
//                            +Sum(case when pat.[61]is null then 0 else pat.[61] end )
//                            +Sum(case when pat.[73]is null then 0 else pat.[73] end )
//                            +Sum(case when pat.[86]is null then 0 else pat.[86] end )
//                            +Sum(case when pat.[90]is null then 0 else pat.[90] end )
//                            +Sum(case when pat.[98]is null then 0 else pat.[98] end )
//                            +Sum(case when pat.[109]is null then 0 else pat.[109] end )
//                            +Sum(case when pat.[113]is null then 0 else pat.[113] end )
//                            +Sum(case when pat.[118]is null then 0 else pat.[118] end )
//                            +Sum(case when pat.[123]is null then 0 else pat.[123] end )
//                            +Sum(case when pat.[128]is null then 0 else pat.[128] end )
//                            +Sum(case when pat.[134]is null then 0 else pat.[134] end )
//                            +Sum(case when pat.[139]is null then 0 else pat.[139] end )
//                            +Sum(case when pat.[147]is null then 0 else pat.[147] end )
//                            +Sum(case when pat.[151]is null then 0 else pat.[151] end )
//                            +Sum(case when pat.[160]is null then 0 else pat.[160] end )
//                            +Sum(case when pat.[168]is null then 0 else pat.[168] end )
//                            +Sum(case when pat.[190]is null then 0 else pat.[190] end )
//                            +Sum(case when pat.[192]is null then 0 else pat.[192] end )
//                            +Sum(case when pat.[194]is null then 0 else pat.[194] end )
//                            +Sum(case when pat.[199]is null then 0 else pat.[199] end )
//                            +Sum(case when pat.[206]is null then 0 else pat.[206] end )
//                            +Sum(case when pat.[210]is null then 0 else pat.[210] end )
//                            +Sum(case when pat.[212]is null then 0 else pat.[212] end )
//                            +Sum(case when pat.[212]is null then 0 else pat.[212] end )
//                             TOTALCONSUMOPATRON, COUNT(*) AS NPERSONAS
//                             from [patronesanioind] pai
//                            inner join patronesidxanio pa on pai.idpatron = pa.id
//                            inner join patronesanio pat on pat.idcliente = pai.idcliente
//                            where pai.idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
//                            and IdFecha between @fechaini and @fechafin) and pa.variables between 6 and 10
//                            and idpatron in (select idpatron from
//                            (select top 10 idpatron, count(*) as cantidad from [patronesanioind] pai
//                            inner join patronesidxanio pa on pai.idpatron = pa.id
//                            where idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
//                            and IdFecha between @fechaini and @fechafin) and pa.variables between 6 and 10
//                            group by idpatron
//                            order by 2 desc) tabla)
//                            group by pai.idpatron
//                            order by 2 desc", listaParametros, "PatronesConsumo", Conexiones.CN_DWH);
                    dsRoles = ejecutarConsultaOFuncion(@"
                            declare @fechaini as varchar(8)
                            declare @fechafin as varchar(21)
                            declare @idproducto as bigint
                            set @fechaini  = '" + pFechaInicio.ToString("yyyyMMdd") + @"'
                            set @fechafin  = '" + pFechaFin.ToString("yyyyMMdd") + @" 23:59:00.000'
                            set @idproducto = " + pCodProducto.ToString() + @"
select pai.idpatron, Sum(case when pat.[1]is null then 0 else pat.[1] end )[1]
, Sum(case when pat.[6]is null then 0 else pat.[6] end )[6]
, Sum(case when pat.[11]is null then 0 else pat.[11] end )[11]
, Sum(case when pat.[17]is null then 0 else pat.[17] end )[17]
, Sum(case when pat.[25]is null then 0 else pat.[25] end )[25]
, Sum(case when pat.[33]is null then 0 else pat.[33] end )[33]
, Sum(case when pat.[40]is null then 0 else pat.[40] end )[40]
, Sum(case when pat.[45]is null then 0 else pat.[45] end )[45]
, Sum(case when pat.[49]is null then 0 else pat.[49] end )[49]
, Sum(case when pat.[57]is null then 0 else pat.[57] end )[57]
, Sum(case when pat.[61]is null then 0 else pat.[61] end )[61]
, Sum(case when pat.[73]is null then 0 else pat.[73] end )[73]
, Sum(case when pat.[86]is null then 0 else pat.[86] end )[86]
, Sum(case when pat.[90]is null then 0 else pat.[90] end )[90]
, Sum(case when pat.[98]is null then 0 else pat.[98] end )[98]
, Sum(case when pat.[109]is null then 0 else pat.[109] end )[109]
, Sum(case when pat.[113]is null then 0 else pat.[113] end )[113]
, Sum(case when pat.[118]is null then 0 else pat.[118] end )[118]
, Sum(case when pat.[123]is null then 0 else pat.[123] end )[123]
, Sum(case when pat.[128]is null then 0 else pat.[128] end )[128]
, Sum(case when pat.[134]is null then 0 else pat.[134] end )[134]
, Sum(case when pat.[139]is null then 0 else pat.[139] end )[139]
, Sum(case when pat.[147]is null then 0 else pat.[147] end )[147]
, Sum(case when pat.[151]is null then 0 else pat.[151] end )[151]
, Sum(case when pat.[160]is null then 0 else pat.[160] end )[160]
, Sum(case when pat.[168]is null then 0 else pat.[168] end )[168]
, Sum(case when pat.[190]is null then 0 else pat.[190] end )[190]
, Sum(case when pat.[192]is null then 0 else pat.[192] end )[192]
, Sum(case when pat.[194]is null then 0 else pat.[194] end )[194]
, Sum(case when pat.[199]is null then 0 else pat.[199] end )[199]
, Sum(case when pat.[206]is null then 0 else pat.[206] end )[206]
, Sum(case when pat.[210]is null then 0 else pat.[210] end )[210]
, Sum(case when pat.[212]is null then 0 else pat.[212] end )[212]
, Sum(case when pat.[216]is null then 0 else pat.[216] end )[216]
, Sum(case when pat.[217]is null then 0 else pat.[217] end )[217]
, Sum(case when pat.[225]is null then 0 else pat.[225] end )[225],
Sum(case when pat.[1]is null then 0 else pat.[1] end )
+Sum(case when pat.[6]is null then 0 else pat.[6] end )
+Sum(case when pat.[11]is null then 0 else pat.[11] end )
+Sum(case when pat.[17]is null then 0 else pat.[17] end )
+Sum(case when pat.[25]is null then 0 else pat.[25] end )
+Sum(case when pat.[33]is null then 0 else pat.[33] end )
+Sum(case when pat.[40]is null then 0 else pat.[40] end )
+Sum(case when pat.[45]is null then 0 else pat.[45] end )
+Sum(case when pat.[49]is null then 0 else pat.[49] end )
+Sum(case when pat.[57]is null then 0 else pat.[57] end )
+Sum(case when pat.[61]is null then 0 else pat.[61] end )
+Sum(case when pat.[73]is null then 0 else pat.[73] end )
+Sum(case when pat.[86]is null then 0 else pat.[86] end )
+Sum(case when pat.[90]is null then 0 else pat.[90] end )
+Sum(case when pat.[98]is null then 0 else pat.[98] end )
+Sum(case when pat.[109]is null then 0 else pat.[109] end )
+Sum(case when pat.[113]is null then 0 else pat.[113] end )
+Sum(case when pat.[118]is null then 0 else pat.[118] end )
+Sum(case when pat.[123]is null then 0 else pat.[123] end )
+Sum(case when pat.[128]is null then 0 else pat.[128] end )
+Sum(case when pat.[134]is null then 0 else pat.[134] end )
+Sum(case when pat.[139]is null then 0 else pat.[139] end )
+Sum(case when pat.[147]is null then 0 else pat.[147] end )
+Sum(case when pat.[151]is null then 0 else pat.[151] end )
+Sum(case when pat.[160]is null then 0 else pat.[160] end )
+Sum(case when pat.[168]is null then 0 else pat.[168] end )
+Sum(case when pat.[190]is null then 0 else pat.[190] end )
+Sum(case when pat.[192]is null then 0 else pat.[192] end )
+Sum(case when pat.[194]is null then 0 else pat.[194] end )
+Sum(case when pat.[199]is null then 0 else pat.[199] end )
+Sum(case when pat.[206]is null then 0 else pat.[206] end )
+Sum(case when pat.[210]is null then 0 else pat.[210] end )
+Sum(case when pat.[212]is null then 0 else pat.[212] end )
+Sum(case when pat.[216]is null then 0 else pat.[216] end )
+Sum(case when pat.[217]is null then 0 else pat.[217] end )
+Sum(case when pat.[225]is null then 0 else pat.[225] end )
    TOTALCONSUMOPATRON, COUNT(*) AS NPERSONAS
    from patronesanioindtest pai
inner join patronesidxaniotest pa on pai.idpatron = pa.id
inner join patronesaniotest pat on pat.idcliente = pai.idcliente
where pai.idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
and IdFecha between @fechaini and @fechafin) and pa.variables between 6 and 10
and idpatron in (select idpatron from
(select top 10 idpatron, count(*) as cantidad from patronesanioindtest pai
inner join patronesidxaniotest pa on pai.idpatron = pa.id
where idcliente in (select distinct IdCliente from Konecta_DWH..FACT_Consumos where IdProducto = @idproducto
and IdFecha between @fechaini and @fechafin) and pa.variables between 6 and 10
group by idpatron
order by 2 desc) tabla)
group by pai.idpatron
order by 2 desc", listaParametros, "PatronesConsumo", Conexiones.CN_OLD);
                    break;
                default:
                    break;
            }


            dsRoles.Merge(ejecutarConsultaOFuncion(@"select cod_categoria, Des_Categoria, img from [Maestro.Categorias]
where Cod_CategoriaPadre is null", listaParametros, "categorias", Conexiones.CN_OLD));


            //foreach (DataColumn item in dsRoles.Tables[0].Columns)
            //{
            //    int posaux  = 0;
            //    Boolean bandera = int.TryParse(item.ColumnName, out posaux);
            //    if (bandera)
            //    {
            //        DataRow[] dr = dsRoles.Tables[1].Select("cod_categoria = " + item.ColumnName + "");
            //        if (dr.Length > 0)
            //        {
            //            item.ColumnName = dr[0][1].ToString();
            //        }
            //    }
            //}
            return dsRoles;
        }



        /// <summary>
        /// @Autor: 
        /// @Fecha Creacion: 
        /// @Descripción: Obtener los consumos para una marca distribuidora
        /// </summary>
        /// <param name="pIdMarcaDistribuidora"></param>
        /// <returns></returns>
        public DataSet ObtenerMarcasxDistribuidor(int pIdMarcaDistribuidora)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                ds = ejecutarConsultaOFuncion(string.Format(@"declare @iddistribuidorxmarca as int
                                                        set @iddistribuidorxmarca = {0}
                                                        select m.IdMarca, m.Descripcion from Konecta_DWH..[DIM_DistribuidorxMarcas] dxm
                                                        inner join Konecta_DWH..[DIM_Marcas] m on dxm.IdDistribuidorxMarca = m.IdDistribuidorxMarca
                                                        where dxm.[IdDistribuidorxMarca] = @iddistribuidorxmarca", pIdMarcaDistribuidora), sqlparam, "MarcaDistribuidora", Conexiones.CN_DWH);

               return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerProductosMarcasDistribuidoras(int pIdMarcaDistribuidora)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                ds = ejecutarConsultaOFuncion(string.Format(@"declare @iddistribuidorxmarca as int
                                                        set @iddistribuidorxmarca = {0}
                                                        select m.IdMarca, m.Descripcion from Konecta_DWH..[DIM_DistribuidorxMarcas] dxm
                                                        inner join Konecta_DWH..[DIM_Marcas] m on dxm.IdDistribuidorxMarca = m.IdDistribuidorxMarca
                                                        where dxm.[IdDistribuidorxMarca] = @iddistribuidorxmarca", pIdMarcaDistribuidora), sqlparam, "MarcaDistribuidora", Conexiones.CN_DWH);
                
                ds = ejecutarConsultaOFuncion(string.Format(@"declare @iddistribuidorxmarca as int
                                                        set @iddistribuidorxmarca = {0}
                                                        select p.IdProducto, p.Descripcion from Konecta_DWH..[DIM_DistribuidorxMarcas] dxm
                                                        inner join Konecta_DWH..[DIM_Marcas] m on dxm.IdDistribuidorxMarca = m.IdDistribuidorxMarca
                                                        inner join Konecta_DWH..DIM_Productos p on p.IdMarca = m.IdMarca
                                                        inner join temp_dbas..productos2013 tdbas on tdbas.idproducto = p.idproducto
                                                        where dxm.[IdDistribuidorxMarca] = @iddistribuidorxmarca", pIdMarcaDistribuidora), sqlparam, "ProductosMarcaDistribuidora", Conexiones.CN_DWH);
                
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerClienteMicrosegmentacion(string pCodCategorias)
        {
            //bool primero = false;
            try
            {
                string json = string.Empty;
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                string where = string.Empty;
                string camp = string.Empty;
                foreach (string item in pCodCategorias.Split(','))
                {
                    if (where == string.Empty)
                    {
                        where += " [" + item + "] > 0 ";
                        camp += " [" + item + "]  ";
                    }
                    else
                    {
                        where += " and [" + item + "] > 0 ";
                        camp += " , [" + item + "]  ";
                    }
                }
//                ds = ejecutarConsultaOFuncion(string.Format(@"select kd.[Nombres] as name, kd.NumeroDocumento as [group],  {0} from [patronesmes] p
//                                                                inner join Konecta_DWH..DIM_Clientes kd on p.idcliente = kd.IdCliente
//                                                                where {1} ", camp, where), sqlparam, "PersonasMicrosegmentacion", Conexiones.CN_DWH);
                ds = ejecutarConsultaOFuncion(string.Format(@"select kd.[Nombres] as name, kd.NumeroDocumento as [group],  {0} from patronesaniotest p
                                                                                inner join Konecta_DWH..DIM_Clientes kd on p.idcliente = kd.IdCliente
                                                                                where {1} ", camp, where), sqlparam, "PersonasMicrosegmentacion", Conexiones.CN_DWH);

                ds.Merge(ejecutarConsultaOFuncion(@"select cod_categoria, Des_Categoria, img from [Maestro.Categorias]
                where Cod_CategoriaPadre is null", sqlparam, "categorias", Conexiones.CN_DWH));

                foreach (DataColumn item in ds.Tables[0].Columns)
                {
                    int posaux = 0;
                    Boolean bandera = int.TryParse(item.ColumnName, out posaux);
                    if (bandera)
                    {
                        DataRow[] dr = ds.Tables[1].Select("cod_categoria = " + item.ColumnName + "");
                        if (dr.Length > 0)
                        {
                            item.ColumnName = dr[0][1].ToString();
                        }
                    }
                }
                //Boolean segundo = false;
                //foreach (DataRow item in ds.Tables[0].Rows)
                //{
                //    segundo = false;
                //    if (!primero)
                //    {
                //        json += "{";
                //        primero = true;
                //    }
                //    else
                //    {
                //        json += ",{";
                //    }
                //    foreach (DataColumn item1 in ds.Tables[0].Columns)
                //    {
                //        if (!segundo)
                //        {
                //            json += "'" + item1.ColumnName + "':'" + item[item1.ColumnName].ToString() + "'";
                //            segundo = true;
                //        }
                //        else
                //            json += ",'" + item1.ColumnName + "':'" + item[item1.ColumnName].ToString() + "'";
                //        //'name': 'Usuario1', 'group': 'Membresia 6', 'Edad': '24', 'Categoria 1': '1', 'Categoria 2': '271', 'Categoria 3': '25', 'Categoria 4': '45', 'Categoria 5': '94', 'Categoria 6': '0.7', 'Categoria 7': '3', 'Categoria 8': '173', 'Categoria 9': '0.98', 'Categoria 10': '4770', 'Categoria 11': '1004', 'Categoria 12': '0.8', 'Categoria 13': '28'
                //    }
                //    json += "}";
                //}
                //return json;
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerDetalleCategorias(int pCodcategoria, int pPeriodo, int pIdproducto, int pIdpatron)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                string tabla = string.Empty;
                string fechaini = string.Empty;
                string fechafin = string.Empty;
                switch (pPeriodo)
                {
                    case 1:
                        tabla = " patronesmesind ";
                        fechafin = "20131231";
                        fechaini = "20131201";
                        break;
                    case 2:
                        tabla = " patronestrimestreind ";
                        fechafin = "20131231";
                        fechaini = "20130901";
                        break;
                    case 3:
                        tabla = " patronessemestreind ";
                        fechafin = "20131231";
                        fechaini = "20130601";
                        break;
                    case 4:
                        tabla = " patronesanioindtest ";
                        fechafin = "20131231";
                        fechaini = "20130101";
                        break;
                }
                ds = ejecutarConsultaOFuncion(string.Format(@"select cat.Des_Categoria, sum(r.consumos) as consumos from resumenanio r 
                                                            inner join [Maestro.Categorias] cat on r.Cod_Categoria = cat.Cod_Categoria
                                                            where idcliente in
                                                            (select distinct idcliente from 
                                                            Konecta_DWH..FACT_Consumos fc where IdFecha between '{0}' and '{1} 23:59:00.000' and IdProducto = {2}
                                                            and IdCliente in (select idcliente from " + tabla + @" p
                                                            where idpatron = {3})) and r.Cod_Categoria in (select tab.codcategoria from fn_ObtenerCategoriasHijas ({4}) tab)
                                                            group by cat.Des_Categoria", fechaini, fechafin, pIdproducto, pIdpatron, pCodcategoria), sqlparam, "ProductosMarcaDistribuidora", Conexiones.CN_DWH);
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerPatrones(int pPeriodo, int pTop)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                string tabla = string.Empty;
                string fechaini = string.Empty;
                string fechafin = string.Empty;
                switch (pPeriodo)
                {
                    case 1:
                        tabla = " [patronesidxaniotest] ";
                        fechafin = "20131231";
                        fechaini = "20131201";
                        break;
                    case 2:
                        tabla = " [patronesidxaniotest] ";
                        fechafin = "20131231";
                        fechaini = "20130901";
                        break;
                    case 3:
                        tabla = " [patronesidxaniotest] ";
                        fechafin = "20131231";
                        fechaini = "20130601";
                        break;
                    case 4:
                        tabla = " [patronesidxaniotest] ";
                        fechafin = "20131231";
                        fechaini = "20130101";
                        break;
                }
                ds = ejecutarConsultaOFuncion(string.Format(@"select tabla.id
                                                            , Sum(case when tabla3.[1]is null then 0 else tabla3.[1] end )[1]
                                                            , Sum(case when tabla3.[6]is null then 0 else tabla3.[6] end )[6]
                                                            , Sum(case when tabla3.[11]is null then 0 else tabla3.[11] end )[11]
                                                            , Sum(case when tabla3.[17]is null then 0 else tabla3.[17] end )[17]
                                                            , Sum(case when tabla3.[25]is null then 0 else tabla3.[25] end )[25]
                                                            , Sum(case when tabla3.[33]is null then 0 else tabla3.[33] end )[33]
                                                            , Sum(case when tabla3.[40]is null then 0 else tabla3.[40] end )[40]
                                                            , Sum(case when tabla3.[45]is null then 0 else tabla3.[45] end )[45]
                                                            , Sum(case when tabla3.[49]is null then 0 else tabla3.[49] end )[49]
                                                            , Sum(case when tabla3.[57]is null then 0 else tabla3.[57] end )[57]
                                                            , Sum(case when tabla3.[61]is null then 0 else tabla3.[61] end )[61]
                                                            , Sum(case when tabla3.[73]is null then 0 else tabla3.[73] end )[73]
                                                            , Sum(case when tabla3.[86]is null then 0 else tabla3.[86] end )[86]
                                                            , Sum(case when tabla3.[90]is null then 0 else tabla3.[90] end )[90]
                                                            , Sum(case when tabla3.[98]is null then 0 else tabla3.[98] end )[98]
                                                            , Sum(case when tabla3.[109]is null then 0 else tabla3.[109] end )[109]
                                                            , Sum(case when tabla3.[113]is null then 0 else tabla3.[113] end )[113]
                                                            , Sum(case when tabla3.[118]is null then 0 else tabla3.[118] end )[118]
                                                            , Sum(case when tabla3.[123]is null then 0 else tabla3.[123] end )[123]
                                                            , Sum(case when tabla3.[128]is null then 0 else tabla3.[128] end )[128]
                                                            , Sum(case when tabla3.[134]is null then 0 else tabla3.[134] end )[134]
                                                            , Sum(case when tabla3.[139]is null then 0 else tabla3.[139] end )[139]
                                                            , Sum(case when tabla3.[147]is null then 0 else tabla3.[147] end )[147]
                                                            , Sum(case when tabla3.[151]is null then 0 else tabla3.[151] end )[151]
                                                            , Sum(case when tabla3.[160]is null then 0 else tabla3.[160] end )[160]
                                                            , Sum(case when tabla3.[168]is null then 0 else tabla3.[168] end )[168]
                                                            , Sum(case when tabla3.[190]is null then 0 else tabla3.[190] end )[190]
                                                            , Sum(case when tabla3.[192]is null then 0 else tabla3.[192] end )[192]
                                                            , Sum(case when tabla3.[194]is null then 0 else tabla3.[194] end )[194]
                                                            , Sum(case when tabla3.[199]is null then 0 else tabla3.[199] end )[199]
                                                            , Sum(case when tabla3.[206]is null then 0 else tabla3.[206] end )[206]
                                                            , Sum(case when tabla3.[210]is null then 0 else tabla3.[210] end )[210]
                                                            , Sum(case when tabla3.[212]is null then 0 else tabla3.[212] end )[212]
                                                            , Sum(case when tabla3.[216]is null then 0 else tabla3.[216] end )[216]
                                                            , Sum(case when tabla3.[217]is null then 0 else tabla3.[217] end )[217]
                                                            , Sum(case when tabla3.[225]is null then 0 else tabla3.[225] end )[225],
                                                            Sum(case when tabla3.[1]is null then 0 else tabla3.[1] end )
                                                            +Sum(case when tabla3.[6]is null then 0 else tabla3.[6] end )
                                                            +Sum(case when tabla3.[11]is null then 0 else tabla3.[11] end )
                                                            +Sum(case when tabla3.[17]is null then 0 else tabla3.[17] end )
                                                            +Sum(case when tabla3.[25]is null then 0 else tabla3.[25] end )
                                                            +Sum(case when tabla3.[33]is null then 0 else tabla3.[33] end )
                                                            +Sum(case when tabla3.[40]is null then 0 else tabla3.[40] end )
                                                            +Sum(case when tabla3.[45]is null then 0 else tabla3.[45] end )
                                                            +Sum(case when tabla3.[49]is null then 0 else tabla3.[49] end )
                                                            +Sum(case when tabla3.[57]is null then 0 else tabla3.[57] end )
                                                            +Sum(case when tabla3.[61]is null then 0 else tabla3.[61] end )
                                                            +Sum(case when tabla3.[73]is null then 0 else tabla3.[73] end )
                                                            +Sum(case when tabla3.[86]is null then 0 else tabla3.[86] end )
                                                            +Sum(case when tabla3.[90]is null then 0 else tabla3.[90] end )
                                                            +Sum(case when tabla3.[98]is null then 0 else tabla3.[98] end )
                                                            +Sum(case when tabla3.[109]is null then 0 else tabla3.[109] end )
                                                            +Sum(case when tabla3.[113]is null then 0 else tabla3.[113] end )
                                                            +Sum(case when tabla3.[118]is null then 0 else tabla3.[118] end )
                                                            +Sum(case when tabla3.[123]is null then 0 else tabla3.[123] end )
                                                            +Sum(case when tabla3.[128]is null then 0 else tabla3.[128] end )
                                                            +Sum(case when tabla3.[134]is null then 0 else tabla3.[134] end )
                                                            +Sum(case when tabla3.[139]is null then 0 else tabla3.[139] end )
                                                            +Sum(case when tabla3.[147]is null then 0 else tabla3.[147] end )
                                                            +Sum(case when tabla3.[151]is null then 0 else tabla3.[151] end )
                                                            +Sum(case when tabla3.[160]is null then 0 else tabla3.[160] end )
                                                            +Sum(case when tabla3.[168]is null then 0 else tabla3.[168] end )
                                                            +Sum(case when tabla3.[190]is null then 0 else tabla3.[190] end )
                                                            +Sum(case when tabla3.[192]is null then 0 else tabla3.[192] end )
                                                            +Sum(case when tabla3.[194]is null then 0 else tabla3.[194] end )
                                                            +Sum(case when tabla3.[199]is null then 0 else tabla3.[199] end )
                                                            +Sum(case when tabla3.[206]is null then 0 else tabla3.[206] end )
                                                            +Sum(case when tabla3.[210]is null then 0 else tabla3.[210] end )
                                                            +Sum(case when tabla3.[212]is null then 0 else tabla3.[212] end )
                                                            +Sum(case when tabla3.[216]is null then 0 else tabla3.[216] end )
                                                            +Sum(case when tabla3.[217]is null then 0 else tabla3.[217] end )
                                                            +Sum(case when tabla3.[225]is null then 0 else tabla3.[225] end ) as TOTALCONSUMOPATRON, count(*) as NPERSONAS
                                                            from (select top " + pTop+@" id from [dbo].[patronesidxaniotest]
                                                            where variables between 8 and 10
                                                            order by npersonas desc) tabla
                                                            inner join [patronesanioindtest] tabla2 on tabla.id = tabla2.idpatron
                                                            inner join [patronesaniotest] tabla3 on tabla3.idcliente = tabla2.idcliente
                                                            group by id 
                                                            order by NPERSONAS desc"), sqlparam, "Patrones", Conexiones.CN_OLD);
                
                ds.Merge(ejecutarConsultaOFuncion(@"select cod_categoria, Des_Categoria, img from [Maestro.Categorias]
                where Cod_CategoriaPadre is null", sqlparam, "categorias", Conexiones.CN_OLD));

                //foreach (DataColumn item in ds.Tables[0].Columns)
                //{
                //    int posaux = 0;
                //    Boolean bandera = int.TryParse(item.ColumnName, out posaux);
                //    if (bandera)
                //    {
                //        DataRow[] dr = ds.Tables[1].Select("cod_categoria = " + item.ColumnName + "");
                //        if (dr.Length > 0)
                //        {
                //            item.ColumnName = dr[0][1].ToString();
                //        }
                //    }
                //}

                return ds;
            }
            catch (Exception ex)
            {
                 throw new Exception(ex.Message);
            }
        }

        public DataSet ObtenerPatronesDetalleCategoria(int pCodcategoria, int pPeriodo, int pIdpatron)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlparam = new List<SqlParameter>();
                string tabla = string.Empty;
                string fechaini = string.Empty;
                string fechafin = string.Empty;
                switch (pPeriodo)
                {
                    case 1:
                        tabla = " patronesmesind ";
                        fechafin = "20131231";
                        fechaini = "20131201";
                        break;
                    case 2:
                        tabla = " patronestrimestreind ";
                        fechafin = "20131231";
                        fechaini = "20130901";
                        break;
                    case 3:
                        tabla = " patronessemestreind ";
                        fechafin = "20131231";
                        fechaini = "20130601";
                        break;
                    case 4:
                        tabla = " patronesanioindtest ";
                        fechafin = "20131231";
                        fechaini = "20130101";
                        break;
                }
//                ds = ejecutarConsultaOFuncion(string.Format(@"select cat.Des_Categoria, sum(r.consumos) as consumos from resumenanio r 
//                                                            inner join [Maestro.Categorias] cat on r.Cod_Categoria = cat.Cod_Categoria
//                                                            where idcliente in
//                                                            (select distinct idcliente from 
//                                                            Konecta_DWH..FACT_Consumos fc where IdFecha between '{0}' and '{1} 23:59:00.000' and IdProducto = {2}
//                                                            and IdCliente in (select idcliente from " + tabla + @" p
//                                                            where idpatron = {3})) and r.Cod_Categoria in (select tab.codcategoria from fn_ObtenerCategoriasHijas ({4}) tab)
//                                                            group by cat.Des_Categoria", fechaini, fechafin, idpatron, codcategoria), sqlparam, "ProductosMarcaDistribuidora", Conexiones.CN_DWH);
                ds = ejecutarConsultaOFuncion(string.Format(@"select cat.Des_Categoria, sum(r.consumos) as consumos from resumenaniotest r 
                                                            inner join [Maestro.Categorias] cat on r.Cod_Categoria = cat.Cod_Categoria
                                                            where idcliente in
                                                            (select idcliente from [patronesanioindtest] where idpatron ={0}) 
                                                            and r.Cod_Categoria in (select tab.codcategoria from fn_ObtenerCategoriasHijas ({1}) tab)
                                                            group by cat.Des_Categoria", pIdpatron, pCodcategoria), sqlparam, "productosmarcadistribuidora", Conexiones.CN_DWH);
                
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion


        #region ConfiguracionMaestros

        public void ActualizarDiccionarioCategoria(List<Modelo.Diccionario> pListaDiccionarioCategoria)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            foreach (var categoria in pListaDiccionarioCategoria)
            {
                listaParametros.Clear();

                //@Cod_CategoriaEmpresa
                SqlParameter cod_Empresa = new SqlParameter("@Cod_DiccionarioCategoria", SqlDbType.Int);
                cod_Empresa.Value = categoria.Codigo;
                listaParametros.Add(cod_Empresa);

                //@Cod_Konecta
                SqlParameter cod_Konecta = new SqlParameter("@Cod_CategoriaKonecta", SqlDbType.Int);
                cod_Konecta.Value = categoria.CodigoKonecta;
                listaParametros.Add(cod_Konecta);

                //Actualizar por maestro
                ejecutarSPScalar("[Transaccion].[spActCategoriaAConfigurada]", Conexiones.CN_Bandeja, listaParametros);
            }
        }

        public void ActualizarDiccionarioMarca(List<Modelo.Diccionario> pListaDiccionarioMarca)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            foreach (var marca in pListaDiccionarioMarca)
            {
                listaParametros.Clear();

                //@Cod_CategoriaEmpresa
                SqlParameter cod_Empresa = new SqlParameter("@Cod_DiccionarioMarca", SqlDbType.Int);
                cod_Empresa.Value = marca.Codigo;
                listaParametros.Add(cod_Empresa);

                //@Cod_Konecta
                SqlParameter cod_Konecta = new SqlParameter("@Cod_MarcaKonecta", SqlDbType.Int);
                cod_Konecta.Value = marca.CodigoKonecta;
                listaParametros.Add(cod_Konecta);

                //Actualizar por maestro
                ejecutarSPScalar("[Transaccion].[spActMarcaAConfigurada]", Conexiones.CN_Bandeja, listaParametros);
            }
        }

        public void ActualizarDiccionarioProductos(List<Modelo.Diccionario> pListaDiccionarioProductos)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            foreach (var producto in pListaDiccionarioProductos)
            {
                listaParametros.Clear();

                //@Cod_CategoriaEmpresa
                SqlParameter cod_Empresa = new SqlParameter("@Cod_DiccionarioProducto", SqlDbType.Int);
                cod_Empresa.Value = producto.Codigo;
                listaParametros.Add(cod_Empresa);

                //@Cod_Konecta
                SqlParameter cod_Konecta = new SqlParameter("@Cod_ProductoKonecta", SqlDbType.Int);
                cod_Konecta.Value = producto.CodigoKonecta;
                listaParametros.Add(cod_Konecta);

                //Actualizar por maestro
                ejecutarSPScalar("[Transaccion].[spActProductosADiccionario]", Conexiones.CN_Bandeja, listaParametros);
            }
        }

        public void ActualizarDiccionarioCiudades(List<Modelo.Diccionario> pListaDiccionarioCiudades)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            foreach (var producto in pListaDiccionarioCiudades)
            {
                listaParametros.Clear();

                //@Cod_CategoriaEmpresa
                SqlParameter cod_Empresa = new SqlParameter("@Cod_DiccionarioCiudad", SqlDbType.Int);
                cod_Empresa.Value = producto.Codigo;
                listaParametros.Add(cod_Empresa);

                //@Cod_Konecta
                SqlParameter cod_Konecta = new SqlParameter("@Cod_CiudadKonecta", SqlDbType.Int);
                cod_Konecta.Value = producto.CodigoKonecta;
                listaParametros.Add(cod_Konecta);

                //Actualizar por maestro
                ejecutarSPScalar("[Transaccion].[spActCiudadesAConfigurada]", Conexiones.CN_Bandeja, listaParametros);
            }
        }

        public void ActualizarDiccionarioPaises(List<Modelo.Diccionario> pListaDiccionarioPaises)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();
            foreach (var producto in pListaDiccionarioPaises)
            {
                listaParametros.Clear();

                //@Cod_CategoriaEmpresa
                SqlParameter cod_Empresa = new SqlParameter("@Cod_DiccionarioPais", SqlDbType.Int);
                cod_Empresa.Value = producto.Codigo;
                listaParametros.Add(cod_Empresa);

                //@Cod_Konecta
                SqlParameter cod_Konecta = new SqlParameter("@Cod_PaisKonecta", SqlDbType.Int);
                cod_Konecta.Value = producto.CodigoKonecta;
                listaParametros.Add(cod_Konecta);

                //Actualizar por maestro
                ejecutarSPScalar("[Transaccion].[spActPaisAConfigurada]", Conexiones.CN_Bandeja, listaParametros);
            }
        }

        public List<Modelo.Configuracion> ObtenerDiccionario()
        {
            string consulta = "SELECT [Cod_Maestro],[Des_Maestro],[NombreTabla]  FROM [Configuracion].[Maestros]";

            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            //EJECUTAR CONSULTA
            DataSet dsRoles = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "ConfiguracionMaestros", Conexiones.CN);
            List<Modelo.Configuracion> listaDiccionarios = new List<Modelo.Configuracion>();

            foreach (DataRow dr in dsRoles.Tables["ConfiguracionMaestros"].Rows)
            {
                Modelo.Configuracion diccionario = new Modelo.Configuracion();
                diccionario.Codigo = int.Parse(dr["Cod_Maestro"].ToString());
                diccionario.Descripcion = dr["Des_Maestro"].ToString();
                diccionario.NombreTabla = dr["NombreTabla"].ToString();
                listaDiccionarios.Add(diccionario);
            }
            return listaDiccionarios;
        }

        #endregion ConfiguracionMaestros
         

        #region Resumenes


        public List<Modelo.Beneficio> ObtenerBeneficiosActivosDelKonectado(long pCodKonectado, long pCodEmpresa)
        {
            Modelo.Beneficio ben = null;
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            konectado.Value = pCodKonectado;
            parametros.Add(konectado);

            SqlParameter empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            empresa.Value = pCodEmpresa;
            parametros.Add(empresa);


            string consulta = "select * from [Transaccion].[fnObtDatosBeneficiosActivosKonectado](@Cod_Konectado, @Cod_Empresa)";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosActivosKonectado", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosActivosKonectado"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>(),
                    Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                    Titulo = dr["Des_Beneficio"].ToString(),
                    TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = long.Parse(dr["Cod_TipoBeneficio"].ToString()), Descripcion = dr["Des_Beneficio"].ToString()},
                    Descripcion = dr["Des_Contenido"].ToString(),
                    Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()), Descripcion = dr["Des_Empresa"].ToString() },
                    Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_estatus"].ToString()) },
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString()),
                    FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString()),
                    FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime()),
                    MaximosIntentos = int.Parse(dr["MaximoIntentos"].ToString()),
                    KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString()),
                    MediosDifusion = ObtenerMediosDifusionBeneficio( long.Parse(dr["Cod_Beneficio"].ToString())),
                    
                };

                listaRet.Add(ben);

            }

            return listaRet;

        }

        public List<Modelo.TipoEntrada> ListarTipoEntrada()
        {
            Modelo.TipoEntrada Entrada = null;
            List<Modelo.TipoEntrada> ListaEntrada = new List<Modelo.TipoEntrada>();
            List<SqlParameter> parametros = new List<SqlParameter>();
            string consulta = "SELECT [codigo],[nombre] FROM  [Maestro].[TipoEntrada]";
            DataSet ds = ejecutarConsultaOFuncion(consulta, parametros, "TipoEntrada", Conexiones.CN);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                Entrada = new Modelo.TipoEntrada();
                {
                    Entrada.Codigo = Convert.ToInt32((dr["codigo"].ToString()));
                    Entrada.Descripcion = dr["nombre"].ToString();


                };

                ListaEntrada.Add(Entrada);
            }

            return ListaEntrada;

        }

        public int EliminarMedio(int CodigoMedio, int CodBeneficio)
        {
            string CadenaSQL = "DELETE FROM [Transaccion].[MedioDifusionBeneficio] WHERE Cod_MedioDifusion="+CodigoMedio +" AND Cod_Beneficio =" + CodBeneficio;
             List<SqlParameter> parametros = new List<SqlParameter>();
             var res = ejecutarEjecutarConsulta(CadenaSQL, parametros, Conexiones.CN);

             return Convert.ToInt32(res);

        }

        public List<Modelo.Beneficio> ObtenerBeneficiosFavoritosKonectado(long pCodKonectado, long pCodEmpresa)
        {

            Modelo.Beneficio ben = null;
            List<Modelo.Beneficio> listaRet = new List<Modelo.Beneficio>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            konectado.Value = pCodKonectado;
            parametros.Add(konectado);

            SqlParameter empresa = new SqlParameter("@Cod_Empresa", SqlDbType.Int);
            empresa.Value = pCodEmpresa;
            parametros.Add(empresa);


            string consulta = "select * from [Transaccion].[fnObtBeneficiosFavoritosKonectado](@Cod_Konectado, @Cod_Empresa)";

            DataSet dsRet = ejecutarConsultaOFuncion(consulta, parametros, "beneficiosFavoritosKonectado", Conexiones.CN);
            foreach (DataRow dr in dsRet.Tables["beneficiosFavoritosKonectado"].Rows)
            {
                ben = new Modelo.Beneficio()
                {
                    Beneficiados = new List<Modelo.Konectado>(),
                    Codigo = long.Parse(dr["Cod_Beneficio"].ToString()),
                    Titulo = dr["Des_Beneficio"].ToString(),
                    TipoBeneficio = new Modelo.TipoBeneficio() { Codigo = long.Parse(dr["Cod_TipoBeneficio"].ToString()), Descripcion = dr["Des_TipoBeneficio"].ToString() },
                    Descripcion = dr["Des_Beneficio"].ToString(),
                    Empresa = new Modelo.Empresa() { Codigo = long.Parse(dr["Cod_Empresa"].ToString()), Descripcion = dr["Des_Empresa"].ToString() },
                    Estatus = new Modelo.Estatus() { Codigo = long.Parse(dr["Cod_estatus"].ToString()) },
                    FechaInicio = DateTime.Parse(dr["FechaInicio"].ToString()),
                    FechaVencimiento = DateTime.Parse(dr["FechaVencimiento"].ToString()),
                    FechaCreacion = DateTime.Parse(dr["FechaCreacion"].ToString()),
                    FechaEvento = ((dr["FechaEvento"].ToString() != string.Empty) ? DateTime.Parse(dr["FechaEvento"].ToString()) : new DateTime()),
                    MaximosIntentos = int.Parse(dr["MaximosIntentos"].ToString()),
                    KonectsAdicionales = decimal.Parse(dr["CantidadKonects"].ToString()),
                    MediosDifusion = ObtenerMediosDifusionBeneficio(long.Parse(dr["Cod_Beneficio"].ToString()))
                };

                listaRet.Add(ben);

            }

            return listaRet;
        }

        public long InsertarBitacoraKonectado()
        {
            return 0;
        }


        public long InsertarInteresesKonectado()
        {
            return 0;
        }


        public long InsertarInvitacionesKonectado()
        {
            return 0;
        }

        #endregion Resumenes


        #region Correo

        public void EnviarCorreo (string pDestinatario, string pAsunto, string pContenidoHTML)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Destinatario varchar,
            SqlParameter recipients = new SqlParameter("@Destinatario", SqlDbType.VarChar);
            recipients.Value = pDestinatario;
            listaParametros.Add(recipients);

            //@Asunto nvarchar,
            SqlParameter subject = new SqlParameter("@Asunto", SqlDbType.NVarChar);
            subject.Value = pAsunto;
            listaParametros.Add(subject);

            //@Contenido nvarchar,
            SqlParameter body = new SqlParameter("@Contenido", SqlDbType.NVarChar);
            body.Value = pContenidoHTML;
            listaParametros.Add(body);


            //Insertar
            ejecutarSPScalar("[Configuracion].[spEnviarCorreo]", Conexiones.CN, listaParametros);
        } 

        #endregion Correo

        public int Id_amoEmpresa { get; set; }

        #region MDX


        /// <summary>
        /// 
        /// </summary>
        /// <param name="pCodigoMarca"></param>
        /// <param name="pFechaSemana"></param>
        /// <param name="consumos"></param>
        /// <returns></returns>
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca1Semana(int pCodigoMarca, string pFechaSemana, string pValorMedido)
        {
            
            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS ";
            queryMDX += " FROM [CuboOLAP_Konecta] WHERE ([DIM Productos].[Jerarquia x Marcas].[Marca].&[" + pCodigoMarca + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],";
            queryMDX += " [DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana + "],[Measures].[" + pValorMedido + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }

        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca2Semanas(int pCodigoMarca, string pFechaSemana1, string pFechaSemana2, string pValorMedido)
        {

            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS ";
            queryMDX += " FROM (SELECT ({[DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana1 + "],[DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana2 + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) ";
            queryMDX += " WHERE ([DIM Productos].[Jerarquia x Marcas].[Marca].&[" + pCodigoMarca + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[All],[Measures].[" + pValorMedido + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }

        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxMarca1Mes(int pCodigoMarca, string pFechaMes, string pValorMedido)
        {

            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  ";
            queryMDX += " FROM [CuboOLAP_Konecta] WHERE ([DIM Productos].[Jerarquia x Marcas].[Marca].&[" + pCodigoMarca + "]";
            queryMDX += ",[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[Month].&[" + pFechaMes + "],[DIM_Tiempo].[Year -  Week -  Date].[All],[Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS ";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }

        /*
        @Autor: Osmary
        @Versión:1
        @Fecha:28/10/2014
        @Descripcion:  Obtiene el consumo de los socios por horas en dos semanas
       */
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio1Semana(int pCodigoSocio, string pFechaSemana, string pValorMedido)
        {

            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  ";
            queryMDX += " FROM [CuboOLAP_Konecta] WHERE ([DIM Sucursales].[Empresa].&[" + pCodigoSocio + "],[DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana + "],";
            queryMDX += "[Measures].[" + pValorMedido + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS ";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }

        //Autor: Osmary
        //@Descripción: Obtiene el consumo de los socios por horas en dos semanas
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio2Semanas(int pCodigoSocio, string pFechaSemana1, string pFechaSemana2, string pValorMedido)
        {

            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";
            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS ";
            queryMDX += " FROM (SELECT ({[DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana1 + "],[DIM_Tiempo].[Year -  Week -  Date].[Week].&[" + pFechaSemana2 + "]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) ";;
            queryMDX += "WHERE ([DIM Sucursales].[Empresa].&[" + pCodigoSocio + "],[Measures].[" + pValorMedido + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS  ";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }


        //Autor: Osmary
        //@Descripción: Obtiene el consumo de los socios por horas en un mes
        public List<Modelo.Cons_UnidxDescripcion> ObtenerConsumoxHoraxSocio1Mes(int pCodigoSocio, string pFechaMes, string pValorMedido)
        {

            //List<string> lConsumos = new List<string>();
            //string QueryMDX = "SELECT NON EMPTY CrossJoin(Hierarchize({DrilldownLevel({[DIM Productos].[Id Distribuidorx Marca].[All]},,,INCLUDE_CALC_MEMBERS)}), Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)})) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS  FROM (SELECT ({[DIM Productos].[Id Distribuidorx Marca].&[" + Empresa + "]},{[DIM_Hora].[Horas].&[20], [DIM_Hora].[Horas].&[19], [DIM_Hora].[Horas].&[18], [DIM_Hora].[Horas].&[17], [DIM_Hora].[Horas].&[16], [DIM_Hora].[Horas].&[15], [DIM_Hora].[Horas].&[14], [DIM_Hora].[Horas].&[13], [DIM_Hora].[Horas].&[12], [DIM_Hora].[Horas].&[11], [DIM_Hora].[Horas].&[10], [DIM_Hora].[Horas].&[9]}) ON COLUMNS  FROM [CuboOLAP_Konecta]) WHERE ([DIM_Tiempo].[Year -  Half Year -  Quarter -  Month -  Date].[All],[Measures].[" + pValor + "]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            string queryMDX = "SELECT NON EMPTY Hierarchize({DrilldownLevel({[DIM_Hora].[Horas].[All]},,,INCLUDE_CALC_MEMBERS)}) DIMENSION PROPERTIES PARENT_UNIQUE_NAME,HIERARCHY_UNIQUE_NAME ON COLUMNS ";
            queryMDX += " FROM [CuboOLAP_Konecta] WHERE ([DIM Sucursales].[Empresa].&[" + pCodigoSocio + "],[DIM_Tiempo].[Year -  Trimester -  Month -  Date].[Month].&[" + pFechaMes + "],[DIM_Tiempo].[Year -  Week -  Date].[All],[Measures].[Consumos]) CELL PROPERTIES VALUE, FORMAT_STRING, LANGUAGE, BACK_COLOR, FORE_COLOR, FONT_FLAGS";

            List<Modelo.Cons_UnidxDescripcion> listaRet = ObtenerListaConsumosUnidades(queryMDX);

            return listaRet;

        }

        #endregion MDX

        #region Territorio
        /// <summary>
        /// Author: Joseph Hernandez
        /// Description: Obtiene los territorios disponibles o el territorio con el Id especificado
        /// </summary>
        /// <param name="pTerritorio"></param>
        /// <returns></returns>
        public List<Territorio> ObtenerTerritorios(int pTerritorio)
        {
                List<Territorio> Lista = new List<Territorio>();
                SqlConnection conexion = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand command = new SqlCommand("Maestro.spSelTerritorio", conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter { ParameterName = "@idterritorio", Value = pTerritorio });
                try
                {
                    SqlDataReader readerResult = command.ExecuteReader();

                    if (readerResult.HasRows)
                    {
                        while (readerResult.Read())
                        {
                            var Territorio = new Territorio();
                            Territorio.Codigo = readerResult.IsDBNull(0) == true ? 0 : readerResult.GetInt32(0);
                            Territorio.Descripcion = readerResult.IsDBNull(1) == true ? "" : readerResult.GetString(1);
                            Territorio.Activo = readerResult.IsDBNull(3) == true ? false : readerResult.GetBoolean(3);
                            Territorio.Pais = new Pais() { Codigo = readerResult.IsDBNull(4) ? 0 : readerResult.GetInt32(4), Descripcion = readerResult.IsDBNull(5) ? "":readerResult.GetString(5) };

                            Lista.Add(Territorio);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al intentar obtener territorios en Acceso a datos", ex);
                }
                finally
                {
                    conexion.Close();

                }
                return Lista;

        }
        public int InsertarTerritorio(Territorio pTerritorio)
        {
            try
            {
                int Codigo = 0;
                SqlConnection cn = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand[] command = new SqlCommand[2];

                command[0] = new SqlCommand("Maestro.spInsTerritorio", cn);
                command[0].CommandType = CommandType.StoredProcedure;

                command[0].Parameters.Add(new SqlParameter { ParameterName = "@Des_Territorio", Value = pTerritorio.Descripcion });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@IndActivo", Value = pTerritorio.Activo });

                var resultCodigo = command[0].ExecuteScalar();
                Codigo = Convert.ToInt32(resultCodigo);

                if(Codigo > 0)
                {
                    pTerritorio.Subdivisiones.ForEach(x => {
                        command[1] = new SqlCommand("Maestro.spInsSubdivisionTerritorialxTerritorio", cn);
                        command[1].CommandType = CommandType.StoredProcedure;

                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdTerritorio", Value = Codigo });
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubdivision", Value = x.Codigo });
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IndEstatus", Value = x.Konectada ? 1 : 0 });

                        command[1].ExecuteNonQuery();
                    });
                }
            
                return Codigo;
            }
            catch (Exception e)
            {

                throw new Exception("Error al intentar insertar territorio", e);
            }
         
   
        }

        public void ActualizarTerritorio(Territorio pTerritorio)
        {
            try
            {
                SqlConnection cn = cAccesoDatos.AbrirConexion(Conexiones.CN);
                SqlCommand[] command = new SqlCommand[3];

                command[0] = new SqlCommand("Maestro.spActTerritorio", cn);
                command[0].CommandType = CommandType.StoredProcedure;

                command[0].Parameters.Add(new SqlParameter { ParameterName = "@Des_Territorio", Value = pTerritorio.Descripcion });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@idterritorio", Value = pTerritorio.Codigo });
                command[0].Parameters.Add(new SqlParameter { ParameterName = "@IndActivo", Value = pTerritorio.Activo });

                command[0].ExecuteNonQuery();
                if(pTerritorio.Subdivisiones.Count > 0)
                pTerritorio.Subdivisiones.ForEach(x =>
                {
                    if (x.Id_xTerritorio == 0)
                    {
                        command[1] = new SqlCommand("Maestro.spInsSubdivisionTerritorialxTerritorio", cn);
                        command[1].CommandType = CommandType.StoredProcedure;

                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdTerritorio", Value = pTerritorio.Codigo });
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IdSubdivision", Value = x.Codigo });
                        command[1].Parameters.Add(new SqlParameter { ParameterName = "@IndEstatus", Value = x.Konectada });

                        command[1].ExecuteNonQuery();
                    }
                    else
                    {
                        if(x.Id_xTerritorio > 0)
                        {
                            command[2] = new SqlCommand("Maestro.spActsSubdivisionTerritorialxTerritorio", cn);
                            command[2].CommandType = CommandType.StoredProcedure;

                            command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdSubDivisonxTerritorial", Value = x.Id_xTerritorio });
                            command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdTerritorio", Value = pTerritorio.Codigo });
                            command[2].Parameters.Add(new SqlParameter { ParameterName = "@IdSubdivision", Value = x.Codigo });
                            command[2].Parameters.Add(new SqlParameter { ParameterName = "@IndEstatus", Value = x.Konectada ? 1:0});

                            command[2].ExecuteNonQuery();
                        }
                    }

                });
                
            }
            catch (Exception e)
            {

                throw new Exception("Error al intentar insertar territorio", e);
            }
        }
        #endregion



    }
}
