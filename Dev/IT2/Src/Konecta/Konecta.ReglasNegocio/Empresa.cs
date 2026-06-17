using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public partial class LogicaNegocio : ILogicaNegocio
    {
        public List<Modelo.Sucursal> ObtenerSucursalesEmpresa(int codEmpresa)
        {
            List<Modelo.Sucursal> lEmp = null;
            lEmp = AD.ObtenerSucursalesEmpresa(codEmpresa);
            return lEmp;
        }

        public List<Modelo.PerfilAliado> ObtenerServicios(long pCodServicio, long pIdTerritorio = 0)
        {
            //NOTA: ObtenerAliadosxCategoria no rellena todos los campos de la clase Modelo.PerfilAliado
            if (pCodServicio >= 0)
            {
                try 
                {
                    return AD.ObtenerServicios(pCodServicio, pIdTerritorio);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                
            }
            else
            {
                throw new Exception("Codigo de Servicio Incorrecto");
            }
        }
        public List<Modelo.PublicidadAliado> ObtenerPublicidadAliados(long pCodEmpresa, long pIdTerritorio)
        {
            if (pCodEmpresa >= 0)
            {
                try
                {
                    return AD.ObtenerPublicidadAliado(pCodEmpresa, pIdTerritorio);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                throw new Exception("Codigo de Empresa Incorrecto");
            }
            
        }
        public List<Modelo.PerfilAliado> ObtenerPerfilAliado(long pCodEmpresa)
        {
            if (pCodEmpresa >= 0){
                List<Modelo.PerfilAliado> lPerfiles = AD.ObtenerPerfilAliado(pCodEmpresa);
                if (lPerfiles != null && lPerfiles.Count > 0)
                {
                    return lPerfiles;
                }
                else
                {
                    return new List<Modelo.PerfilAliado>();
                }
                
            }
            else
            {
                throw new Exception("Codigo de Empresa Incorrecto");
            }
        }
        public void ActualizarMostrarPublicidad(long pCodEmpresa, bool pMostrarPublicidad)
        {
            try
            {
                //como un booleano puede ser nulo?
                if ((pCodEmpresa >= 0) && (pMostrarPublicidad != null))
                {
                    AD.ActualizarEstatusPublicidadAliado(pCodEmpresa, pMostrarPublicidad);
                }
                else
                {
                    throw new Exception("Datos incorrectos");
                }
            }
            catch (Exception ex)
            {
                throw new Exception (ex.Message);
            }
        }
        public long InsertarServicio(Modelo.PerfilAliado pServicio)
        {
            if (pServicio.Nombre == null || pServicio.Nombre == String.Empty)
                throw new Exception("Debe especificar el nombre del servicio");

            if (pServicio.InformacionContacto.Telefonos.First() == null || pServicio.InformacionContacto.Telefonos.First() == String.Empty || pServicio.InformacionContacto.Telefonos.Count > 1)
                throw new Exception("El Servicio debe contener un numero de telefono");

            if (pServicio.Direccion == null || pServicio.Direccion == String.Empty)
                throw new Exception("Debe especificar una direccion");

            if (pServicio.Descripcion == null || pServicio.Descripcion == String.Empty)
                throw new Exception("Debe especificar una descripcion");

            if (pServicio.Categoria < 0)
                throw new Exception("Codigo categoria incorrecto");

            try
            {
                return AD.InsertarServicio(pServicio);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public bool ActualizarServicio(Modelo.PerfilAliado pServicio)
        {
            if (pServicio.Codigo <= 0)
                throw new Exception("Debe especificar el codigo del servicio");

            if (pServicio.Nombre == null || pServicio.Nombre == String.Empty)
                throw new Exception("Debe especificar el nombre del servicio");

            if (pServicio.InformacionContacto.Telefonos.First() == null || pServicio.InformacionContacto.Telefonos.First() == String.Empty || pServicio.InformacionContacto.Telefonos.Count > 1)
                throw new Exception("El Servicio debe contener un numero de telefono");

            if (pServicio.Direccion == null || pServicio.Direccion == String.Empty)
                throw new Exception("Debe especificar una direccion");

            if (pServicio.Descripcion == null || pServicio.Descripcion == String.Empty)
                throw new Exception("Debe especificar una descripcion");

            if (pServicio.Categoria < 0)
                throw new Exception("Codigo categoria incorrecto");

            try
            {
                return (AD.AcutalizarServicio(pServicio) >= 1);
                //return (AD.AcutalizarServicio(pServicio) >= 1);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public long InsertarImagen(byte[] pImagen)
        {
            try
            {
                return AD.InsertarImagen(pImagen);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        public long EliminarSucursal(int pCodSuc)
        {

            try
            {
                return AD.EliminarSucursal(pCodSuc);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        
        
        }

        public long ActualizarPerfilAliado(Modelo.Empresa pEmpresa)
        {
            try
            {
                return AD.ActualizarPerfilAliado(pEmpresa);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }

        public long EliminarPerfilEmpresa(int pCodEmpresa)
        {

            try
            {
                return AD.EliminarPerfilEmpresa(pCodEmpresa);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Modelo.Sucursal> VerificarSucPerfilAliado(int pCodEmpresa, List<Modelo.Sucursal> ListSucursal)
        {
            try
            {
                return AD.VerificarSucPerfilAliado(pCodEmpresa, ListSucursal);
            }
            catch (Exception ex) 
            {
                
                throw ex;
            }
        }
    }
}
