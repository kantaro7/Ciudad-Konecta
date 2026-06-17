using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class SeguridadKonectado
    {
        public string Contrasenia
        {
            get;
            set;
        }

        public string PreguntaSecreta
        {
            get;
            set;
        }

        public string Respuesta
        {
            get;
            set;
        }

        public string CodigoVerificacion
        {
            get;
            set;
        }
    }
}
