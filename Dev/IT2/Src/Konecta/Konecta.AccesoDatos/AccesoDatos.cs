using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Konecta.AccesoDatos
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class AccesoDatos : IAccesoDatos
    {
        public class Conexiones
        {
            public static string CN
            {
                get { return ConfigurationSettings.AppSettings["CN"]; }
            }

            public static string CN_EnviarCorreo
            {
                get { return ConfigurationSettings.AppSettings["CN_EnviarCorreo"]; }
            }
        }


        #region Konectado

        public Konecta.Modelo.Konectado ObtenerKonectado (int Cod_Konectado, string NumeroDocumento, string Correo)
        {


            string consulta = "SELECT [Cod_Konectado], [Cod_PaisOrigen], [Cod_CiudadResidencia], [Cod_Profesion] "
                              +", [Cod_Estatus], [EstadoCivil], [NumeroDocumento], [Nombres], [Apellidos], [FechaNacimiento]"
                              +", [Sexo], [TelefonoMovil], [NumeroHijos], [Correo], [Alias], [FechaIngreso], [Contrasenia]"
                              +", [PreguntaSecreta], [RespuestaSecreta], [FechaUltimaActualizacion]" +
                              " FROM [dbo].[Maestro.Konectados]" +
                              " WHERE 0=0";



            //LISTA DE PARÁMETROS
            List<SqlParameter> parametros = new List<SqlParameter>();


            if (Cod_Konectado != 0)
            {
                consulta += " AND Cod_Konectado = @Cod_Konectado";
                SqlParameter cod_Konectado = new SqlParameter();
                cod_Konectado.ParameterName = "@Cod_Konectado";
                cod_Konectado.Value = Cod_Konectado;
                parametros.Add(cod_Konectado);
            }

            if (Correo != null)
            {
                consulta += " AND Correo = @correo";
                SqlParameter correo = new SqlParameter();
                correo.ParameterName = "@correo";
                correo.Value = Correo;
                parametros.Add(correo);
            }

            if (NumeroDocumento != null)
            {
                consulta += " AND NumeroDocumento = @NumeroDocumento";
                SqlParameter numeroDocumento = new SqlParameter();
                numeroDocumento.ParameterName = "@NumeroDocumento";
                numeroDocumento.Value = NumeroDocumento;
                parametros.Add(numeroDocumento);
            }


            //EJECUTAR CONSULTA
            DataSet dsKonectado = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Konectado");

            
            //LLENAR INFORMACIÓN DEL KONECTADO
            Modelo.Konectado konectado = new Modelo.Konectado();

            if (dsKonectado.Tables["Konectado"].Rows.Count > 0)
            {
                konectado.Codigo = int.Parse(dsKonectado.Tables["Konectado"].Rows[0]["Cod_konectado"].ToString());
                konectado.NumeroDocumento = dsKonectado.Tables["Konectado"].Rows[0]["NumeroDocumento"].ToString();
                //Fecha de Ingreso
                if (dsKonectado.Tables["Konectado"].Rows[0]["FechaIngreso"] == System.DBNull.Value)
                    konectado.FechaIngreso = DateTime.MinValue;
                else
                    konectado.FechaIngreso = DateTime.Parse(dsKonectado.Tables["Konectado"].Rows[0]["FechaIngreso"].ToString());
                //Fecha de Nacimiento
                if (dsKonectado.Tables["Konectado"].Rows[0]["FechaNacimiento"] == System.DBNull.Value)
                    konectado.FechaNacimiento = DateTime.MinValue;
                else
                    konectado.FechaNacimiento = DateTime.Parse(dsKonectado.Tables["Konectado"].Rows[0]["FechaNacimiento"].ToString());
                //Datos Básicos
                konectado.NombreCompleto = dsKonectado.Tables["Konectado"].Rows[0]["Nombres"].ToString() + " " + dsKonectado.Tables["Konectado"].Rows[0]["Apellidos"].ToString() ;
                konectado.NombreUsuario = dsKonectado.Tables["Konectado"].Rows[0]["Alias"].ToString();
                konectado.NroHijos = int.Parse(dsKonectado.Tables["Konectado"].Rows[0]["NumeroHijos"].ToString());
                konectado.Sexo = char.Parse(dsKonectado.Tables["Konectado"].Rows[0]["Sexo"].ToString());
                konectado.Telefono = dsKonectado.Tables["Konectado"].Rows[0]["TelefonoMovil"].ToString();
                //Estado Civil
                konectado.EstadoCivil = new Modelo.EstadoCivil();
                konectado.EstadoCivil.Codigo = char.Parse(dsKonectado.Tables["Konectado"].Rows[0]["EstadoCivil"].ToString());
                //Estatus Konecta
                DataSet dsMaestro = ObtenerMaestro("Cod_Estatus", "Des_Estatus", "[Maestro.Estatus]", null);
                konectado.EstatusKonecta = new Modelo.CodigoDescripcion();
                konectado.EstatusKonecta.Codigo = int.Parse(dsMaestro.Tables["[Maestro.Estatus]"].Rows[0]["Cod_Estatus"].ToString());
                konectado.EstatusKonecta.Descripcion = dsMaestro.Tables["[Maestro.Estatus]"].Rows[0]["Des_Estatus"].ToString();
                //konectado.Profesion
                dsMaestro = ObtenerMaestro("Cod_Profesion", "Des_Profesion", "[Maestro.Profesiones]", null);
                konectado.EstatusKonecta = new Modelo.CodigoDescripcion();
                konectado.EstatusKonecta.Codigo = int.Parse(dsMaestro.Tables["[Maestro.Profesiones]"].Rows[0]["Cod_Profesion"].ToString());
                konectado.EstatusKonecta.Descripcion = dsMaestro.Tables["[Maestro.Profesiones]"].Rows[0]["Des_Profesion"].ToString();
                //konectado.OAUTHs
                konectado.OAUTHs = ObtenerRedesSocialesKonectado(konectado.Codigo);

            }

            return konectado;            
            
        }

        
        public Konecta.Modelo.Konectado ObtenerKonectadoID_OUATH(string ID_OAUTH)
        {


            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter iD_OAUTH = new SqlParameter();
            iD_OAUTH.ParameterName = "@ID_OAUTH";
            iD_OAUTH.Value = ID_OAUTH;
            parametros.Add(iD_OAUTH);


            //Ejecutar Consulta
            DataSet dsKonectado = ejecutarConsultaOFuncion("SELECT [Cod_Konectado], [ID_OAUTH], [RedSocial]  FROM [dbo].[Maestro.AutenticacionesRS] WHERE ID_OAUTH = @ID_OAUTH",
                                                           parametros, "AutenticacionesRS");

            Modelo.Konectado konectado = new Modelo.Konectado();

            if (dsKonectado.Tables["AutenticacionesRS"].Rows.Count > 0)
                konectado = ObtenerKonectado(int.Parse(dsKonectado.Tables["AutenticacionesRS"].Rows[0]["Cod_Konectado"].ToString()), null, null);

            return konectado;

        }

        public int InsertarKonectado(Modelo.Konectado Konectado)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_PaisOrigen int,
            SqlParameter cod_PaisOrigen = new SqlParameter("@Cod_PaisOrigen", SqlDbType.Int);
            cod_PaisOrigen.Value = Konectado.PaisOrigen.Codigo;
            listaParametros.Add(cod_PaisOrigen);

            //@Cod_CiudadResidencia int,
            SqlParameter od_CiudadResidencia = new SqlParameter("@Cod_CiudadResidencia", SqlDbType.Int);
            //OJO CAMBIAR CUANDO SE AGREGUE LA CLASE CIUDADES
            od_CiudadResidencia.Value = Konectado.PaisOrigen.Codigo;
            listaParametros.Add(od_CiudadResidencia);

            //@Cod_Profesion int,
            SqlParameter cod_Profesion = new SqlParameter("@Cod_Profesion", SqlDbType.Int);
            cod_Profesion.Value = Konectado.Profesion.Codigo;
            listaParametros.Add(cod_Profesion);

            //@Cod_EstadoCivil tinyint,
            SqlParameter cod_EstadoCivil = new SqlParameter("@Cod_EstadoCivil", SqlDbType.TinyInt);
            cod_EstadoCivil.Value = Konectado.EstadoCivil.Codigo;
            listaParametros.Add(cod_EstadoCivil);

            //@Cod_Estatus int,
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = Konectado.EstatusKonecta.Codigo;
            listaParametros.Add(cod_Estatus);

            //@NumeroDocumento varchar(20),
            SqlParameter numeroDocumento = new SqlParameter("@NumeroDocumento", SqlDbType.VarChar, 20);
            numeroDocumento.Direction = ParameterDirection.Input;
            numeroDocumento.Value = Konectado.NumeroDocumento;
            listaParametros.Add(numeroDocumento);

            //@Nombres varchar(50),
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar, 50);
            nombres.Direction = ParameterDirection.Input;
            nombres.Value = Konectado.NombreCompleto;
            listaParametros.Add(nombres);

            //@Alias varchar(50),
            SqlParameter alias = new SqlParameter("@Alias", SqlDbType.VarChar, 50);
            alias.Direction = ParameterDirection.Input;
            alias.Value = Konectado.NombreUsuario;
            listaParametros.Add(alias);

            //@TelefonoMovil varchar(15),
            SqlParameter telefonoMovil = new SqlParameter("@TelefonoMovil", SqlDbType.VarChar, 15);
            telefonoMovil.Direction = ParameterDirection.Input;
            telefonoMovil.Value = Konectado.Telefono;
            listaParametros.Add(telefonoMovil);

            //@Sexo char(1),
            SqlParameter sexo = new SqlParameter("@Sexo", SqlDbType.Char, 1);
            sexo.Direction = ParameterDirection.Input;
            sexo.Value = Konectado.Sexo;
            listaParametros.Add(sexo);


            //@Apellidos varchar(50),
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar, 50);
            apellidos.Direction = ParameterDirection.Input;
            apellidos.Value = Konectado.Apellidos;
            listaParametros.Add(apellidos);

            //@FechaNacimiento date,
            SqlParameter fechaNacimiento = new SqlParameter("@FechaNacimiento", SqlDbType.DateTime);
            fechaNacimiento.Direction = ParameterDirection.Input;
            fechaNacimiento.Value = Konectado.FechaNacimiento;
            listaParametros.Add(fechaNacimiento);

            //@FechaIngreso datetime,
            SqlParameter fechaIngreso = new SqlParameter("@FechaIngreso", SqlDbType.DateTime);
            fechaIngreso.Direction = ParameterDirection.Input;
            fechaIngreso.Value = Konectado.FechaIngreso;
            listaParametros.Add(fechaIngreso);

            //@NumeroHijos int,
            SqlParameter numeroHijos = new SqlParameter("@NumeroHijos", SqlDbType.Int);
            numeroHijos.Value = Konectado.NroHijos;
            listaParametros.Add(numeroHijos);
            
            //@Correo varchar(150),
            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar, 150);
            correo.Direction = ParameterDirection.Input;
            correo.Value = Konectado.Correo;
            listaParametros.Add(correo);

            //@Contrasenia varchar(100),
            SqlParameter contrasenia = new SqlParameter("@Contrasenia", SqlDbType.VarChar, 100);
            contrasenia.Direction = ParameterDirection.Input;
            contrasenia.Value = Konectado.DatosSeguridad.Contrasenia;
            listaParametros.Add(contrasenia);

            //@PreguntaSecreta varchar(150),
            SqlParameter preguntaSecreta = new SqlParameter("@PreguntaSecreta", SqlDbType.VarChar, 100);
            preguntaSecreta.Direction = ParameterDirection.Input;
            preguntaSecreta.Value = Konectado.DatosSeguridad.PreguntaSecreta;
            listaParametros.Add(preguntaSecreta);

            //@RespuestaSecreta varchar(100)
            SqlParameter respuestaSecreta = new SqlParameter("@RespuestaSecreta", SqlDbType.VarChar, 100);
            respuestaSecreta.Direction = ParameterDirection.Input;
            respuestaSecreta.Value = Konectado.DatosSeguridad.Respuesta;
            listaParametros.Add(respuestaSecreta);

            //Insertar
            Konectado.Codigo = ejecutarSPScalar("[Maestro.spInsertarKonectado]", Conexiones.CN, listaParametros);

            if (Konectado.OAUTHs.Count > 0)
            {
                
                foreach (Konecta.Modelo.AutenticacionRS rs in Konectado.OAUTHs)
                    InsertarRedSocialKonectado(Konectado.Codigo, rs);
            }

            return Konectado.Codigo;
        }

        

        public int ActualizarKonectado(Modelo.Konectado Konectado)
        {

            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_Konectado Bigint,
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.Int);
            cod_Konectado.Value = Konectado.Codigo;
            listaParametros.Add(cod_Konectado);
            
            //@Cod_PaisOrigen int,
            SqlParameter cod_PaisOrigen = new SqlParameter("@Cod_PaisOrigen", SqlDbType.Int);
            cod_PaisOrigen.Value = Konectado.PaisOrigen.Codigo;
            listaParametros.Add(cod_PaisOrigen);

            //@Cod_CiudadResidencia int,
            SqlParameter od_CiudadResidencia = new SqlParameter("@Cod_CiudadResidencia", SqlDbType.Int);
            //OJO CAMBIAR CUANDO SE AGREGUE LA CLASE CIUDADES
            od_CiudadResidencia.Value = Konectado.PaisOrigen.Codigo;
            listaParametros.Add(od_CiudadResidencia);

            //@Cod_Profesion int,
            SqlParameter cod_Profesion = new SqlParameter("@Cod_Profesion", SqlDbType.Int);
            cod_Profesion.Value = Konectado.Profesion.Codigo;
            listaParametros.Add(cod_Profesion);

            //@Cod_EstadoCivil tinyint,
            SqlParameter cod_EstadoCivil = new SqlParameter("@Cod_EstadoCivil", SqlDbType.TinyInt);
            cod_EstadoCivil.Value = Konectado.EstadoCivil.Codigo;
            listaParametros.Add(cod_EstadoCivil);

            //@Cod_Estatus int,
            SqlParameter cod_Estatus = new SqlParameter("@Cod_Estatus", SqlDbType.Int);
            cod_Estatus.Value = Konectado.EstatusKonecta.Codigo;
            listaParametros.Add(cod_Estatus);

            //@NumeroDocumento varchar(20),
            SqlParameter numeroDocumento = new SqlParameter("@NumeroDocumento", SqlDbType.VarChar, 20);
            numeroDocumento.Direction = ParameterDirection.Input;
            numeroDocumento.Value = Konectado.NumeroDocumento;
            listaParametros.Add(numeroDocumento);

            //@Nombres varchar(50),
            SqlParameter nombres = new SqlParameter("@Nombres", SqlDbType.VarChar, 50);
            nombres.Direction = ParameterDirection.Input;
            nombres.Value = Konectado.NombreCompleto;
            listaParametros.Add(nombres);

            //@Alias varchar(50),
            SqlParameter alias = new SqlParameter("@Alias", SqlDbType.VarChar, 50);
            alias.Direction = ParameterDirection.Input;
            alias.Value = Konectado.NombreUsuario;
            listaParametros.Add(alias);

            //@TelefonoMovil varchar(15),
            SqlParameter telefonoMovil = new SqlParameter("@TelefonoMovil", SqlDbType.VarChar, 15);
            telefonoMovil.Direction = ParameterDirection.Input;
            telefonoMovil.Value = Konectado.Telefono;
            listaParametros.Add(telefonoMovil);

            //@Sexo char(1),
            SqlParameter sexo = new SqlParameter("@Sexo", SqlDbType.Char, 1);
            sexo.Direction = ParameterDirection.Input;
            sexo.Value = Konectado.Sexo;
            listaParametros.Add(sexo);


            //@Apellidos varchar(50),
            SqlParameter apellidos = new SqlParameter("@Apellidos", SqlDbType.VarChar, 50);
            apellidos.Direction = ParameterDirection.Input;
            apellidos.Value = Konectado.Apellidos;
            listaParametros.Add(apellidos);

            //@FechaNacimiento date,
            SqlParameter fechaNacimiento = new SqlParameter("@FechaNacimiento", SqlDbType.DateTime);
            fechaNacimiento.Direction = ParameterDirection.Input;
            fechaNacimiento.Value = Konectado.FechaNacimiento;
            listaParametros.Add(fechaNacimiento);

            //@FechaIngreso datetime,
            SqlParameter fechaIngreso = new SqlParameter("@FechaIngreso", SqlDbType.DateTime);
            fechaIngreso.Direction = ParameterDirection.Input;
            fechaIngreso.Value = Konectado.FechaIngreso;
            listaParametros.Add(fechaIngreso);

            //@NumeroHijos int,
            SqlParameter numeroHijos = new SqlParameter("@NumeroHijos", SqlDbType.Int);
            numeroHijos.Value = Konectado.NroHijos;
            listaParametros.Add(numeroHijos);

            //@Correo varchar(150),
            SqlParameter correo = new SqlParameter("@Correo", SqlDbType.VarChar, 150);
            correo.Direction = ParameterDirection.Input;
            correo.Value = Konectado.Correo;
            listaParametros.Add(correo);

            //@Contrasenia varchar(100),
            SqlParameter contrasenia = new SqlParameter("@Contrasenia", SqlDbType.VarChar, 100);
            contrasenia.Direction = ParameterDirection.Input;
            contrasenia.Value = Konectado.DatosSeguridad.Contrasenia;
            listaParametros.Add(contrasenia);

            //@PreguntaSecreta varchar(150),
            SqlParameter preguntaSecreta = new SqlParameter("@PreguntaSecreta", SqlDbType.VarChar, 100);
            preguntaSecreta.Direction = ParameterDirection.Input;
            preguntaSecreta.Value = Konectado.DatosSeguridad.PreguntaSecreta;
            listaParametros.Add(preguntaSecreta);

            //@RespuestaSecreta varchar(100)
            SqlParameter respuestaSecreta = new SqlParameter("@RespuestaSecreta", SqlDbType.VarChar, 100);
            respuestaSecreta.Direction = ParameterDirection.Input;
            respuestaSecreta.Value = Konectado.DatosSeguridad.Respuesta;
            listaParametros.Add(respuestaSecreta);



            return ejecutarSPScalar("[Maestro.spActualizaKonectado]", Conexiones.CN, listaParametros);
        }

        public string InsertarConfirmacionesKonectados(int Cod_Konectado, Modelo.Confirmacion Confirmacion)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = Cod_Konectado;
            parametros.Add(cod_Konectado);


            //DECLARE @Accion tinyint
            SqlParameter accion = new SqlParameter();
            accion.ParameterName = "@Accion";
            accion.Value = Confirmacion.Accion;
            parametros.Add(accion);

            //DECLARE @FechaRegistro datetime
            SqlParameter fechaRegistro = new SqlParameter();
            fechaRegistro.ParameterName = "@FechaRegistro";
            fechaRegistro.Value = Confirmacion.FechaRegistro;
            parametros.Add(fechaRegistro);

            //DECLARE @FechaVencimiento datetime
            SqlParameter fechaVencimiento = new SqlParameter();
            fechaVencimiento.ParameterName = "@FechaVencimiento";
            fechaVencimiento.Value = Confirmacion.FechaVencimiento;
            parametros.Add(fechaVencimiento);

            //DECLARE @Cod_RowID uniqueidentifier
            SqlParameter cod_RowID = new SqlParameter();
            cod_RowID.ParameterName = "@Cod_RowID";
            cod_RowID.Value = Confirmacion.RowID;
            cod_RowID.Direction = ParameterDirection.Output;
            parametros.Add(cod_RowID);

            ejecutarSPScalar("Maestro.SpInsertarConfirmacionesKonectados", Conexiones.CN_EnviarCorreo, parametros);

            if (cod_RowID != null)
                return cod_RowID.Value.ToString();

            return string.Empty;
        }


        public void EnviarCorreoAfiliacion(string HTML, string correoKonectado)
        {

            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();


    //            @profile_name = 'Norkut',
            SqlParameter profile_name = new SqlParameter();
            profile_name.ParameterName = "@profile_name";
            profile_name.Value = "Norkut";
            parametros.Add(profile_name);


    //@recipients = 'ofiguera@norkut.com.ve', 
            SqlParameter recipients = new SqlParameter();
            recipients.ParameterName = "@recipients";
            recipients.Value = correoKonectado;
            parametros.Add(recipients);


    //@subject = 'Conect@...' ,
            SqlParameter subject = new SqlParameter();
            subject.ParameterName = "@subject";
            subject.Value = "Konect@";
            parametros.Add(subject);




    //@body = 'EMAIL DE PRUEBA',--@tableHTML,
            SqlParameter body = new SqlParameter();
            body.ParameterName = "@body";
            body.Value = HTML;
            parametros.Add(body);

    //@body_format = 'TEXT' ;
            SqlParameter body_format = new SqlParameter();
            body_format.ParameterName = "@body_format";
            body_format.Value = "HTML";
            parametros.Add(body_format);




            ejecutarSPScalar("sp_send_dbmail", Conexiones.CN_EnviarCorreo, parametros);


        }

        public Modelo.Beneficio ObtenerBeneficiosKonectado(int Cod_Konectado, int Cod_Empresa)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            //Parámetro @Cod_Konectado
            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = Cod_Konectado;
            parametros.Add(cod_Konectado);


            //Empresa donde se va a promocionar el Beneficio
            SqlParameter cod_Empresa = new SqlParameter();
            cod_Empresa.ParameterName = "@Cod_Empresa";
            cod_Empresa.Value = Cod_Empresa;
            parametros.Add(cod_Empresa);


            string consulta = "SELECT [Cod_BeneficioKonectado], [Des_Empresa], [Des_Contenido], [Des_Beneficio], [FechaVencimiento], [CantidadKonects]  "
                              +" FROM [dbo].[Transaccion.fnBeneficiosActivosKonectado]";

            //EJECUTAR CONSULTA
            DataSet dsKonectado = ejecutarConsultaOFuncion(consulta,
                                                           parametros, "Beneficios");


            //LLENAR INFORMACIÓN DEL KONECTADO
            Modelo.Beneficio BeneficiosKonectado = new Modelo.Beneficio();

            if (dsKonectado.Tables["Beneficios"].Rows.Count > 0)
            {
                BeneficiosKonectado.Descripcion = dsKonectado.Tables["Konectado"].Rows[0]["NumeroDocumento"].ToString();
                BeneficiosKonectado.Contenido = new 
            }



            return new Modelo.Beneficio();




        }


        public void AplicarBeneficioKonectado(int Cod_BeneficioKonectado)
        {

        }

        public void ActualizarBeneficioKonectado(int Cod_BeneficioKonectado, int Cod_Estatus)
        { }
        


        #endregion Konectado

        /// <summary>
        /// Funciona con el metodo generico
        /// </summary>
        /// <param name="codEstatus"></param>
        /// <returns></returns>
        #region Maestros
        public Modelo.Estatus ObtenerEstatusByID(int codEstatus)
        {
            Modelo.Estatus estReturn = null;
            estReturn = DataMap.GetEntityFromIdentity<Modelo.Estatus>(codEstatus);
            return estReturn;
        }
        #endregion

        #region Redes Sociales


        private List<Modelo.AutenticacionRS> ObtenerRedesSocialesKonectado(long Cod_Konectado)
        {
            //Lista de Parametros
            List<SqlParameter> parametros = new List<SqlParameter>();

            SqlParameter cod_Konectado = new SqlParameter();
            cod_Konectado.ParameterName = "@Cod_Konectado";
            cod_Konectado.Value = Cod_Konectado;
            parametros.Add(cod_Konectado);


            //Ejecutar Consulta
            DataSet dsAutenticaciones = ejecutarConsultaOFuncion("SELECT [Cod_Konectado], [ID_OAUTH], [RedSocial]  FROM [dbo].[Maestro.AutenticacionesRS] WHERE Cod_Konectado = @Cod_Konectado",
                                                           parametros, "AutenticacionesRS");

            
            List<Modelo.AutenticacionRS> ListaAutenticaciones = new List<Modelo.AutenticacionRS>();

            foreach (DataRow dr in dsAutenticaciones.Tables[0].Rows)
            {
                Modelo.AutenticacionRS autenticacion = new Modelo.AutenticacionRS();
                autenticacion.ID_OAUTH = dsAutenticaciones.Tables["AutenticacionesRS"].Rows[0]["ID_OAUTH"].ToString();
                autenticacion.RedSocial = dsAutenticaciones.Tables["AutenticacionesRS"].Rows[0]["RedSocial"].ToString();
                ListaAutenticaciones.Add(autenticacion);
            }

            return ListaAutenticaciones;
        }


        private void InsertarRedSocialKonectado(int Cod_Konectado, Modelo.AutenticacionRS rs)
        {
            List<SqlParameter> listaParametros = new List<SqlParameter>();

            //@Cod_PaisOrigen int,
            SqlParameter cod_Konectado = new SqlParameter("@Cod_Konectado", SqlDbType.BigInt);
            cod_Konectado.Value = Cod_Konectado;
            listaParametros.Add(cod_Konectado);

            //@Nombres varchar(50),
            SqlParameter iD_OAUTH = new SqlParameter("@ID_OAUTH", SqlDbType.VarChar, 50);
            iD_OAUTH.Direction = ParameterDirection.Input;
            iD_OAUTH.Value = rs.ID_OAUTH;
            listaParametros.Add(iD_OAUTH);

            //@Alias varchar(50),
            SqlParameter redSocial = new SqlParameter("@RedSocial", SqlDbType.VarChar, 50);
            redSocial.Direction = ParameterDirection.Input;
            redSocial.Value = rs.RedSocial;
            listaParametros.Add(redSocial);

            ejecutarSPScalar("[Maestro.spInsertarAutenticacioRS]", Conexiones.CN, listaParametros);
        }

        #endregion Redes Sociales


        #region Beneficios
        #endregion Beneficios

        #region Generales

        public DataSet ObtenerMaestro(string NombreCodigo, string NombreDescripcion, string NombreTabla, string Condicion)
        {

            string consulta = "SELECT " + NombreCodigo + ", " + NombreDescripcion  + " FROM " + NombreTabla; 
            if (Condicion != null)
                consulta += " WHERE " + Condicion;
            
            //Ejecutar Consulta
            DataSet dsMaestro = ejecutarConsultaOFuncion(consulta,
                                                           new List<SqlParameter>(), NombreTabla);

            return dsMaestro;
        }

        /// <summary>
        /// EJECUTAR FUNCIONES O CONSULTAS QUE DEVUELVAN UN DATASET
        /// </summary>
        /// <param name="Consulta"></param>
        /// <param name="Conexion"></param>
        /// <param name="Parametros"></param>
        /// <param name="NombreTablaDS"></param>
        /// <returns></returns>
        public DataSet ejecutarConsultaOFuncion(string Consulta, List<SqlParameter> Parametros, string NombreTablaDS)
        {
            SqlConnection conexion = new SqlConnection(Conexiones.CN);
            SqlCommand consultarCMD = new SqlCommand(Consulta, conexion);


            foreach (SqlParameter parametro in Parametros)
            {
                consultarCMD.Parameters.Add(parametro);
            }

            SqlDataAdapter consultarADP = new SqlDataAdapter(consultarCMD);
            DataSet ds = new DataSet();
            consultarADP.Fill(ds, NombreTablaDS);

            consultarCMD.Dispose();
            consultarADP.Dispose();
            return ds;
        }


        /// <summary>
        /// EJECUTAR SP CON EXECUTENONQUERY
        /// </summary>
        /// <param name="NombreSP"></param>
        /// <param name="Conexion"></param>
        /// <param name="Parametros"></param>
        /// <returns></returns>
        private int ejecutarSPScalar(string NombreSP, string Conexion, List<SqlParameter> Parametros)
        {


            SqlConnection conexion = new SqlConnection(Conexion);
            SqlCommand command = new SqlCommand(NombreSP, conexion);
            command.CommandType = CommandType.StoredProcedure;

            foreach (SqlParameter parametro in Parametros)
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
    }



}
