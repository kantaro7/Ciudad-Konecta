using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public class EstadoCivil
    {
        public char Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }

        #region PosiblesValores 
        
        public const char Soltero = 'S';
        public const char Casado = 'C';
        public const char Viudo = 'V';
        public const char Divorciado = 'D';

        #endregion PosiblesValores
    }
}
