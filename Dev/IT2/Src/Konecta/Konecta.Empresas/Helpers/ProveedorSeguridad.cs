using Konecta.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace Konecta.Empresas.Helpers
{
    public class ProveedorSeguridad:MembershipProvider
    {
        private ReglasNegocio.LogicaNegocio svU = new ReglasNegocio.LogicaNegocio();

   //     public string getPassword(string usuario)
   //     {

   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(usuario, "", "", 0);
   //         Modelo.SeguridadKonectado konectado = svU.ObtenerDatosSeguridadKonectado(UsuarioS.Identificador);
   //         string contra = konectado.Contrasenia;
   //         return contra;
   //     }//obtiene la password utilizada al momento de autenticar un ususuario. 
   //     public string getUsername(string email)
   //     {
   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(email,"","",0);
   //         string UsernameO = UsuarioS.Alias;
   //         return UsernameO;
   //     }//obtiene el username/alias. 
    
   //     /* public void eraseCredentials(string username)
   //     {
   //         svU.BorrarDatosSeguridad(username);

   //     }*/  
       
   //     public bool ComprobarRespuesta(string usuario, string respuesta)
   //     {
   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(usuario, "", "", 0);
   //         Modelo.SeguridadKonectado konectado = svU.ObtenerDatosSeguridadKonectado(UsuarioS.Identificador);
   //         if (konectado.Respuesta.Equals(respuesta)){
   //             return true;
   //         }
   //         return false; 
   //     }//comprueba si la respuesta a la pregunta de seguridad del usuario es correcta "true" o incorrecta "false"
   //     public bool UserExist(string username)
   //     {
   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(username, "", "", 0);
   //         if (UsuarioS.Identificador > 0){
   //             return true;
   //         }
   //         return false;
   // }//

   //     /*
   //     public bool isAccountNonExpired(string username)
   //     {
   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(username, "", "", 0);
   //         Modelo.Confirmacion UsuarioC = svU.ObtenerDatosConfirmacion();
   //         DateTime FechaDeHoy = DateTime.Today;
   //         int resultado = DateTime.Compare(FechaDeHoy, UsuarioC.FechaVencimiento);
   //        if (resultado < 0){
   //            return false;
   //        }else{ if (resultado >= 0){
   //            return true;
   //        }
                 
     
   //}
   //         return false;
   //     }*/    //true si la cuenta a expirado y false en caso contrario. Esto al momento de esperar una confirmación. 

   //     public bool isAccountNonLocked(string usuario)
   //     {
   //         Modelo.Konectado UsuarioS = svU.ObtenerKonectado(usuario, "", "", 0);
   //         Modelo.CodigoDescripcion estado = UsuarioS.EstatusKonecta;
   //         int bloqueado = 0;
   //        if(estado.Codigo.Equals(bloqueado)){
   //            return true; //bloqueado
   //        }
   //        return false; //no bloqueado
   //     }//Comprueba si el usuario está bloqueado.
    
   // public bool isCredentialsNonExpired(){
   //     throw new NotImplementedException();
   // }//Comprueba si las credenciales del usuario(Contraseña) han expirado. no implementar.

   // public bool isEnabled(string codusuario)
   // {
   //   /*  Modelo.Konectado UsuarioS = svU.ObtenerKonectado(usuario, "", "", 0);
   //     Modelo.CodigoDescripcion estado = UsuarioS.EstatusKonecta;
   //     int activo = 0;
   //     if (estado.Codigo.Equals(activo))
   //     {
   //         return true; //está activo
   //     }
   //     return false; //inactivo
   //    * */
   //     Modelo.Usuario UsuarioS = svU.ObtenerUsuarioOperador(Convert.ToInt64(codusuario));
   //     if (UsuarioS.Activo)
   //     {
   //         return true;
   //     }
   //     return false;
   // }//Comprueba si el usuario está activo.

    public override string ApplicationName
    {
        get
        {
            throw new NotImplementedException();
        }
        set
        {
            throw new NotImplementedException();
        }
    }

    public override bool ChangePassword(string username, string oldPassword, string newPassword)
    {
        throw new NotImplementedException();
    }

    public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
    {
        throw new NotImplementedException();
    }

    public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
    {
        throw new NotImplementedException();
    }

    public override bool DeleteUser(string username, bool deleteAllRelatedData)
    {
        throw new NotImplementedException();
    }

    public override bool EnablePasswordReset
    {
        get { throw new NotImplementedException(); }
    }

    public override bool EnablePasswordRetrieval
    {
        get { throw new NotImplementedException(); }
    }

    public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
    {
        throw new NotImplementedException();
    }

    public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
    {
        throw new NotImplementedException();
    }

    public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
    {
        throw new NotImplementedException();
    }

    public override int GetNumberOfUsersOnline()
    {
        throw new NotImplementedException();
    }

    public override string GetPassword(string username, string answer)
    {
        throw new NotImplementedException();
    }

    public override MembershipUser GetUser(string username, bool userIsOnline)
    {
        Usuario usr = new Usuario();
        usr = svU.ObtenerUsuarioOperador(Convert.ToInt32(username));

        if (usr != null)
        {
            MembershipUser memUser = new MembershipUser("ProveedorSeguridad", usr.Nombre, usr.Codigo, usr.UserName, string.Empty, string.Empty, true, false, DateTime.MinValue, DateTime.MinValue,
                                           DateTime.MinValue, DateTime.Now, DateTime.Now);
            return memUser;

        }
        return null;
    }

    public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
    {
        throw new NotImplementedException();
    }

    public override string GetUserNameByEmail(string email)
    {
        throw new NotImplementedException();
    }

    public override int MaxInvalidPasswordAttempts
    {
        get { throw new NotImplementedException(); }
    }

    public override int MinRequiredNonAlphanumericCharacters
    {
        get { throw new NotImplementedException(); }
    }

    public override int MinRequiredPasswordLength
    {
        get { throw new NotImplementedException(); }
    }

    public override int PasswordAttemptWindow
    {
        get { throw new NotImplementedException(); }
    }

    public override MembershipPasswordFormat PasswordFormat
    {
        get { throw new NotImplementedException(); }
    }

    public override string PasswordStrengthRegularExpression
    {
        get { throw new NotImplementedException(); }
    }

    public override bool RequiresQuestionAndAnswer
    {
        get { throw new NotImplementedException(); }
    }

    public override bool RequiresUniqueEmail
    {
        get { throw new NotImplementedException(); }
    }

    public override string ResetPassword(string username, string answer)
    {
        throw new NotImplementedException();
    }

    public override bool UnlockUser(string userName)
    {
        throw new NotImplementedException();
    }

    public override void UpdateUser(MembershipUser user)
    {
        throw new NotImplementedException();
    }

    public override bool ValidateUser(string username, string password)
    {
        throw new NotImplementedException();
    }
    }

}
