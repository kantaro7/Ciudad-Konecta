using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.ReglasNegocio
{
    public static class Public
    {
        private const string claveEncriptar = "Constante_treintaydos_konecta032";

        //Konecta.AccesoDatos AccDatos = new AccesoDatos.AccesoDatos();

        public static string EncriptarTexto(string TextoEncriptar)
        {
            // Convierto la cadena y la clave en arreglos de bytes
            // para poder usarlas en las funciones de encriptacion
            byte[] cadenaBytes = Encoding.UTF8.GetBytes(TextoEncriptar);
            byte[] claveBytes = Encoding.UTF8.GetBytes(claveEncriptar);
            // Creo un objeto de la clase Rijndael
            RijndaelManaged rij = new RijndaelManaged();
            // Configuro para que utilice el modo ECB
            rij.Mode = CipherMode.ECB;
            // Configuro para que use encriptacion de 256 bits.
            rij.BlockSize = 256;
            // Declaro que si necesitara mas bytes agregue ceros.
            rij.Padding = PaddingMode.PKCS7;
            // Declaro un encriptador que use mi clave secreta y un vector
            // de inicializacion aleatorio
            ICryptoTransform encriptador;
            encriptador = rij.CreateEncryptor(claveBytes, rij.IV);
            // Declaro un stream de memoria para que guarde los datos
            // encriptados a medida que se van calculando
            MemoryStream memStream = new MemoryStream();
            // Declaro un stream de cifrado para que pueda escribir aqui
            // la cadena a encriptar. Esta clase utiliza el encriptador
            // y el stream de memoria para realizar la encriptacion
            // y para almacenarla
            CryptoStream cifradoStream;
            cifradoStream = new CryptoStream(memStream, encriptador, CryptoStreamMode.Write);
            // Escribo los bytes a encriptar. A medida que se va escribiendo
            // se va encriptando la cadena
            cifradoStream.Write(cadenaBytes, 0, cadenaBytes.Length);
            // Aviso que la encriptación se terminó
            cifradoStream.FlushFinalBlock();
            // Convert our encrypted data from a memory stream into a byte array.
            byte[] cipherTextBytes = memStream.ToArray();
            // Cierro los dos streams creados
            memStream.Close();
            cifradoStream.Close();
            // Convierto el resultado en base 64 para que sea legible
            // y devuelvo el resultado
            return Convert.ToBase64String(cipherTextBytes);
        }

        public static string DesencriptaContrasenia(string cadena)
        {
            // Convierto la cadena y la clave en arreglos de bytes
            // para poder usarlas en las funciones de encriptacion
            // En este caso la cadena la convierta usando base 64
            // que es la codificacion usada en el metodo encriptar
            byte[] cadenaBytes = Convert.FromBase64String(cadena);
            byte[] claveBytes = Encoding.UTF8.GetBytes(claveEncriptar);
            // Creo un objeto de la clase Rijndael
            RijndaelManaged rij = new RijndaelManaged();
            // Configuro para que utilice el modo ECB
            rij.Mode = CipherMode.ECB;
            // Configuro para que use encriptacion de 256 bits.
            rij.BlockSize = 256;
            // Declaro que si necesitara mas bytes agregue ceros.
            rij.Padding = PaddingMode.PKCS7;
            // Declaro un desencriptador que use mi clave secreta y un vector
            // de inicializacion aleatorio
            ICryptoTransform desencriptador;
            desencriptador = rij.CreateDecryptor(claveBytes, rij.IV);
            // Declaro un stream de memoria para que guarde los datos
            // encriptados
            MemoryStream memStream = new MemoryStream(cadenaBytes);
            // Declaro un stream de cifrado para que pueda leer de aqui
            // la cadena a desencriptar. Esta clase utiliza el desencriptador
            // y el stream de memoria para realizar la desencriptacion
            CryptoStream cifradoStream;
            cifradoStream = new CryptoStream(memStream, desencriptador, CryptoStreamMode.Read);
            // Declaro un lector para que lea desde el stream de cifrado.
            // A medida que vaya leyendo se ira desencriptando.
            StreamReader lectorStream = new StreamReader(cifradoStream);
            // Leo todos los bytes y lo almaceno en una cadena
            string resultado = lectorStream.ReadToEnd();
            // Cierro los dos streams creados
            memStream.Close();
            cifradoStream.Close();
            // Devuelvo la cadena
            return resultado;

        }

        //public void EnviarContraseniaOlvidadaCorreo(Modelo.Konectado pUsuario)
        //{
        //    if (pUsuario == null)
        //        throw new ArgumentNullException("No se recibió el objeto usuario [ToDo.reglasNegocio.Usuario]");
        //    Modelo.Konectado usuarioaux = new Modelo.Konectado()
        //    {
        //        DatosSeguridad,
        //        EstadoCivil,
        //        EstatusKonecta,
        //        FechaIngreso,
        //        FechaNacimiento,
        //        Nivel,
        //        NombreCompleto,
        //        NombreUsuario,
        //        NroHijos,
        //        NumeroDocumento,
        //        OAUTHs,
        //        Profesion,
        //        Sexo,
        //        Telefono
        //    };
        //    //pUsuario.Contrasenia = EncriptarTexto(pUsuario.Contrasenia);
        //    ActualizarUsuario(pUsuario);
        //    AccDatos.EnviarCorreoNuevaContrasenia(usuarioaux);

        //}

        public static string GeneratePassword(int Lenght, int NonAlphaNumericChars)
        {
            Random rd = new Random();
            string allowedChars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789";
            //string allowedNonAlphaNum = "!@#$%^&*()_-+=[{]};:<>|./?";
            //string allowedNonAlphaNum = "@#$";


            if (NonAlphaNumericChars > Lenght || Lenght <= 0 || NonAlphaNumericChars < 0)
                throw new ArgumentOutOfRangeException();

            char[] pass = new char[Lenght];
            int[] pos = new int[Lenght];
            int i = 0, j = 0, temp = 0;
            bool flag = false;

            //Random the position values of the pos array for the string Pass
            while (i < Lenght - 1)
            {
                j = 0;
                flag = false;
                temp = rd.Next(0, Lenght);
                for (j = 0; j < Lenght; j++)
                    if (temp == pos[j])
                    {
                        flag = true;
                        j = Lenght;
                    }

                if (!flag)
                {
                    pos[i] = temp;
                    i++;
                }
            }

            //Random the AlphaNumericChars
            //for (i = 0; i < Lenght - NonAlphaNumericChars; i++)
            for (i = 0; i < Lenght; i++)
                pass[i] = allowedChars[rd.Next(0, allowedChars.Length)];

            //Random the NonAlphaNumericChars
            //for (i = Lenght - NonAlphaNumericChars; i < Lenght; i++)
            //    pass[i] = allowedNonAlphaNum[rd.Next(0, allowedNonAlphaNum.Length)];

            //Set the sorted array values by the pos array for the rigth posistion
            char[] sorted = new char[Lenght];
            for (i = 0; i < Lenght; i++)
                sorted[i] = pass[pos[i]];

            string Pass = new String(sorted);

            return Pass;
        }
    }
}
