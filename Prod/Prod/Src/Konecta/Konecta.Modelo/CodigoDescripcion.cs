using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konecta.Modelo
{
    public  class CodigoDescripcion
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Cons_UnidxDescripcion
    {
        public decimal Cons_Unid
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

    public class Estatus
    {
        public long Codigo
        {
            get;
            set;
        }

        public string Descripcion
        {
            get;
            set;
        }
    }

}
