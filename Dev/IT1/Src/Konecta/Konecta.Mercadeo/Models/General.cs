using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Konecta.Mercadeo.Models
{
    public class General
    {
        public static bool VerificarRol(List<Rol> roles, Modelo.Rol.roles rol)
        {
            bool result = false;
            if(roles!=null)
            result = roles.Where(x => x.Codigo == (int)rol).ToList().Count > 0 ? true : false;

            return result;
        } 

    }
}