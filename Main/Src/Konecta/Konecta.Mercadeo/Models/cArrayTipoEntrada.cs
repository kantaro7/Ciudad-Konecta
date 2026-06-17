using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Konecta.Mercadeo.Models
{
    public class cArrayTipoEntrada
    {
        public int CodigoTipo { get; set; }
        public List<string> ValorCodigo { get; set; }
    }

    public class cArrayTipoEntrada2
    {
        public List<cArrayTipoEntrada> ListaArrayTipoEntrada { get; set; }
    }
}