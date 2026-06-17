using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Konecta.ReglasNegocio;
using Konecta.Mercadeo.Helpers;

namespace Konecta.Empresas.Helpers
{
    public class ProveedorAcciones:ProveedoresRoles
    {

        //private ReglasNegocio.LogicaNegocio svL = new ReglasNegocio.LogicaNegocio();
        ///*  public bool AccionesUsuario(string username, string accion, string rolename)
        //  {
        //      //IsUserInRole(username, rolename);
        //      //Modelo.Usuario UsuarioA = 
        //      return false;
        //  }*/
        //public void CrearAccion(string AccionNombre)
        //{
        //    Modelo.Acciones NAccion = new Modelo.Acciones();
        //    NAccion.Descripcion = AccionNombre;

        //    if (AccionExist(NAccion.Descripcion))
        //    {
        //        throw new Exception("Nombre de Acción ya existe");
        //    }

        //    svL.InsertarAccion(NAccion);

        //}

        //public bool AsignarAccionRol(string rolecode, string AccionName)
        //{
        //    bool comp;
        //    Modelo.Rol Rol = svL.ObtenerRolPorCodigo(Convert.ToInt16(rolecode));
        //    List<Modelo.Acciones> Acciones =svL.ObtenerAcciones();
        //    Modelo.Acciones AccionR = new Modelo.Acciones();
        //    foreach(var accion in Acciones){
        //        if(accion.Descripcion.Equals(AccionName)){
        //            AccionR = accion;
        //        }
        //        else
        //        {
        //            throw new Exception("La acción ingresada no se encuentra");
        //        }
        //    }
        //    comp = svL.AsignarAccionARol(AccionR, Rol);
        //    return comp;
        //}//devuelbe un valor true en el caso de que haya resultado con exito la operación.

        //public string[] ObtenerAccionesDeUnRol(string codrol) {

        //    List<string> roles = GetAllRoles().ToList<string>();
           
        //    foreach(string role in roles){
                
        //        if (role.Equals(codrol))
        //        {
        //            List<Modelo.Acciones> accion = svL.ObtenerAcciones(Convert.ToInt16(codrol));
        //            List<string> acciones = new List<string>();
        //            foreach(var codAccion in accion){
        //            acciones.Add(codAccion.Codigo.ToString());
        //            return acciones.ToArray<string>();
        //            }
                   
        //        }
        //        else {
        //            throw new Exception("El rol ingresado no existe"); 
        //        }
                    
        //    }
        //    return null;
        //}

        //public bool AccionEnelRol(string rolename, string codAccion){
        //    Modelo.Rol Roles = svL.ObtenerRolPorCodigo(Convert.ToInt16(rolename));
        //    List<Modelo.Acciones> lacciones = svL.ObtenerAcciones(Convert.ToInt16(Roles.Codigo));
        //    foreach(var cod in lacciones){
        //        if (cod.Codigo.Equals(codAccion))
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        //public bool AccionExist(string acciondescrip)
        //{
       
        //    List<Modelo.Acciones> lAcciones = svL.ObtenerAcciones();
        //    foreach (Modelo.Acciones accion in lAcciones)
        //    {
        //        if (accion.Descripcion.Equals(acciondescrip))
        //        {
        //            return true;
        //        }
        //    }
        //    return false; 
        


        ///***
        ///
        // private ReglasNegocio.LogicaNegocio svU = new ReglasNegocio.LogicaNegocio();

        // public override bool IsUserInRole(string codusuario, string nombrerol)
        // {
        //    Modelo.Usuario UsuarioRol =  svU.ObtenerUsuarioOperador(Convert.ToInt64(codusuario));
        //    UsuarioRol.Roles = svU.ObtenerRolesUsuario(Convert.ToInt16(UsuarioRol.Codigo));

        //     foreach(var comp in UsuarioRol.Roles){
        //         comp.ListaAcciones = svU.ObtenerAcciones(Convert.ToInt16(comp.Codigo));

        //         foreach(var acc in comp.ListaAcciones){
        //         if (acc.Descripcion.Equals(nombrerol))
        //         {
        //             return true;
        //         }

        //            }
        //     }

        //     return false;
        // }//comprueba si un usuario posee un tipo de rol. 
        // public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        // {
        //     foreach (string username in usernames)
        //     {
        //         if (username == null || username == "")
        //             throw new Exception("Nombre de usuario vacío o nulo");

        //         foreach (string rolename in roleNames)
        //         {
        //             if (IsUserInRole(username, rolename))
        //                 throw new Exception("Este usuario ya posee este rol");
        //         }
        //     }
        //     foreach (string username in usernames)
        //     {
        //         foreach (string rolename in roleNames)
        //         {
        //             Modelo.Usuario UsuarioRol = svU.ObtenerUsuarioOperador(Convert.ToInt64(username));
        //             List<Modelo.Rol> RolesR = svU.ObtenerListaRoles(rolename);
        //             foreach(var item in RolesR){
        //                  svU.AsignarRolUsuario(Convert.ToInt16(UsuarioRol.Codigo), item.Codigo);
        //             }

        //         }
        //     }

        // }
        ///*
        // private string nombreaplicacion;
        // public override string ApplicationName
        // {
        //     get
        //     {
        //         return nombreaplicacion;
        //     }
        //     set
        //     {
        //         nombreaplicacion = value;
        //     }
        // }
        // */
        // public override void CreateRole(string roleName)
        // {

        //     Modelo.Rol Nrol = new Modelo.Rol();
        //     Nrol.Descripcion = roleName;

        //     if (RoleExists(Nrol.Descripcion))
        //     {
        //         throw new Exception("Nombre de rol ya existe");
        //     }

        //     svU.InsertarRol(Nrol);

        // }

        // public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        // {

        //     if (RoleExists(roleName))
        //     {
        //         throw new Exception("Nombre de rol ya existe");
        //     }
        //     if (GetUsersInRole(roleName).Length > 0 && throwOnPopulatedRole)
        //     {
        //         throw new Exception("Este rol o puede ser eliminado");
        //     }

        //     List<Modelo.Rol> Rol = svU.ObtenerListaRoles(roleName);
        //     foreach(var item in Rol){
        //          bool comp = svU.InactivarRol(Convert.ToInt16(item.Codigo));//elimina todo lo que tenga que ver con este rol, relaciones con usuarios y el resto, y me envia true en el caso que haya sido así. 
        //             if(comp){
        //     return true;
        // }

        //     }

        // return false; 
        // }

        // public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        // {
        //     throw new Exception("Método no desarrollado");
        // }//no entiendo la diferencia con getusersinrole y el uso de usernameToMatch

        // public override string[] GetAllRoles()
        // {
        //     List<Modelo.Rol> lRoles = svU.ObtenerListaRoles();
        //     List<string> lRolesI = new List<string>();
        //   foreach(var roles in lRoles){
        //       lRolesI.Add(roles.Codigo.ToString());
        //   }

        //  return  lRolesI.ToArray<string>();

        // }


        // public override string[] GetRolesForUser(string codusername)
        // {
        //     Modelo.Usuario UsuarioRol = svU.ObtenerUsuarioOperador(Convert.ToInt64(codusername));
        //     UsuarioRol.Roles = svU.ObtenerRolesUsuario(Convert.ToInt16(UsuarioRol.Codigo));
        //     List<string> lRoles = new List<string>();
        //     foreach (var roles in UsuarioRol.Roles)
        //     {
        //             lRoles.Add(roles.Descripcion);

        //     }

        //     return lRoles.ToArray<string>();
        // }

        // public override string[] GetUsersInRole(string roleCode)
        // {
        //     List<Modelo.Usuario> lUsers = new List<Modelo.Usuario>();
        //     List<string> lUsuarios = new List<string>();
        //     lUsers = svU.ObtenerUsuariosDelRol(Convert.ToInt64(roleCode));
        //     foreach(var item in lUsers){
        //         lUsuarios.Add(item.UserName);
        //     }
        //     return lUsuarios.ToArray<string>();
        // }


        // public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        // {

        //     foreach (string rolename in roleNames)

        //     {
        //         if (rolename == null || rolename == "")
        //             throw new Exception("El nombre del rol está vacio");
        //         if (!RoleExists(rolename))
        //             throw new Exception("El rol no se encuentra");
        //     }

        //     foreach (string username in usernames)
        //     {
        //         if (username == null || username == "")
        //         throw new Exception("No hay usuario al cual quitar roles");
        //         foreach (string rolename in roleNames)
        //         {
        //             if (!IsUserInRole(username, rolename))
        //                 throw new Exception("El usuario no posee el rol");
        //         }

        //     }

        //     foreach (string username in usernames)
        //     {
        //         foreach (string rolename in roleNames)
        //         {
        //             Modelo.Usuario UsuarioRol = svU.ObtenerUsuarioOperador(Convert.ToInt64(username));
        //             UsuarioRol.Roles = svU.ObtenerRolesUsuario(Convert.ToInt16(UsuarioRol.Codigo));
        //             foreach(var item in UsuarioRol.Roles){
        //                 svU.EliminarRolUsuario(Convert.ToInt16(UsuarioRol.Codigo), item.Codigo);
        //             }


        //         }
        //     }

        // }

        // public override bool RoleExists(string roleName)
        // {
        //     List<Modelo.Rol> lRoles = svU.ObtenerListaRoles(roleName);
        //     foreach (Modelo.Rol rol in lRoles) {
        //     if(rol.Descripcion.Equals(roleName)){
        //         return true;
        //     }
        //         }
        //     return false;
        // }
    }//class
    
}//fin